using System.Text.Json;
using Jint;

namespace KapisInterpreter.Sandbox;

internal sealed class JsSandbox
{
    private readonly ConsoleRenderer _renderer;
    private readonly VirtualFileSystem _fileSystem = new();
    private string _language = "en";
    private Engine _engine;

    public JsSandbox(ConsoleRenderer renderer)
    {
        _renderer = renderer;
        _engine = CreateEngine();
    }

    public string Execute(string source)
    {
        var result = _engine.Evaluate(source);
        return result.IsUndefined() ? string.Empty : result.ToString();
    }

    public string PreviewResult(string source)
    {
        var result = _engine.Evaluate(source);
        return result.IsUndefined() ? string.Empty : result.ToString();
    }

    public IReadOnlyList<string> ListVirtualFiles() => _fileSystem.List();

    public void SetLanguage(string language) => _language = language;

    public string SerializeState() => _engine.Evaluate("JSON.stringify(globalThis.state)").ToString();

    public void RestoreState(string serializedState)
    {
        _engine.SetValue("__restorePayload", serializedState);
        _engine.Execute("""
            Object.defineProperty(globalThis, "state", {
                value: Object.assign(Object.create(null), JSON.parse(__restorePayload)),
                writable: true,
                configurable: true
            });
            delete globalThis.__restorePayload;
            """);
    }

    public void Reset()
    {
        _fileSystem.Clear();
        _engine = CreateEngine();
    }

    private Engine CreateEngine()
    {
        var engine = new Engine(options => options
            .TimeoutInterval(TimeSpan.FromSeconds(1))
            .MaxStatements(100_000)
            .LimitMemory(32_000_000)
            .LimitRecursion(64));

        engine.SetValue("__hostPrint", new Action<string, string>((level, message) =>
        {
            switch (level)
            {
                case "error":
                    _renderer.Error(message);
                    break;
                case "warn":
                    _renderer.Warning(message);
                    break;
                default:
                    _renderer.Info(message);
                    break;
            }
        }));
        engine.SetValue("__hostColoredPrint", new Action<string, string, bool>((message, color, bold) =>
            _renderer.Print(message, color, bold, _language)));
        engine.SetValue("__vfsWrite", new Func<string, string, string>((path, content) =>
            InvokeVfs(() =>
            {
                _fileSystem.Write(path, content);
                return true;
            })));
        engine.SetValue("__vfsRead", new Func<string, string>(path =>
            InvokeVfs(() => _fileSystem.Read(path))));
        engine.SetValue("__vfsDelete", new Func<string, string>(path =>
            InvokeVfs(() => _fileSystem.Delete(path))));
        engine.SetValue("__vfsList", new Func<string>(() => JsonSerializer.Serialize(_fileSystem.List())));
        engine.Execute("""
            const hostPrint = __hostPrint;
            const hostColoredPrint = __hostColoredPrint;
            const hostVfsWrite = __vfsWrite;
            const hostVfsRead = __vfsRead;
            const hostVfsDelete = __vfsDelete;
            const hostVfsList = __vfsList;
            const unwrapVfsResult = response => {
                const result = JSON.parse(response);
                if (!result.ok) throw new Error(result.error);
                return result.value;
            };
            const safeString = value => {
                if (typeof value === "string") return value;
                if (value === null || typeof value !== "object") return String(value);
                try {
                    const seen = new WeakSet();
                    const json = JSON.stringify(value, (key, entry) => {
                        if (entry && typeof entry === "object") {
                            if (seen.has(entry)) return "[Circular]";
                            seen.add(entry);
                        }
                        return entry;
                    });
                    return json === undefined ? String(value) : json;
                } catch {
                    return "[Unserializable]";
                }
            };
            const colorSpecFrom = value => {
                if (Array.isArray(value) && value.length === 3) {
                    return `rgb(${value.map(safeString).join(",")})`;
                }
                if (typeof value === "string") return value;
                return value === undefined ? "" : safeString(value);
            };
            const print = (...args) => {
                let values = args;
                let color = "";
                let bold = false;
                if (args.length === 1 && args[0] !== null && typeof args[0] === "object" &&
                    !Array.isArray(args[0]) && Object.prototype.hasOwnProperty.call(args[0], "text") &&
                    (Object.prototype.hasOwnProperty.call(args[0], "color") ||
                     Object.prototype.hasOwnProperty.call(args[0], "bold"))) {
                    values = [args[0].text];
                    color = colorSpecFrom(args[0].color);
                    bold = Boolean(args[0].bold);
                } else if (args.length === 2 && Array.isArray(args[1]) && args[1].length === 3) {
                    values = [args[0]];
                    color = colorSpecFrom(args[1]);
                } else if (args.length === 2 && typeof args[1] === "string" &&
                    (/^#?(?:[0-9a-f]{3}|[0-9a-f]{6})$/i.test(args[1]) || /^rgb/i.test(args[1]))) {
                    values = [args[0]];
                    color = args[1];
                } else if (args.length === 4 && typeof args[0] === "string" &&
                    args.slice(1).every(value => typeof value === "number")) {
                    values = [args[0]];
                    color = `rgb(${args.slice(1).join(",")})`;
                }
                hostColoredPrint(values.map(safeString).join(" "), color, bold);
            };
            delete globalThis.__hostPrint;
            delete globalThis.__hostColoredPrint;
            delete globalThis.__vfsWrite;
            delete globalThis.__vfsRead;
            delete globalThis.__vfsDelete;
            delete globalThis.__vfsList;
            globalThis.console = Object.freeze({
                log: (...args) => { hostPrint("log", args.map(safeString).join(" ")); },
                warn: (...args) => { hostPrint("warn", args.map(safeString).join(" ")); },
                error: (...args) => { hostPrint("error", args.map(safeString).join(" ")); }
            });
            Object.defineProperty(globalThis, "print", {
                value: print,
                writable: false,
                configurable: false
            });
            globalThis.vfs = Object.freeze({
                write: (path, content) => { unwrapVfsResult(hostVfsWrite(String(path), String(content))); },
                read: path => unwrapVfsResult(hostVfsRead(String(path))),
                delete: path => unwrapVfsResult(hostVfsDelete(String(path))),
                list: () => JSON.parse(hostVfsList())
            });
            Object.defineProperty(globalThis, "state", {
                value: Object.create(null),
                writable: true,
                configurable: true
            });
            """);

        return engine;
    }

    private static string InvokeVfs<T>(Func<T> operation)
    {
        try
        {
            return JsonSerializer.Serialize(new { ok = true, value = operation() });
        }
        catch (ArgumentException exception)
        {
            return JsonSerializer.Serialize(new { ok = false, error = exception.Message });
        }
    }
}
