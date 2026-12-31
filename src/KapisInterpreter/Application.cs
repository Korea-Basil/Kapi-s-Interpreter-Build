using KapisInterpreter.Localization;
using KapisInterpreter.Repl;
using KapisInterpreter.Sandbox;

namespace KapisInterpreter;

internal static class Application
{
    public static int Run(string[] args)
    {
        var renderer = new ConsoleRenderer();
        var language = "en";
        string? scriptPath = null;

        for (var index = 0; index < args.Length; index++)
        {
            switch (args[index])
            {
                case "--lang" when index + 1 < args.Length:
                    language = args[++index].ToLowerInvariant();
                    if (language is not ("en" or "ko"))
                    {
                        renderer.Error(Localizer.Get("en", "languageInvalid"));
                        return 2;
                    }
                    break;
                case "--lang":
                    renderer.Error(Localizer.Get(language, "usage"));
                    return 2;
                case "--help":
                case "-h":
                    renderer.Info(Localizer.Get(language, "help"));
                    return 0;
                default:
                    if (scriptPath is not null)
                    {
                        renderer.Error(Localizer.Get(language, "usage"));
                        return 2;
                    }
                    scriptPath = args[index];
                    break;
            }
        }

        var repl = new ReplSession(new JsSandbox(renderer), renderer, language);
        if (scriptPath is not null)
        {
            return repl.RunFile(scriptPath) ? 0 : 1;
        }

        renderer.Panel(
            Localizer.Get(language, "welcome"),
            Localizer.Get(language, "startupHint"),
            Localizer.Get(language, "startupExit"));
        repl.RunInteractive();
        return 0;
    }
}
