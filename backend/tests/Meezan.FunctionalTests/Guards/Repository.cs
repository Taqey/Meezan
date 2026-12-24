namespace Meezan.FunctionalTests.Guards;

internal static class Repository
{
    public static string Root { get; } = Find();

    public static IEnumerable<string> Sources(params string[] parts) =>
        Directory.EnumerateFiles(Path.Combine([Root, .. parts]), "*.cs", SearchOption.AllDirectories).Where(f => !f.Contains("Migrations"));

    private static string Find()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, "pnpm-workspace.yaml"))) return folder.FullName;
        }

        throw new DirectoryNotFoundException("The repository root was not found.");
    }
}
