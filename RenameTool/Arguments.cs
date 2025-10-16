using System;
using System.Collections.Generic;

namespace RenameTool;

internal sealed class Arguments
{
    private Arguments()
    {
    }

    public bool ShowHelp { get; private init; }

    public string? RequestedName { get; private init; }

    public string? ConfigPath { get; private init; }

    public string? Error { get; private init; }

    public bool DebugEnabled { get; private init; }

    public static Arguments Parse(string[] args)
    {
        if (args.Length == 0)
        {
            return new Arguments();
        }

        using var enumerator = ((IEnumerable<string>)args).GetEnumerator();

        string? name = null;
        string? config = null;
        string? error = null;
        bool help = false;
        bool debug = false;

        while (enumerator.MoveNext())
        {
            var current = enumerator.Current;
            if (current is null)
            {
                continue;
            }

            switch (current)
            {
                case "--help":
                case "-h":
                case "-?":
                    help = true;
                    break;

                case "--name":
                    if (!TryReadValue(enumerator, out name))
                    {
                        error = "缺少 --name 参数值";
                        goto Exit;
                    }

                    break;

                case "--config":
                    if (!TryReadValue(enumerator, out config))
                    {
                        error = "缺少 --config 参数值";
                        goto Exit;
                    }

                    break;

                case "--debug":
                    debug = true;
                    break;

                default:
                    error = $"未知参数: {current}";
                    goto Exit;
            }
        }

    Exit:
        if (help)
        {
            return new Arguments { ShowHelp = true };
        }

        return new Arguments
        {
            RequestedName = name,
            ConfigPath = config,
            Error = error,
            DebugEnabled = debug
        };
    }

    private static bool TryReadValue(IEnumerator<string> enumerator, out string? value)
    {
        if (!enumerator.MoveNext())
        {
            value = null;
            return false;
        }

        value = enumerator.Current;
        return !string.IsNullOrWhiteSpace(value);
    }
}
