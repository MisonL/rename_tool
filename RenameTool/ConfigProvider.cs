using System;
using System.IO;
using System.Text;

namespace RenameTool;

internal static class ConfigProvider
{
    private const string DefaultConfigFileName = "config.ini";
    private const string KeyName = "computer_name";

    public static string? ReadName(string? customPath)
    {
        var path = ResolvePath(customPath);
        if (path is null || !File.Exists(path))
        {
            return null;
        }

        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);

        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            var trimmed = line.Trim();
            if (trimmed.Length == 0 || trimmed.StartsWith('#'))
            {
                continue;
            }

            var separatorIndex = trimmed.IndexOf('=');
            if (separatorIndex < 0)
            {
                continue;
            }

            var key = trimmed[..separatorIndex].Trim();
            if (!key.Equals(KeyName, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var value = trimmed[(separatorIndex + 1)..].Trim();
            return string.IsNullOrEmpty(value) ? null : value;
        }

        return null;
    }

    internal static string? ResolvePath(string? customPath)
    {
        if (!string.IsNullOrWhiteSpace(customPath))
        {
            return Path.GetFullPath(customPath);
        }

        return Path.Combine(AppContext.BaseDirectory, DefaultConfigFileName);
    }
}
