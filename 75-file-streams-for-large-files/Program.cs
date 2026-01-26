using var stream = new FileStream("data.txt", FileMode.OpenOrCreate);
stream.WriteByte(65); // Write 'A'
Console.WriteLine("Byte written");

stream.Close();
File.Delete("data.txt");
