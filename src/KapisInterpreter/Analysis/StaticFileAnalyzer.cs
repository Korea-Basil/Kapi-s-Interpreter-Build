using System.Text.RegularExpressions;

namespace KapisInterpreter.Analysis;

internal sealed record FileAnalysis(
    string FileName,
    string FullPath,
    long SizeBytes,
    int LineCount,
    string Source,
    IReadOnlyList<string> Heuristics,
    IReadOnlyList<string> Indicators)
{
    public bool IsSuspicious => Indicators.Count > 0;
}

internal sealed class StaticFileAnalyzer
{
    private static readonly (string Key, Regex Pattern)[] RiskPatterns =
    [
        ("riskEval", new Regex(@"\beval\s*\(", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
        ("riskFunction", new Regex(@"\bFunction\s*\(", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
        ("riskRequire", new Regex(@"\brequire\s*\(", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
        ("riskProcess", new Regex(@"\bprocess\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
        ("riskChildProcess", new Regex(@"\bchild_process\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
        ("riskNetwork", new Regex(@"\bfetch\s*\(|\bXMLHttpRequest\b|\bWebSocket\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
        ("riskFileSystem", new Regex(@"\bfs\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
        ("riskShell", new Regex(@"\bpowershell(?:\.exe)?\b|\bpwsh(?:\.exe)?\b|\bcmd(?:\.exe)?\s*/c\b|\b(?:invoke-expression|start-process)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
        ("riskHexBlob", new Regex(@"\b0x[0-9a-f]{64,}\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
        ("riskBase64Blob", new Regex(@"(?<![A-Za-z0-9+/])[A-Za-z0-9+/]{128,}={0,2}(?![A-Za-z0-9+/])", RegexOptions.CultureInvariant)),
        ("riskFromCharCode", new Regex(@"(?:String\s*\.\s*)?fromCharCode\s*\(\s*(?:\d{1,3}\s*,\s*){7,}|\bfromCharCode\b[\s\S]{0,300}\bfromCharCode\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
    ];

    private static readonly (string Key, Regex Pattern)[] HeuristicPatterns =
    [
        ("behaviorLoops", new Regex(@"\b(?:for|while|do)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
        ("behaviorFunctions", new Regex(@"\bfunction\b|=>", RegexOptions.CultureInvariant)),
        ("behaviorMath", new Regex(@"\bMath\s*\.|(?:\+\+|--|[+\-*\/%])", RegexOptions.CultureInvariant)),
        ("behaviorVfs", new Regex(@"\bvfs\s*\.", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
        ("behaviorStrings", new Regex(@"\b(?:replace|split|join|substring|slice|toLowerCase|toUpperCase)\s*\(|`", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
    ];

    public FileAnalysis Analyze(string path)
    {
        var fullPath = Path.GetFullPath(path);
        var file = new FileInfo(fullPath);
        if (!file.Exists)
        {
            throw new FileNotFoundException("The selected JavaScript file does not exist.", fullPath);
        }

        if (!string.Equals(file.Extension, ".js", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Only .js files can be analyzed.");
        }

        var source = File.ReadAllText(fullPath);
        var indicators = RiskPatterns
            .Where(item => item.Pattern.IsMatch(source))
            .Select(item => item.Key)
            .ToArray();
        var heuristics = HeuristicPatterns
            .Where(item => item.Pattern.IsMatch(source))
            .Select(item => item.Key)
            .ToArray();

        return new FileAnalysis(
            file.Name,
            fullPath,
            file.Length,
            CountLines(source),
            source,
            heuristics,
            indicators);
    }

    private static int CountLines(string source)
    {
        if (source.Length == 0)
        {
            return 0;
        }

        var lineBreaks = 0;
        for (var index = 0; index < source.Length; index++)
        {
            if (source[index] == '\r')
            {
                lineBreaks++;
                if (index + 1 < source.Length && source[index + 1] == '\n')
                {
                    index++;
                }
            }
            else if (source[index] == '\n')
            {
                lineBreaks++;
            }
        }

        return lineBreaks + (source[^1] is '\r' or '\n' ? 0 : 1);
    }
}
