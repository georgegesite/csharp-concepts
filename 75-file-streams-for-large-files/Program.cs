// A FileStream reads or writes bytes incrementally, so you can process large files without
// loading everything at once. OpenOrCreate starts at the beginning and keeps any existing bytes
// beyond the ones written.

using var stream = new FileStream("data.txt", FileMode.OpenOrCreate);
stream.WriteByte(65); // Write 'A'
Console.WriteLine("Byte written");

// Close releases the file handle before Delete removes the file. using var also disposes the
// stream at scope exit if a write or later operation throws.
stream.Close();
File.Delete("data.txt");
