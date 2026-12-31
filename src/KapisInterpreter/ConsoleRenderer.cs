using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using KapisInterpreter.Localization;

namespace KapisInterpreter;

internal sealed class ConsoleRenderer
{
    private bool _printedSinceTiming;
    private readonly bool _useColors =
        !Console.IsOutputRedirected &&
        Environment.GetEnvironmentVariable("NO_COLOR") is null &&
        !string.Equals(Environment.GetEnvironmentVariable("TERM"), "dumb", StringComparison.OrdinalIgnoreCase) &&
        EnableAnsiColors();

    public ConsoleRenderer()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        TrySetWindowTitle();
    }

    public void Info(string message) => Write(message, "\u001b[36m");
    public void Success(string message) => Write(message, "\u001b[32m");
    public void Warning(string message) => Write(message, "\u001b[33m");
    public void Error(string message) => Write(message, "\u001b[31m", isError: true);
    public void Prompt(string message) => Write(message, "\u001b[35m", newLine: false);
    public void Timing(string message)
    {
        if (_printedSinceTiming)
        {
            Console.Out.WriteLine();
            _printedSinceTiming = false;
        }

        Write(message, "\u001b[90m");
    }
    public void Token(string message) => Write(message, "\u001b[34m");

    public void Print(string message, string colorSpec, bool bold, string language)
    {
        if (string.IsNullOrEmpty(colorSpec))
        {
            Write(message, bold ? "\u001b[1m" : "\u001b[96m");
            _printedSinceTiming = true;
            return;
        }

        if (!TryParseColor(colorSpec, out var red, out var green, out var blue, out var invalidRgb))
        {
            Error(Localizer.Get(language, invalidRgb ? "invalidRgb" : "invalidColor"));
            return;
        }

        var style = bold ? "1;" : string.Empty;
        Write(message, $"\u001b[{style}38;2;{red};{green};{blue}m");
        _printedSinceTiming = true;
    }

    public void Panel(string title, params string[] lines)
    {
        var width = Math.Max(DisplayWidth(title), lines.Length == 0 ? 0 : lines.Max(DisplayWidth)) + 2;
        var border = $"  +-{new string('-', width)}+";
        Write(border, "\u001b[36m");
        Write($"  | {title}{new string(' ', width - DisplayWidth(title))} |", "\u001b[36m");
        Write(border, "\u001b[36m");
        foreach (var line in lines)
        {
            Write($"  | {line}{new string(' ', width - DisplayWidth(line))} |", "\u001b[36m");
        }
        Write(border, "\u001b[36m");
    }

    public void Clear()
    {
        if (Console.IsOutputRedirected)
        {
            return;
        }

        Console.Clear();
    }

    private void Write(string message, string color, bool isError = false, bool newLine = true)
    {
        var writer = isError ? Console.Error : Console.Out;
        if (_useColors)
        {
            writer.Write(color);
            writer.Write(message);
            writer.Write("\u001b[0m");
        }
        else
        {
            writer.Write(message);
        }

        if (newLine)
        {
            writer.WriteLine();
        }
    }

    private static int DisplayWidth(string value) =>
        value.EnumerateRunes().Sum(rune => IsWideRune(rune.Value) ? 2 : 1);

    private static bool IsWideRune(int value) =>
        value is >= 0x1100 and <= 0x11FF
            or >= 0x2E80 and <= 0xA4CF
            or >= 0xAC00 and <= 0xD7AF
            or >= 0xF900 and <= 0xFAFF
            or >= 0xFE10 and <= 0xFE6F
            or >= 0xFF01 and <= 0xFF60
            or >= 0x1F300 and <= 0x1FAFF;

    private static bool EnableAnsiColors()
    {
        if (!OperatingSystem.IsWindows())
        {
            return true;
        }

        return EnableVirtualTerminalProcessing(GetStdHandle(-11)) &&
               EnableVirtualTerminalProcessing(GetStdHandle(-12));
    }

    private static bool EnableVirtualTerminalProcessing(IntPtr handle)
    {
        const uint EnableVirtualTerminalProcessingFlag = 0x0004;
        return GetConsoleMode(handle, out var mode) &&
               SetConsoleMode(handle, mode | EnableVirtualTerminalProcessingFlag);
    }

    private static bool TryParseColor(
        string colorSpec,
        out int red,
        out int green,
        out int blue,
        out bool invalidRgb)
    {
        red = green = blue = 0;
        invalidRgb = false;
        var value = colorSpec.Trim();
        if (value.StartsWith("rgb", StringComparison.OrdinalIgnoreCase))
        {
            invalidRgb = true;
            if (!value.StartsWith("rgb(", StringComparison.OrdinalIgnoreCase) || !value.EndsWith(')'))
            {
                return false;
            }

            var channels = value[4..^1].Split(',');
            if (channels.Length != 3 ||
                !TryParseChannel(channels[0], out red) ||
                !TryParseChannel(channels[1], out green) ||
                !TryParseChannel(channels[2], out blue))
            {
                return false;
            }

            invalidRgb = false;
            return true;
        }

        var hex = value.StartsWith('#') ? value[1..] : value;
        if (hex.Length == 3)
        {
            hex = string.Concat(hex.Select(character => new string(character, 2)));
        }

        return hex.Length == 6 &&
               int.TryParse(hex[..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out red) &&
               int.TryParse(hex[2..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out green) &&
               int.TryParse(hex[4..6], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out blue);
    }

    private static bool TryParseChannel(string value, out int channel) =>
        int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out channel) &&
        channel is >= 0 and <= 255;

    private static void TrySetWindowTitle()
    {
        if (Console.IsOutputRedirected)
        {
            return;
        }

        try
        {
            Console.Title = "Kapi's Interpreter Build";
        }
        catch (IOException)
        {
        }
        catch (PlatformNotSupportedException)
        {
        }
        catch (InvalidOperationException)
        {
        }
        catch (System.Security.SecurityException)
        {
        }
        catch (Win32Exception)
        {
        }
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GetStdHandle(int standardHandle);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetConsoleMode(IntPtr consoleHandle, out uint mode);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetConsoleMode(IntPtr consoleHandle, uint mode);
}
