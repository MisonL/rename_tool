using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace RenameTool;

internal static class Program
{
    private static bool s_debugEnabled;

    [STAThread]
    private static int Main()
    {
        var args = Environment.GetCommandLineArgs().Skip(1).ToArray();
        var parsed = Arguments.Parse(args);

        Logger.Initialize(parsed.DebugEnabled);
        s_debugEnabled = parsed.DebugEnabled;
        Logger.Log($"调试模式: {(s_debugEnabled ? "启用" : "关闭")}");
        Logger.Log($"命令行参数: {string.Join(' ', args)}");

        try
        {
            if (parsed.ShowHelp)
            {
                Logger.Log("用户请求帮助信息");
                WriteHelp();
                return 2;
            }

            if (parsed.Error is { } parseError)
            {
                Logger.Log($"参数解析错误: {parseError}");
                WriteError(parseError);
                return 2;
            }

            var requestedName = parsed.RequestedName;
            if (string.IsNullOrWhiteSpace(requestedName))
            {
                var resolvedPath = ConfigProvider.ResolvePath(parsed.ConfigPath);
                Logger.Log($"尝试从配置文件读取，路径: {resolvedPath ?? "<默认路径不可解析>"}");
                requestedName = ConfigProvider.ReadName(parsed.ConfigPath);
            }

            if (string.IsNullOrWhiteSpace(requestedName))
            {
                Logger.Log("未获取到有效计算机名");
                WriteError("未提供计算机名，请使用 --name 或配置文件。");
                return 3;
            }

            Logger.Log($"待设置的计算机名: {requestedName}");

            if (!NameValidator.TryValidate(requestedName, out var validationError))
            {
                Logger.Log($"名称校验失败: {validationError}");
                WriteError(validationError ?? "计算机名无效");
                return 4;
            }

            Logger.Log("名称校验通过");

            if (!TrySetComputerName(requestedName!, out var renameError))
            {
                Logger.Log(renameError is null ? "调用 SetComputerNameEx 失败" : renameError);
                WriteError(renameError ?? "计算机名修改失败");
                return 5;
            }

            Logger.Log("计算机名修改成功，需重启后生效");
            return 0;
        }
        catch (Exception ex)
        {
            Logger.Log($"出现未处理异常: {ex}");
            WriteError($"程序执行出现异常: {ex.Message}");
            return 1;
        }
        finally
        {
            Logger.Shutdown();
        }
    }

    private static bool TrySetComputerName(string name, out string? error)
    {
        if (!NativeMethods.SetComputerNameEx(NativeMethods.ComputerNameFormat.ComputerNamePhysicalNetBIOS, name))
        {
            var code = Marshal.GetLastWin32Error();
            error = $"更新 NetBIOS 名称失败: {NativeMethods.GetErrorMessage(code)}";
            Logger.Log(error);
            return false;
        }

        if (!NativeMethods.SetComputerNameEx(NativeMethods.ComputerNameFormat.ComputerNamePhysicalDnsHostname, name))
        {
            var code = Marshal.GetLastWin32Error();
            error = $"更新 DNS 主机名失败: {NativeMethods.GetErrorMessage(code)}";
            Logger.Log(error);
            return false;
        }

        error = null;
        return true;
    }

    private static void WriteHelp()
    {
        const string help = "用法: RenameTool.exe [--name 计算机名] [--config 配置路径] [--debug]\n" +
                            "说明:\n" +
                            "  --name    直接指定新的计算机名。\n" +
                            "  --config  指定配置文件路径，默认与程序同目录下的 config.ini。\n" +
                            "  --debug   输出调试日志并生成 rename_tool_debug.log。\n" +
                            "  --help    显示此帮助信息。";
        WriteLine(help);
    }

    private static void WriteError(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return;
        }

        WriteLine(message);
    }

    private static void WriteLine(string message)
    {
        Logger.Log(message);
        try
        {
            if (s_debugEnabled || Environment.UserInteractive)
            {
                Console.Error.WriteLine(message);
            }
        }
        catch (IOException)
        {
            // 忽略无法写入的情况。
        }
    }
}
