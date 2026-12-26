using System.Net;
using System.Security.Cryptography;
using System.Text;
using Meezan.Application.Common.Interfaces.Files;
using Meezan.Infrastructure.DataSources;
using Meezan.Infrastructure.Files;
using Meezan.Infrastructure.Persistence.Mongo;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Meezan.UnitTests.Infrastructure;

public sealed class R2FinancialStatementStoreTests
{
    private const string SampleAccountId = "27045044a7d589bab3aa81bf17ad4fc9";
    private const string SampleBucket = "meezan-statements";
    private const string SampleAccessKey = "AKIAIOSFODNN7EXAMPLE";
    private const string SampleSecretKey = "wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY";
    private static readonly DateTimeOffset FixedUtcNow = new(2026, 12, 26, 9, 15, 0, TimeSpan.Zero);

    private static R2Options CreateEuOptions() => new()
    {
        AccountId = SampleAccountId,
        Jurisdiction = "eu",
        Bucket = SampleBucket,
        AccessKeyId = SampleAccessKey,
        SecretAccessKey = SampleSecretKey,
    };

    [Fact]
    public void R2Options_IsConfigured_requires_account_bucket_and_credentials_but_not_jurisdiction()
    {
        var full = CreateEuOptions();
        Assert.True(full.IsConfigured);

        var withoutJurisdiction = CreateEuOptions();
        withoutJurisdiction.Jurisdiction = string.Empty;
        Assert.True(withoutJurisdiction.IsConfigured);

        var missingAccount = CreateEuOptions();
        missingAccount.AccountId = "  ";
        Assert.False(missingAccount.IsConfigured);

        var missingBucket = CreateEuOptions();
        missingBucket.Bucket = string.Empty;
        Assert.False(missingBucket.IsConfigured);

        var missingAccessKey = CreateEuOptions();
        missingAccessKey.AccessKeyId = string.Empty;
        Assert.False(missingAccessKey.IsConfigured);

        var missingSecret = CreateEuOptions();
        missingSecret.SecretAccessKey = string.Empty;
        Assert.False(missingSecret.IsConfigured);
    }

    [Fact]
    public void R2Options_builds_eu_and_default_endpoints_correctly()
    {
        var eu = CreateEuOptions();
        Assert.Equal($"{SampleAccountId}.eu.r2.cloudflarestorage.com", eu.EndpointHost);
        Assert.Equal(new Uri($"https://{SampleAccountId}.eu.r2.cloudflarestorage.com"), eu.EndpointUri);
        Assert.Equal(
            $"https://{SampleAccountId}.eu.r2.cloudflarestorage.com/{SampleBucket}/statements/COMI/2026/Q1_Consolidated_abc123.pdf",
            eu.BuildObjectUri("statements/COMI/2026/Q1_Consolidated_abc123.pdf").AbsoluteUri);

        var defaultJurisdiction = CreateEuOptions();
        defaultJurisdiction.Jurisdiction = "";
        Assert.Equal($"{SampleAccountId}.r2.cloudflarestorage.com", defaultJurisdiction.EndpointHost);
        Assert.Equal(new Uri($"https://{SampleAccountId}.r2.cloudflarestorage.com"), defaultJurisdiction.EndpointUri);
        Assert.Equal(
            $"https://{SampleAccountId}.r2.cloudflarestorage.com/{SampleBucket}/statements/COMI/2026/Q1_Consolidated_abc123.pdf",
            defaultJurisdiction.BuildObjectUri("statements/COMI/2026/Q1_Consolidated_abc123.pdf").AbsoluteUri);
    }

    [Fact]
    public void BuildObjectKey_follows_statements_ticker_year_quarter_type_id_ext_layout()
    {
        var pdfKey = R2FinancialStatementStore.BuildObjectKey("comi", 2026, "q1", "Consolidated", "abc123", ".PDF");
        Assert.Equal("statements/COMI/2026/Q1_Consolidated_abc123.pdf", pdfKey);

        var xlsxKey = R2FinancialStatementStore.BuildObjectKey("TMGH", 2025, "Q4", "Standalone", "def456", "xlsx");
        Assert.Equal("statements/TMGH/2025/Q4_Standalone_def456.xlsx", xlsxKey);
    }

    [Fact]
    public void SigV4_signs_request_matching_expected_aws_sigv4_algorithm()
    {
        // Canonical verification against AWS SigV4 derivation (us-east-1 / s3 / GET empty body).
        var uri = new Uri("https://examplebucket.s3.amazonaws.com/test.txt");
        using var request = new HttpRequestMessage(HttpMethod.Get, uri);
        var timestamp = new DateTimeOffset(2013, 5, 24, 0, 0, 0, TimeSpan.Zero);

        AwsSigV4Signer.SignRequest(
            request,
            SampleAccessKey,
            SampleSecretKey,
            ReadOnlySpan<byte>.Empty,
            timestamp,
            region: "us-east-1",
            service: "s3");

        Assert.Equal("examplebucket.s3.amazonaws.com", request.Headers.Host);
        Assert.Equal("20130524T000000Z", request.Headers.GetValues("x-amz-date").Single());
        Assert.Equal(AwsSigV4Signer.EmptyPayloadHash, request.Headers.GetValues("x-amz-content-sha256").Single());

        var auth = request.Headers.GetValues("Authorization").Single();
        Assert.StartsWith(
            $"AWS4-HMAC-SHA256 Credential={SampleAccessKey}/20130524/us-east-1/s3/aws4_request, SignedHeaders=host;x-amz-content-sha256;x-amz-date, Signature=",
            auth);

        // Independently compute expected signature for the exact canonical request.
        const string canonicalRequest =
            "GET\n" +
            "/test.txt\n" +
            "\n" +
            "host:examplebucket.s3.amazonaws.com\n" +
            "x-amz-content-sha256:e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855\n" +
            "x-amz-date:20130524T000000Z\n" +
            "\n" +
            "host;x-amz-content-sha256;x-amz-date\n" +
            "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855";

        var expectedHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(canonicalRequest)));
        var stringToSign = $"AWS4-HMAC-SHA256\n20130524T000000Z\n20130524/us-east-1/s3/aws4_request\n{expectedHash}";
        var kDate = HMACSHA256.HashData(Encoding.UTF8.GetBytes("AWS4" + SampleSecretKey), "20130524"u8);
        var kRegion = HMACSHA256.HashData(kDate, "us-east-1"u8);
        var kService = HMACSHA256.HashData(kRegion, "s3"u8);
        var kSigning = HMACSHA256.HashData(kService, "aws4_request"u8);
        var expectedSignature = Convert.ToHexStringLower(HMACSHA256.HashData(kSigning, Encoding.UTF8.GetBytes(stringToSign)));

        Assert.EndsWith($"Signature={expectedSignature}", auth);
    }

    [Fact]
    public async Task PutObjectAsync_sends_signed_put_request_with_content_type_and_payload_hash()
    {
        var handler = new RecordingHandler(_ => new HttpResponseMessage(HttpStatusCode.OK));
        using var httpClient = new HttpClient(handler);
        var store = new R2FinancialStatementStore(httpClient, CreateEuOptions(), null!, new FixedTimeProvider(FixedUtcNow));

        var pdfBytes = "%PDF-1.7 sample statement"u8.ToArray();
        var expectedPayloadHash = Convert.ToHexStringLower(SHA256.HashData(pdfBytes));
        const string key = "statements/COMI/2026/Q1_Consolidated_abc123.pdf";

        await store.PutObjectAsync(key, pdfBytes, "application/pdf");

        var sent = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Put, sent.Method);
        Assert.Equal(
            $"https://{SampleAccountId}.eu.r2.cloudflarestorage.com/{SampleBucket}/{key}",
            sent.Uri!.AbsoluteUri);
        Assert.Equal("application/pdf", sent.ContentType);
        Assert.Equal(pdfBytes, sent.Body);
        Assert.Equal("20261226T091500Z", sent.Headers["x-amz-date"]);
        Assert.Equal(expectedPayloadHash, sent.Headers["x-amz-content-sha256"]);
        Assert.Contains($"Credential={SampleAccessKey}/20261226/auto/s3/aws4_request", sent.Headers["Authorization"]);
        Assert.Contains("SignedHeaders=host;x-amz-content-sha256;x-amz-date", sent.Headers["Authorization"]);
    }

    [Fact]
    public async Task DeleteObjectAsync_sends_signed_delete_and_treats_404_as_idempotent()
    {
        var handler = new RecordingHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound));
        using var httpClient = new HttpClient(handler);
        var store = new R2FinancialStatementStore(httpClient, CreateEuOptions(), null!, new FixedTimeProvider(FixedUtcNow));

        const string key = "statements/COMI/2026/Q1_Consolidated_missing.pdf";
        await store.DeleteObjectAsync(key);

        var sent = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Delete, sent.Method);
        Assert.Equal(
            $"https://{SampleAccountId}.eu.r2.cloudflarestorage.com/{SampleBucket}/{key}",
            sent.Uri!.AbsoluteUri);
        Assert.Equal(AwsSigV4Signer.EmptyPayloadHash, sent.Headers["x-amz-content-sha256"]);
        Assert.Contains("AWS4-HMAC-SHA256 Credential=", sent.Headers["Authorization"]);
    }

    [Fact]
    public async Task GetObjectAsync_returns_stream_on_200_and_null_on_404()
    {
        var payload = "%PDF-1.7 downloaded"u8.ToArray();
        var handler = new RecordingHandler(req =>
            req.RequestUri!.AbsolutePath.Contains("missing", StringComparison.Ordinal)
                ? new HttpResponseMessage(HttpStatusCode.NotFound)
                : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(payload) });

        using var httpClient = new HttpClient(handler);
        var store = new R2FinancialStatementStore(httpClient, CreateEuOptions(), null!, new FixedTimeProvider(FixedUtcNow));

        await using var found = await store.GetObjectAsync("statements/COMI/2026/Q1_Consolidated_ok.pdf");
        Assert.NotNull(found);
        using var ms = new MemoryStream();
        await found.CopyToAsync(ms);
        Assert.Equal(payload, ms.ToArray());

        var missing = await store.GetObjectAsync("statements/COMI/2026/Q1_Consolidated_missing.pdf");
        Assert.Null(missing);
    }

    [Fact]
    public void CreateDownloadUrl_returns_presigned_get_url_with_default_15_minute_expiry()
    {
        using var httpClient = new HttpClient(new RecordingHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)));
        var store = new R2FinancialStatementStore(httpClient, CreateEuOptions(), null!, new FixedTimeProvider(FixedUtcNow));

        var url = store.CreateDownloadUrl("statements/COMI/2026/Q1_Consolidated_abc123.pdf");

        Assert.Equal($"{SampleAccountId}.eu.r2.cloudflarestorage.com", url.Host);
        Assert.Equal($"/{SampleBucket}/statements/COMI/2026/Q1_Consolidated_abc123.pdf", url.AbsolutePath);
        Assert.Contains("X-Amz-Algorithm=AWS4-HMAC-SHA256", url.Query);
        Assert.Contains("X-Amz-Date=20261226T091500Z", url.Query);
        Assert.Contains("X-Amz-Expires=900", url.Query);
        Assert.Contains("X-Amz-SignedHeaders=host", url.Query);
        Assert.Contains("X-Amz-Signature=", url.Query);
    }

    [Fact]
    public void AddDataSources_registers_R2_store_when_configured_and_local_store_when_not()
    {
        var configured = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["R2:AccountId"] = SampleAccountId,
                ["R2:Jurisdiction"] = "eu",
                ["R2:Bucket"] = SampleBucket,
                ["R2:AccessKeyId"] = SampleAccessKey,
                ["R2:SecretAccessKey"] = SampleSecretKey,
            })
            .Build();

        var r2Services = new ServiceCollection();
        r2Services.AddSingleton(TimeProvider.System);
        r2Services.AddSingleton(new MeezanMongoContext(new MongoClient("mongodb://127.0.0.1:27017"), "meezan_test"));
        r2Services.AddDataSources(Path.GetTempPath(), jobsOn: false, configured);
        using var r2Provider = r2Services.BuildServiceProvider();
        Assert.IsType<R2FinancialStatementStore>(r2Provider.GetRequiredService<IFinancialStatementStore>());

        var emptyConfig = new ConfigurationBuilder().Build();
        var localServices = new ServiceCollection();
        localServices.AddSingleton(TimeProvider.System);
        localServices.AddSingleton(new MeezanMongoContext(new MongoClient("mongodb://127.0.0.1:27017"), "meezan_test"));
        localServices.AddDataSources(Path.GetTempPath(), jobsOn: false, emptyConfig);
        using var localProvider = localServices.BuildServiceProvider();
        Assert.Equal("FinancialStatementStore", localProvider.GetRequiredService<IFinancialStatementStore>().GetType().Name);
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }

    private sealed record RecordedRequest(
        HttpMethod Method,
        Uri? Uri,
        string? ContentType,
        byte[] Body,
        Dictionary<string, string> Headers);

    private sealed class RecordingHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        public List<RecordedRequest> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.Content is null
                ? []
                : await request.Content.ReadAsByteArrayAsync(cancellationToken);

            var headers = request.Headers.ToDictionary(
                h => h.Key,
                h => string.Join(",", h.Value),
                StringComparer.OrdinalIgnoreCase);

            Requests.Add(new RecordedRequest(
                request.Method,
                request.RequestUri,
                request.Content?.Headers.ContentType?.MediaType,
                body,
                headers));

            return responder(request);
        }
    }
}
