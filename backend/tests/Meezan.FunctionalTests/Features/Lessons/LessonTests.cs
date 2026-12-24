using Meezan.FunctionalTests.Support;
using System.Net;

namespace Meezan.FunctionalTests.Features.Lessons;

public sealed class LessonTests(ApiHost host) : AdminTest(host)
{
    [Fact]
    public async Task A_lesson_is_written_published_read_and_deleted()
    {
        var (admin, guest, slug) = (await AdminAsync(), Guest(), "l" + NewId()[..10]);
        (await guest.GetAsync($"/academy/lessons/{slug}")).Expect(HttpStatusCode.NotFound);

        (await admin.PutAsync($"/admin/lessons/{slug}", Lesson(isPublished: false))).Ok();
        await UntilAsync(async () => (await admin.GetAsync($"/admin/lessons/{slug}")).Status == HttpStatusCode.OK);
        (await guest.GetAsync($"/academy/lessons/{slug}")).Expect(HttpStatusCode.NotFound);

        (await admin.PutAsync($"/admin/lessons/{slug}", Lesson(isPublished: true))).Ok();
        await UntilAsync(async () => (await guest.GetAsync($"/academy/lessons/{slug}")).Status == HttpStatusCode.OK);
        var arabic = (await guest.GetAsync($"/academy/lessons/{slug}")).Ok().Data;
        guest.Language = "en";
        var english = (await guest.GetAsync($"/academy/lessons/{slug}")).Ok().Data;
        Assert.Equal(("التضخم", "Inflation", "# نص"), (arabic.GetProperty("title").GetString(), english.GetProperty("title").GetString(), english.GetProperty("body").GetString()));
        Assert.Equal(1, arabic.GetProperty("quiz")[0].GetProperty("correctOption").GetInt32());

        var list = (await guest.GetAsync("/academy/lessons")).Ok();
        Assert.Contains(list.Data.GetProperty("items").EnumerateArray(), row => row.GetProperty("slug").GetString() == slug);
        Assert.DoesNotContain("# نص", list.Text);

        (await admin.DeleteAsync($"/admin/lessons/{slug}")).Ok();
        await UntilAsync(async () => (await guest.GetAsync($"/academy/lessons/{slug}")).Status == HttpStatusCode.NotFound);
        Assert.Contains("deleted", await AuditOfAsync("Lesson", slug, "deleted"));
    }

    [Theory]
    [InlineData("Bad Slug", 1, "/plan")]
    [InlineData("good", 2, "/plan")]
    [InlineData("good", 1, "https://elsewhere.example")]
    [InlineData("good", 1, "//elsewhere.example")]
    public async Task A_wrong_lesson_is_refused(string slug, int correct, string route) =>
        (await (await AdminAsync()).PutAsync($"/admin/lessons/{Uri.EscapeDataString(slug)}", Lesson(true, correct, route))).Expect(HttpStatusCode.BadRequest);

    [Fact]
    public async Task Users_cannot_edit_lessons() => (await (await SignUpAsync()).PutAsync("/admin/lessons/x", Lesson(true))).Expect(HttpStatusCode.Forbidden);

    private static object Lesson(bool isPublished, int correct = 1, string route = "/plan") => new
    {
        track = "money_basics",
        trackOrder = 1,
        sortOrder = 2,
        titleAr = "التضخم",
        titleEn = "Inflation",
        bodyAr = "# نص",
        isPublished,
        actionRoute = route,
        quiz = new[] { new { textAr = "سؤال؟", optionsAr = new[] { "أ", "ب" }, correctOption = correct } },
    };

    private static async Task UntilAsync(Func<Task<bool>> isTrue)
    {
        for (var i = 0; i < 100; i++)
        {
            if (await isTrue()) return;
            await Task.Delay(100);
        }

        Assert.Fail("It did not happen within ten seconds.");
    }
}
