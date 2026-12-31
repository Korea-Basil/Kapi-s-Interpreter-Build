using System.Text.Json;
using Jint;

namespace KapisInterpreter.Sandbox;

internal sealed class JsSandbox
{
    private readonly ConsoleRenderer _renderer;
    private readonly VirtualFileSystem _fileSystem = new();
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
            const print = (...args) => { hostPrint("log", args.map(safeString).join(" ")); };
            delete globalThis.__hostPrint;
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
