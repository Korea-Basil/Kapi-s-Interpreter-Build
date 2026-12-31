console.log("Hello from Kapi's sandbox!");

state.visits = (state.visits || 0) + 1;
vfs.write("notes/welcome.txt", `Visited ${state.visits} time(s).`);
console.log(vfs.read("notes/welcome.txt"));
