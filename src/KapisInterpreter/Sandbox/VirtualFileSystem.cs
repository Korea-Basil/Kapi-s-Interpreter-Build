namespace KapisInterpreter.Sandbox;

internal sealed class VirtualFileSystem
{
    private const int MaxFileCharacters = 1_000_000;
    private const int MaxTotalCharacters = 8_000_000;
    private readonly Dictionary<string, string> _files = new(StringComparer.Ordinal);

    public void Write(string path, string content)
    {
        var normalized = Normalize(path);
        if (content.Length > MaxFileCharacters)
        {
            throw new ArgumentException("Virtual file exceeds the 1,000,000 character limit.");
        }

        var existingLength = _files.TryGetValue(normalized, out var existing) ? existing.Length : 0;
        var totalLength = _files.Values.Sum(value => value.Length) - existingLength + content.Length;
        if (totalLength > MaxTotalCharacters)
        {
            throw new ArgumentException("Virtual file system exceeds the 8,000,000 character limit.");
        }

        _files[normalized] = content;
    }

    public string? Read(string path) => _files.TryGetValue(Normalize(path), out var content) ? content : null;

    public bool Delete(string path) => _files.Remove(Normalize(path));

    public IReadOnlyList<string> List() => _files.Keys.Order(StringComparer.Ordinal).ToArray();

    public void Clear() => _files.Clear();

    private static string Normalize(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || path.StartsWith('/') || path.StartsWith('\\') ||
            path.Contains(':') || path.Contains('\0'))
        {
            throw new ArgumentException("Virtual paths must be relative and cannot contain a drive or root.");
        }

        var segments = path.Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (segments.Length == 0 || segments.Any(segment => segment is "." or ".."))
        {
            throw new ArgumentException("Virtual paths cannot contain '.' or '..' segments.");
        }

        return string.Join('/', segments);
    }
}
