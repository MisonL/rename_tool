using System;
using System.Runtime.InteropServices;

namespace RenameTool;

internal static class NativeMethods
{
    internal enum ComputerNameFormat : uint
    {
        ComputerNamePhysicalNetBIOS = 4,
        ComputerNamePhysicalDnsHostname = 5
    }

    private const int FormatMessageAllocateBuffer = 0x00000100;
    private const int FormatMessageIgnoreInserts = 0x00000200;
    private const int FormatMessageFromSystem = 0x00001000;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool SetComputerNameEx(ComputerNameFormat NameType, string lpBuffer);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern int FormatMessageW(int dwFlags, IntPtr lpSource, int dwMessageId, int dwLanguageId, ref IntPtr lpBuffer, int nSize, IntPtr Arguments);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr LocalFree(IntPtr hMem);

    internal static string GetErrorMessage(int errorCode)
    {
        var flags = FormatMessageAllocateBuffer | FormatMessageFromSystem | FormatMessageIgnoreInserts;
        IntPtr buffer = IntPtr.Zero;
        try
        {
            var length = FormatMessageW(flags, IntPtr.Zero, errorCode, 0, ref buffer, 0, IntPtr.Zero);
            if (length == 0 || buffer == IntPtr.Zero)
            {
                return $"错误码: {errorCode}";
            }

            var message = Marshal.PtrToStringUni(buffer);
            if (string.IsNullOrWhiteSpace(message))
            {
                return $"错误码: {errorCode}";
            }

            var normalized = message.Replace('\r', ' ').Replace('\n', ' ').Trim();
            return $"{normalized} (0x{errorCode:X})";
        }
        finally
        {
            if (buffer != IntPtr.Zero)
            {
                LocalFree(buffer);
            }
        }
    }
}
