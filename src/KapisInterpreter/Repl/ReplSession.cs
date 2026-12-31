using System.Diagnostics;
using System.Globalization;
using KapisInterpreter.Analysis;
using KapisInterpreter.Commands;
using KapisInterpreter.Localization;
using KapisInterpreter.Sandbox;

namespace KapisInterpreter.Repl;

internal sealed class ReplSession
{
    private readonly JsSandbox _sandbox;
    private readonly ConsoleRenderer _renderer;
    private readonly StaticFileAnalyzer _analyzer = new();
    private readonly Dictionary<string, string> _snapshots = new(StringComparer.Ordinal);
    private string _language;

    public ReplSession(JsSandbox sandbox, ConsoleRenderer renderer, string language)
    {
        _sandbox = sandbox;
        _renderer = renderer;
        _language = language;
        _sandbox.SetLanguage(language);
    }

    public void RunInteractive()
    {
        while (true)
        {
            _renderer.Prompt(Localizer.Get(_language, "prompt"));
            var line = Console.ReadLine();
            if (line is null)
            {
                break;
            }

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (CommandParser.TryParse(line, out var command))
            {
                if (!HandleCommand(command))
                {
                    break;
                }
            }
            else
            {
                RunScript(line, "REPL", showResult: true);
            }
        }
    }

    public bool RunFile(string path)
    {
        if (!TryAnalyze(path, out var analysis))
        {
            return false;
        }

        if (analysis.IsSuspicious)
        {
            DisplayAnalysis(analysis);
            DisplayRiskRefusal();
            return false;
        }

        return RunScript(analysis.Source, analysis.FullPath);
    }

    public bool RunScript(string source, string sourceName, bool showResult = false)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var result = _sandbox.Execute(source);
            stopwatch.Stop();
            if (showResult && result.Length > 0)
            {
                _renderer.Info($"=> {result}");
            }
            _renderer.Timing(Localizer.Format(_language, "executionTime", stopwatch.Elapsed.TotalMilliseconds));
            return true;
        }
        catch (Exception exception) when (IsScriptException(exception))
        {
            stopwatch.Stop();
            _renderer.Error(Localizer.Format(_language, "executionError", $"{sourceName}: {exception.Message}"));
            return false;
        }
    }

    private bool HandleCommand(ReplCommand command)
    {
        var argument = Unquote(command.Argument);
        switch (command.Name)
        {
            case "help":
                if (RequireNoArgument(command))
                {
                    _renderer.Info(Localizer.Get(_language, "help"));
                }
                break;
            case "lang":
                if (argument is "en" or "ko")
                {
                    _language = argument;
                    _sandbox.SetLanguage(_language);
                    _renderer.Success(Localizer.Get(_language, "languageChanged"));
                }
                else
                {
                    _renderer.Warning(Localizer.Get(_language, "languageInvalid"));
                    DisplayCollisionHint();
                }
                break;
            case "clear":
                if (!RequireNoArgument(command))
                {
                    break;
                }
                _renderer.Clear();
                break;
            case "reset":
                if (!RequireNoArgument(command))
                {
                    break;
                }
                _sandbox.Reset();
                _snapshots.Clear();
                _renderer.Success(Localizer.Get(_language, "reset"));
                break;
            case "vfs":
                if (RequireNoArgument(command))
                {
                    DisplayVirtualFiles();
                }
                break;
            case "bench":
                if (RequireNoArgument(command))
                {
                    RunBenchmark();
                }
                break;
            case "tokens":
            case "ast":
                DisplayTokens(command.Argument);
                break;
            case "snapshot":
                SaveSnapshot(string.IsNullOrEmpty(argument) ? "default" : argument);
                break;
            case "restore":
                RestoreSnapshot(string.IsNullOrEmpty(argument) ? "default" : argument);
                break;
            case "snapshots":
                if (RequireNoArgument(command))
                {
                    DisplaySnapshots();
                }
                break;
            case "banner":
                if (RequireNoArgument(command))
                {
                    _renderer.Success(Localizer.Get(_language, "banner"));
                }
                break;
            case "analyze":
                AnalyzeFile(argument);
                break;
            case "js":
                if (string.IsNullOrWhiteSpace(command.Argument))
                {
                    _renderer.Warning(Localizer.Get(_language, "jsUsage"));
                }
                else
                {
                    RunScript(command.Argument, "REPL", showResult: true);
                }
                break;
            case "exit":
            case "quit":
                if (!RequireNoArgument(command))
                {
                    break;
                }
                _renderer.Info(Localizer.Get(_language, "bye"));
                return false;
        }

        return true;
    }

    private bool RequireNoArgument(ReplCommand command)
    {
        if (string.IsNullOrEmpty(command.Argument))
        {
            return true;
        }

        _renderer.Warning(Localizer.Format(_language, "commandTakesNoArgs", command.Name));
        DisplayCollisionHint();
        return false;
    }

    private void DisplayCollisionHint() => _renderer.Info(Localizer.Get(_language, "collisionHint"));

    private void DisplayVirtualFiles()
    {
        var files = _sandbox.ListVirtualFiles();
        if (files.Count == 0)
        {
            _renderer.Info(Localizer.Get(_language, "vfsEmpty"));
            return;
        }

        _renderer.Info(Localizer.Get(_language, "vfsHeader"));
        foreach (var file in files)
        {
            _renderer.Token($"  {file}");
        }
    }

    private void RunBenchmark()
    {
        const int iterations = 10_000;
        var stopwatch = Stopwatch.StartNew();
        var result = _sandbox.PreviewResult($"var benchTotal = 0; for (var benchIndex = 0; benchIndex < {iterations}; benchIndex++) benchTotal += benchIndex; benchTotal");
        stopwatch.Stop();
        _renderer.Timing(Localizer.Format(_language, "benchmark", iterations, stopwatch.Elapsed.TotalMilliseconds, result));
    }

    private void DisplayTokens(string source)
    {
        if (string.IsNullOrWhiteSpace(source))
        {
            _renderer.Warning(Localizer.Get(_language, "tokensEmpty"));
            return;
        }

        var tokens = TokenPreview.GetTokens(source);
        if (tokens.Count == 0)
        {
            _renderer.Warning(Localizer.Get(_language, "tokensEmpty"));
            return;
        }

        foreach (var token in tokens)
        {
            _renderer.Token(token);
        }
    }

    private void SaveSnapshot(string name)
    {
        _snapshots[name] = _sandbox.SerializeState();
        _renderer.Success(Localizer.Format(_language, "snapshotSaved", name));
    }

    private void RestoreSnapshot(string name)
    {
        if (!_snapshots.TryGetValue(name, out var serializedState))
        {
            _renderer.Warning(Localizer.Format(_language, "snapshotMissing", name));
            return;
        }

        _sandbox.RestoreState(serializedState);
        _renderer.Success(Localizer.Format(_language, "snapshotRestored", name));
    }

    private void DisplaySnapshots()
    {
        if (_snapshots.Count == 0)
        {
            _renderer.Info(Localizer.Get(_language, "snapshotsEmpty"));
            return;
        }

        _renderer.Info(Localizer.Get(_language, "snapshotsHeader"));
        foreach (var name in _snapshots.Keys.Order(StringComparer.Ordinal))
        {
            _renderer.Token($"  {name}");
        }
    }

    private void AnalyzeFile(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            _renderer.Warning(Localizer.Get(_language, "analyzeUsage"));
            return;
        }

        if (!TryAnalyze(path, out var analysis))
        {
            return;
        }

        DisplayAnalysis(analysis);
        if (analysis.IsSuspicious)
        {
            DisplayRiskRefusal();
        }
    }

    private bool TryAnalyze(string path, out FileAnalysis analysis)
    {
        try
        {
            analysis = _analyzer.Analyze(path);
            return true;
        }
        catch (FileNotFoundException)
        {
            _renderer.Error(Localizer.Format(_language, "fileNotFound", path));
        }
        catch (UnauthorizedAccessException exception)
        {
            _renderer.Error(Localizer.Format(_language, "fileReadError", exception.Message));
        }
        catch (IOException exception)
        {
            _renderer.Error(Localizer.Format(_language, "fileReadError", exception.Message));
        }
        catch (ArgumentException)
        {
            _renderer.Error(Localizer.Get(_language, "analysisError"));
        }

        analysis = null!;
        return false;
    }

    private void DisplayAnalysis(FileAnalysis analysis)
    {
        var behaviors = analysis.Heuristics.Count == 0
            ? Localizer.Get(_language, "behaviorNone")
            : string.Join(", ", analysis.Heuristics.Select(key => Localizer.Get(_language, key)));
        var sizeKb = analysis.SizeBytes / 1024d;
        _renderer.Panel(
            Localizer.Get(_language, "analysisTitle"),
            Localizer.Format(_language, "analysisFile", analysis.FileName),
            Localizer.Format(_language, "analysisPath", analysis.FullPath),
            Localizer.Format(_language, "analysisSize", analysis.SizeBytes.ToString("N0", CultureInfo.InvariantCulture), sizeKb.ToString("N2", CultureInfo.InvariantCulture)),
            Localizer.Format(_language, "analysisLines", analysis.LineCount),
            Localizer.Format(_language, "analysisBehavior", behaviors));

        if (analysis.IsSuspicious)
        {
            _renderer.Warning(Localizer.Get(_language, "analysisRiskHeader"));
            foreach (var indicator in analysis.Indicators)
            {
                _renderer.Warning($"  - {Localizer.Get(_language, indicator)}");
            }
        }
        else
        {
            _renderer.Success(Localizer.Get(_language, "analysisNoRisk"));
        }
    }

    private void DisplayRiskRefusal()
    {
        _renderer.Error(Localizer.Get(_language, "suspiciousWarning"));
    }

    private static string Unquote(string value)
    {
        if (value.Length >= 2 && value[0] == value[^1] && value[0] is '"' or '\'')
        {
            return value[1..^1];
        }

        return value;
    }

    private static bool IsScriptException(Exception exception) =>
        exception is Jint.JintException or TimeoutException or ArgumentException;
}
