try
{
    File.ReadAllText("nonexistent.txt");
}
catch (FileNotFoundException)
{
    Console.WriteLine("File not found!");
}
