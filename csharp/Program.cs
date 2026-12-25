using System.Globalization;
using System.Text;

public static class ProgressCalculator
{
    public const int BarCapacity = 30;

    public static double Calculate(DateTimeOffset now)
    {
        now = now.ToUniversalTime();
        var start = new DateTimeOffset(now.Year, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var end = new DateTimeOffset(now.Year, 12, 31, 23, 59, 59, TimeSpan.Zero);
        var value = (now.ToUniversalTime() - start).TotalSeconds / (end - start).TotalSeconds;
        return Math.Clamp(value, 0.0, 1.0);
    }

    public static string Render(double progress, DateTimeOffset now)
    {
        progress = Math.Clamp(progress, 0.0, 1.0);
        var filled = (int)Math.Floor(progress * BarCapacity);
        var bar = new string('█', filled) + new string('▁', BarCapacity - filled);
        var timestamp = now.ToUniversalTime().ToString("ddd, dd MMM yyyy HH:mm:ss", CultureInfo.InvariantCulture);
        var percentage = (progress * 100).ToString("F2", CultureInfo.InvariantCulture);
        return $"{{ {bar} }} {percentage}% — {timestamp} GMT";
    }

    public static string UpdateReadme(string? existing, string block)
    {
        const string start = "<!-- PROGRESS:START -->";
        const string end = "<!-- PROGRESS:END -->";
        var generated = $"{start}\n{block}\n{end}";
        if (string.IsNullOrEmpty(existing))
            return $"# Year Progress Bar — C#\n\n{generated}\n";

        var startIndex = existing.IndexOf(start, StringComparison.Ordinal);
        var endIndex = existing.IndexOf(end, StringComparison.Ordinal);
        if (startIndex >= 0 && endIndex >= startIndex)
        {
            var afterEnd = endIndex + end.Length;
            return existing[..startIndex] + generated + existing[afterEnd..];
        }
        return existing.TrimEnd('\r', '\n') + "\n\n" + generated + "\n";
    }
}

public static class Program
{
    public static void Main(string[] args)
    {
        var path = args.FirstOrDefault() ?? Environment.GetEnvironmentVariable("README_PATH") ?? "csharp/README.md";
        var now = DateTimeOffset.UtcNow;
        var progress = ProgressCalculator.Calculate(now);
        var block = ProgressCalculator.Render(progress, now);
        var existing = File.Exists(path) ? File.ReadAllText(path, Encoding.UTF8) : null;
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        File.WriteAllText(path, ProgressCalculator.UpdateReadme(existing, block), new UTF8Encoding(false));
        Console.WriteLine(block);
    }
}
