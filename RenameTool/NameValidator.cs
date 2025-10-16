using System;

namespace RenameTool;

internal static class NameValidator
{
    private const int MaxHostnameLength = 63;
    private const int MaxNetBiosLength = 15;

    public static bool TryValidate(string? name, out string? error)
    {
        error = null;

        if (string.IsNullOrWhiteSpace(name))
        {
            error = "计算机名不能为空";
            return false;
        }

        var trimmed = name.Trim();
        if (!ReferenceEquals(name, trimmed))
        {
            error = "计算机名不应包含前后空白";
            return false;
        }

        if (trimmed.Length is < 1 or > MaxHostnameLength)
        {
            error = $"计算机名长度须在 1-{MaxHostnameLength} 之间";
            return false;
        }

        if (trimmed[0] == '-' || trimmed[^1] == '-')
        {
            error = "计算机名不能以连字符开始或结束";
            return false;
        }

        for (var i = 0; i < trimmed.Length; i++)
        {
            if (!IsValidCharacter(trimmed[i]))
            {
                error = "计算机名仅允许字母、数字和连字符";
                return false;
            }
        }

        var netBiosLength = Math.Min(trimmed.Length, MaxNetBiosLength);
        for (var i = 0; i < netBiosLength; i++)
        {
            var c = trimmed[i];
            if (!IsValidCharacter(c))
            {
                error = "计算机名前 15 个字符必须符合 NetBIOS 命名规则";
                return false;
            }

            if (i == netBiosLength - 1 && c == '-')
            {
                error = "NetBIOS 名称不能以连字符结尾";
                return false;
            }
        }

        return true;
    }

    private static bool IsValidCharacter(char c) =>
        (c is >= 'A' and <= 'Z') ||
        (c is >= 'a' and <= 'z') ||
        (c is >= '0' and <= '9') ||
        c == '-';
}
