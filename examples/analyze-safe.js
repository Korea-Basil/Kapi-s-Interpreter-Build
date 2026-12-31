function sumTo(limit) {
  let total = 0;
  for (let index = 1; index <= limit; index++) {
    total += index;
  }
  return total;
}

const message = `sum: ${sumTo(10)}`.toUpperCase();
vfs.write("analysis/safe-example.txt", message);
print("Safe example:", vfs.read("analysis/safe-example.txt"));
