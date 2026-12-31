console.log("process:", typeof process);
console.log("require:", typeof require);
console.log("fetch:", typeof fetch);

try {
  // No host process, filesystem, or network APIs are registered in the JS engine.
  process.exit(1);
} catch (error) {
  console.warn("Blocked host action:", error.name);
}
