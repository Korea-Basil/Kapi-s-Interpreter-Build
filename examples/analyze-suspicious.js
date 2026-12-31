// Static-analysis fixture only: these indicators are inert text, never host actions.
const suspiciousLookingText =
  "eval( Function( require( process child_process fetch XMLHttpRequest WebSocket \"fs\" powershell cmd /c";
const obfuscationLookingText =
  "0xaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA String.fromCharCode(65, 66, 67, 68, 69, 70, 71, 72)";

console.log("This harmless fixture only stores suspicious-looking words as a string.");
