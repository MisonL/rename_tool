using System;
using System.IO;
using System.Text;

namespace RenameTool;

internal static class Logger
{
    private static readonly object SyncRoot = new();
    private static StreamWriter? _writer;
    private static bool _enabled;

    public static void Initialize(bool enabled)
    {
        lock (SyncRoot)
        {
            _enabled = enabled;
            DisposeWriter();

            if (!enabled)
            {
                return;
            }

            try
            {
                var path = Path.Combine(Environment.CurrentDirectory, "rename_tool_debug.log");
                var stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read);
                _writer = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
                {
                    AutoFlush = true
                };

                WriteInternal($"调试日志初始化，路径: {path}");
            }
            catch
            {
                _enabled = false;
                DisposeWriter();
            }
        }
    }

    public static void Log(string message)
    {
        if (!_enabled)
        {
            return;
        }

        lock (SyncRoot)
        {
            WriteInternal(message);
        }
    }

    public static void Shutdown()
    {
        lock (SyncRoot)
        {
            WriteInternal("调试日志结束");
            DisposeWriter();
            _enabled = false;
        }
    }

    private static void WriteInternal(string message)
    {
        if (_writer is null)
        {
            return;
        }

        try
        {
            _writer.WriteLine($"[{DateTime.Now:O}] {message}");
        }
        catch
        {
            DisposeWriter();
            _enabled = false;
        }
    }

    private static void DisposeWriter()
    {
        _writer?.Dispose();
        _writer = null;
    }
}
