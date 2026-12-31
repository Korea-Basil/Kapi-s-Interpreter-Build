namespace KapisInterpreter.Commands;

internal readonly record struct ReplCommand(string Name, string Argument);

internal static class CommandParser
{
    private static readonly HashSet<string> BuiltIns = new(StringComparer.OrdinalIgnoreCase)
    {
        "help", "lang", "clear", "reset", "vfs", "bench", "tokens", "ast",
        "snapshot", "restore", "snapshots", "banner", "exit", "quit", "analyze", "js"
    };

    public static bool TryParse(string line, out ReplCommand command)
    {
        var trimmed = line.TrimStart();
        var separator = trimmed.IndexOfAny([' ', '\t']);
        var name = separator < 0 ? trimmed : trimmed[..separator];
        if (!BuiltIns.Contains(name))
        {
            command = default;
            return false;
        }

        command = new ReplCommand(
            name.ToLowerInvariant(),
            separator < 0 ? string.Empty : trimmed[(separator + 1)..].Trim());
        return true;
    }
}
