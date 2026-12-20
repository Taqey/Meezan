namespace Meezan.Infrastructure.Identity;

public interface IOtpDeliveryService
{
    Task<OtpDeliveryResult> SendOtpAsync(string channel, string destination, string code, string purposeLabelAr, CancellationToken ct);
}
