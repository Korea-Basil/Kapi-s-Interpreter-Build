namespace KapisInterpreter.Localization;

internal static class Localizer
{
    private static readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> Messages =
        new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal)
        {
            ["en"] = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["welcome"] = "Kapi's Interpreter — JavaScript sandbox",
                ["startupHint"] = "Type JavaScript, or enter help to see commands.",
                ["startupExit"] = "Use exit to close the interpreter.",
                ["help"] = """
                    KAPI'S INTERPRETER — COMMAND HELP
                    Commands are recognized at the start of a line; other input is JavaScript.
                    Use js <code> when JavaScript begins with a command name (example: js help + 1).

                    BASICS
                    help                 Show this guide. Example: help
                    lang en|ko           Change UI language. Example: lang ko
                    clear                Clear an interactive console. Example: clear
                    reset                Reset JS state, VFS, and snapshots. Example: reset
                    exit | quit          Leave the REPL. Example: exit
                    js <code>            Force JavaScript evaluation. Example: js state.count + 1

                    JAVASCRIPT OUTPUT
                    print(...values)     Print expressions/multiple values safely. Example: print(6 * 7, 10 / 3, 2 ** 8)
                    print(text, color)   Color text with #RGB/#RRGGBB or rgb(R, G, B). Example: print("hi", "#FF66CC")
                    print({text,color,bold})  Use an optional style object. Example: print({ text: "hi", color: "#f6c", bold: true })

                    SANDBOX & VFS
                    vfs                  List in-memory files. Example: vfs
                    snapshot [name]      Save state (default name: default). Example: snapshot before-edit
                    restore [name]       Restore a saved state. Example: restore before-edit
                    snapshots            List saved state snapshots. Example: snapshots

                    ANALYSIS & TOOLS
                    analyze <path>       Inspect a .js file without running it. Quote paths with spaces.
                                         Example: analyze "C:\Scripts\hello world.js"
                    ast <code>           Preview JavaScript tokens (not a parsed AST). Example: ast const n = 2;
                    tokens <code>        Alias for ast. Example: tokens vfs.list()
                    bench                Run a small JavaScript loop benchmark. Example: bench
                    banner               Show the Kapi ASCII banner. Example: banner
                    """,
                ["usage"] = "Usage: dotnet run -- [--lang en|ko] [script.js]",
                ["prompt"] = "js> ",
                ["bye"] = "Goodbye!",
                ["languageChanged"] = "Language set to English.",
                ["languageInvalid"] = "Choose a language: en or ko.",
                ["reset"] = "Sandbox state reset.",
                ["vfsEmpty"] = "The virtual file system is empty.",
                ["vfsHeader"] = "Virtual files:",
                ["benchmark"] = "Benchmark: {0:N0} iterations in {1:N2} ms (result: {2}).",
                ["tokensEmpty"] = "Usage: ast <JavaScript code> (example: ast const n = 2;).",
                ["snapshotSaved"] = "Snapshot '{0}' saved.",
                ["snapshotRestored"] = "Snapshot '{0}' restored.",
                ["snapshotMissing"] = "Snapshot '{0}' was not found.",
                ["snapshotsEmpty"] = "No snapshots saved.",
                ["snapshotsHeader"] = "Saved snapshots:",
                ["banner"] = "  _  __               _\n | |/ /__ _ _ __  (_)___\n | ' // _` | '_ \\ | / __|\n | . \\ (_| | |_) || \\__ \\\n |_|\\_\\__,_| .__// |___/\n           |_|  |__/",
                ["fileNotFound"] = "File not found: {0}",
                ["fileReadError"] = "Could not read file: {0}",
                ["executionTime"] = "Completed in {0:N2} ms.",
                ["executionError"] = "JavaScript error: {0}",
                ["invalidRgb"] = "Invalid RGB color: each channel must be an integer from 0 to 255.",
                ["invalidColor"] = "Invalid color. Use #RGB, #RRGGBB, or rgb(R, G, B).",
                ["commandTakesNoArgs"] = "The '{0}' command does not take arguments.",
                ["collisionHint"] = "For JavaScript starting with a command name, use: js <expression> (example: js vfs + 1).",
                ["jsUsage"] = "Usage: js <JavaScript code>.",
                ["analyzeUsage"] = "Usage: analyze <path to .js file> (quote paths containing spaces).",
                ["analysisError"] = "Could not analyze this path or file type.",
                ["analysisTitle"] = "STATIC JAVASCRIPT ANALYSIS — NOT EXECUTED",
                ["analysisFile"] = "File: {0}",
                ["analysisPath"] = "Full path: {0}",
                ["analysisSize"] = "Size: {0} bytes ({1} KB)",
                ["analysisLines"] = "Lines: {0}",
                ["analysisBehavior"] = "Heuristics: {0}",
                ["analysisNoRisk"] = "No listed suspicious indicators were detected (not a safety guarantee).",
                ["analysisRiskHeader"] = "Suspicious indicators detected:",
                ["behaviorNone"] = "No common behavior patterns detected",
                ["behaviorLoops"] = "loops",
                ["behaviorFunctions"] = "functions",
                ["behaviorMath"] = "math/arithmetic",
                ["behaviorVfs"] = "virtual file system",
                ["behaviorStrings"] = "string manipulation",
                ["suspiciousWarning"] = "SUSPICIOUS FILE: execution refused. Deleting it is recommended.",
                ["riskEval"] = "dynamic eval()",
                ["riskFunction"] = "Function constructor",
                ["riskRequire"] = "require() module loading",
                ["riskProcess"] = "process access",
                ["riskChildProcess"] = "child_process reference",
                ["riskNetwork"] = "network API reference (fetch/XMLHttpRequest/WebSocket)",
                ["riskFileSystem"] = "filesystem API reference (fs)",
                ["riskShell"] = "PowerShell/cmd or shell command string",
                ["riskHexBlob"] = "large hexadecimal blob",
                ["riskBase64Blob"] = "large base64-like blob",
                ["riskFromCharCode"] = "chained or bulk fromCharCode encoding"
            },
            ["ko"] = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["welcome"] = "Kapi's Interpreter — JavaScript 샌드박스",
                ["startupHint"] = "JavaScript를 입력하거나 help를 입력해 명령을 확인하세요.",
                ["startupExit"] = "exit를 입력하면 인터프리터가 종료됩니다.",
                ["help"] = """
                    KAPI'S INTERPRETER — 명령 도움말
                    줄의 처음이 내장 명령이면 명령으로 처리하고, 그 외 입력은 JavaScript로 실행합니다.
                    JavaScript가 명령 이름으로 시작하면 js <코드>를 사용하세요 (예: js help + 1).

                    기본 명령
                    help                 이 도움말을 표시합니다. 예: help
                    lang en|ko           UI 언어를 변경합니다. 예: lang ko
                    clear                대화형 콘솔을 지웁니다. 예: clear
                    reset                JS 상태, VFS, 스냅샷을 초기화합니다. 예: reset
                    exit | quit          REPL을 종료합니다. 예: exit
                    js <코드>            JavaScript로 강제 실행합니다. 예: js state.count + 1

                    JavaScript 출력
                    print(...values)     수식과 여러 값을 안전하게 출력합니다. 예: print(6 * 7, 10 / 3, 2 ** 8)
                    print(문자열, 색상)  #RGB/#RRGGBB 또는 rgb(R, G, B)로 색상을 지정합니다. 예: print("안녕", "#FF66CC")
                    print({text,color,bold})  스타일 객체를 사용할 수 있습니다. 예: print({ text: "안녕", color: "#f6c", bold: true })

                    샌드박스 및 VFS
                    vfs                  메모리 파일 목록을 표시합니다. 예: vfs
                    snapshot [이름]      상태를 저장합니다 (기본 이름: default). 예: snapshot 수정전
                    restore [이름]       저장한 상태를 복원합니다. 예: restore 수정전
                    snapshots            저장된 스냅샷을 표시합니다. 예: snapshots

                    분석 및 도구
                    analyze <경로>       .js 파일을 실행하지 않고 분석합니다. 공백이 있는 경로는 따옴표로 묶으세요.
                                         예: analyze "C:\스크립트\안녕 세계.js"
                    ast <코드>           JS 토큰을 미리 봅니다 (파싱된 AST 아님). 예: ast const n = 2;
                    tokens <코드>        ast의 별칭입니다. 예: tokens vfs.list()
                    bench                간단한 JS 반복문 벤치마크. 예: bench
                    banner               Kapi ASCII 배너를 표시합니다. 예: banner
                    """,
                ["usage"] = "사용법: dotnet run -- [--lang en|ko] [script.js]",
                ["prompt"] = "js> ",
                ["bye"] = "종료합니다!",
                ["languageChanged"] = "언어가 한국어로 설정되었습니다.",
                ["languageInvalid"] = "언어를 선택하세요: en 또는 ko.",
                ["reset"] = "샌드박스 상태를 초기화했습니다.",
                ["vfsEmpty"] = "가상 파일 시스템이 비어 있습니다.",
                ["vfsHeader"] = "가상 파일:",
                ["benchmark"] = "벤치마크: {0:N0}회 반복, {1:N2} ms (결과: {2}).",
                ["tokensEmpty"] = "사용법: ast <JavaScript 코드> (예: ast const n = 2;).",
                ["snapshotSaved"] = "스냅샷 '{0}'을(를) 저장했습니다.",
                ["snapshotRestored"] = "스냅샷 '{0}'을(를) 복원했습니다.",
                ["snapshotMissing"] = "스냅샷 '{0}'을(를) 찾을 수 없습니다.",
                ["snapshotsEmpty"] = "저장된 스냅샷이 없습니다.",
                ["snapshotsHeader"] = "저장된 스냅샷:",
                ["banner"] = "  _  __               _\n | |/ /__ _ _ __  (_)___\n | ' // _` | '_ \\ | / __|\n | . \\ (_| | |_) || \\__ \\\n |_|\\_\\__,_| .__// |___/\n           |_|  |__/",
                ["fileNotFound"] = "파일을 찾을 수 없습니다: {0}",
                ["fileReadError"] = "파일을 읽을 수 없습니다: {0}",
                ["executionTime"] = "실행 시간 {0:N2} ms.",
                ["executionError"] = "JavaScript 오류: {0}",
                ["invalidRgb"] = "잘못된 RGB 색상입니다. 각 값은 0에서 255 사이의 정수여야 합니다.",
                ["invalidColor"] = "잘못된 색상입니다. #RGB, #RRGGBB 또는 rgb(R, G, B)를 사용하세요.",
                ["commandTakesNoArgs"] = "'{0}' 명령은 인수를 받지 않습니다.",
                ["collisionHint"] = "명령 이름으로 시작하는 JavaScript는 js <표현식>으로 실행하세요 (예: js vfs + 1).",
                ["jsUsage"] = "사용법: js <JavaScript 코드>.",
                ["analyzeUsage"] = "사용법: analyze <.js 파일 경로> (공백이 있는 경로는 따옴표로 묶으세요).",
                ["analysisError"] = "경로 또는 파일 형식을 분석할 수 없습니다.",
                ["analysisTitle"] = "JavaScript 정적 분석 — 실행하지 않음",
                ["analysisFile"] = "파일: {0}",
                ["analysisPath"] = "전체 경로: {0}",
                ["analysisSize"] = "크기: {0} bytes ({1} KB)",
                ["analysisLines"] = "줄 수: {0}",
                ["analysisBehavior"] = "휴리스틱: {0}",
                ["analysisNoRisk"] = "지정된 의심 지표를 찾지 못했습니다 (안전성을 보장하지는 않습니다).",
                ["analysisRiskHeader"] = "의심 지표가 발견되었습니다:",
                ["behaviorNone"] = "일반적인 동작 패턴을 찾지 못했습니다",
                ["behaviorLoops"] = "반복문",
                ["behaviorFunctions"] = "함수",
                ["behaviorMath"] = "수학/산술 연산",
                ["behaviorVfs"] = "가상 파일 시스템",
                ["behaviorStrings"] = "문자열 조작",
                ["suspiciousWarning"] = "의심스러운 파일: 실행을 거부합니다. 파일 삭제를 권장합니다.",
                ["riskEval"] = "동적 eval()",
                ["riskFunction"] = "Function 생성자",
                ["riskRequire"] = "require() 모듈 로드",
                ["riskProcess"] = "process 참조",
                ["riskChildProcess"] = "child_process 참조",
                ["riskNetwork"] = "네트워크 API 참조 (fetch/XMLHttpRequest/WebSocket)",
                ["riskFileSystem"] = "파일 시스템 API 참조 (fs)",
                ["riskShell"] = "PowerShell/cmd 또는 셸 명령 문자열",
                ["riskHexBlob"] = "대형 16진수 데이터",
                ["riskBase64Blob"] = "대형 base64 유사 데이터",
                ["riskFromCharCode"] = "연쇄 또는 대량 fromCharCode 인코딩"
            }
        };

    public static string Get(string language, string key) => Messages[language][key];

    public static string Format(string language, string key, params object?[] values) =>
        string.Format(Get(language, key), values);
}
