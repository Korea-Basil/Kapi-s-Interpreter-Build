# Kapi's Interpreter

A console JavaScript runner and REPL built with .NET 8 and [Jint](https://github.com/sebastienros/jint) 4.19.0.
Jint is an embeddable ECMAScript interpreter; no browser, Node.js runtime, or JavaScript-to-.NET bridge package is used.
The grouped `help` output documents `print(...values)` in English and Korean. On interactive startup, the console title is set to `Kapi's Interpreter Build` when the host permits it; redirected or unsupported consoles are left unchanged.

## Build and run

```powershell
dotnet run --project .\src\KapisInterpreter -- --help
dotnet run --project .\src\KapisInterpreter
dotnet run --project .\src\KapisInterpreter -- --lang ko .\examples\hello.js
```

With no arguments, the console app starts the interactive REPL. Pass a script path to execute it; on Windows, you can also drag a `.js` file onto the published executable. Use `--lang en` or `--lang ko` for the initial UI language.

### Publish a Windows executable

Run the included PowerShell script from the project root:

```powershell
.\publish-exe.ps1
```

It publishes a self-contained, single-file `win-x64` executable to `.\dist\Kapi's Interpreter.exe`. Double-click the executable to open the interactive REPL, or drag a JavaScript file onto it to run the script. ANSI colors are enabled for supported interactive Windows consoles and disabled when output is redirected or the console does not support them.

## REPL commands

Built-in commands are recognized at the start of a line; other input is evaluated as JavaScript. Enter `help` for bilingual, grouped usage examples. If JavaScript begins with a command name, prefix it with `js `, for example `js help + 1`.

- `help`, `lang en|ko`, `clear`, `reset`, `exit` / `quit`
- `vfs`, `snapshot [name]`, `restore [name]`, `snapshots`
- `analyze <path>`, `ast <code>` / `tokens <code>`, `bench`, `banner`
- `js <code>` forces JavaScript evaluation when a command name would otherwise take precedence

JavaScript has `print(...)`, `console.log/warn/error`, `vfs.write/read/delete/list`, and a persistent `state` object. `print` defaults to bright cyan, evaluates normal JavaScript expressions, accepts multiple values, and safely stringifies circular objects. Its output is separated from the following execution-time line. It also supports hex (`#f6c`, `FF66CC`), RGB arrays/tuples, `rgb(...)` strings, and `{ text, color, bold }` styles; RGB channels are validated as integers from 0–255. ANSI-capable consoles render 24-bit truecolor; redirected or unsupported output falls back to plain text. For example:

```javascript
state.count = (state.count || 0) + 1;
vfs.write("data/count.txt", String(state.count));
print("Answer:", 6 * 7, "Saved:", vfs.read("data/count.txt"));
print("카피 잘생김", "#FF66CC");
print("RGB tuple", 255, 102, 204);
print("CSS color", "rgb(255, 102, 204)");
print({ text: "카피 잘생김", color: [255, 102, 204], bold: true });
```

`vfs` accepts relative virtual paths only. Rooted paths, drive prefixes, and `.` or `..` path segments are rejected. Individual files and the aggregate virtual file store are size-limited.

## Static file analysis

`analyze <path>` reads a `.js` file without executing it and reports its name, full path, size, line count, and heuristic behavior categories. It scans for dynamic evaluation, host/process and network APIs, filesystem and shell references, and large encoded blobs. Quoted paths with spaces are supported:

```text
analyze "C:\Users\korea\Kapi's Interpreter\examples\analyze-safe.js"
```

The analyzer is heuristic, not a proof of safety; it can miss threats or flag harmless text. A file with any listed indicator is refused by the file runner before execution. `examples\analyze-safe.js` and `examples\analyze-suspicious.js` are harmless fixtures for trying both outcomes; the suspicious fixture keeps all indicators inside a string.

## Security boundary

The JS engine is created without CLR type exposure and without registering filesystem, process, registry, or network APIs. Its only host callbacks implement colored console output and a bounded in-memory VFS. Each engine has a one-second execution timeout, statement and recursion limits, and a memory limit. `examples/blocked-host.js` demonstrates that Node-style host globals are absent.

This is an **in-process language sandbox**, not an OS security boundary. Jint executes inside the same Windows process as the runner, and resource limits, static scanning, or an interpreter bug cannot provide the guarantees of a separate restricted process or VM. Do not run hostile multi-tenant code alongside sensitive host data; use OS-level isolation as an additional boundary when that threat model applies. A file passed on the command line is read and statically scanned by the runner before its contents enter the JS sandbox.

ANSI colors are disabled when output is redirected. `clear` is a no-op in redirected output. Console output is explicitly UTF-8 for Korean text.

## Repository and license

The root `.gitignore` excludes .NET build/publish output, IDE user files, Windows-generated files, logs, and local scratch files. This project is provided under the MIT License; see [LICENSE](./LICENSE).
