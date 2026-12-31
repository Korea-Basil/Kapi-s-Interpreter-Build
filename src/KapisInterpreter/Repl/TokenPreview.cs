using System.Text.RegularExpressions;

namespace KapisInterpreter.Repl;

internal static partial class TokenPreview
{
    private static readonly Regex TokenPattern = CreateTokenPattern();

    public static IReadOnlyList<string> GetTokens(string source) =>
        TokenPattern.Matches(source)
            .Select(match =>
            {
                var group = match.Groups.Cast<Group>().First(candidate => candidate.Success && candidate.Name != "0");
                return $"{group.Name}: {group.Value}";
            })
            .Take(24)
            .ToArray();

    [GeneratedRegex(@"(?<comment>//[^\r\n]*|/\*[\s\S]*?\*/)|(?<string>""(?:\\.|[^""\\])*""|'(?:\\.|[^'\\])*')|(?<number>\b\d+(?:\.\d+)?\b)|(?<identifier>\b[A-Za-z_$][\w$]*\b)|(?<operator>===|!==|=>|==|!=|<=|>=|&&|\|\||\?\?|[+\-*\/%=<>!&|?:])|(?<punct>[{}()[\].,;])", RegexOptions.CultureInvariant)]
    private static partial Regex CreateTokenPattern();
}
