// Create a folder to monitor
Directory.CreateDirectory("watchfolder");

using var watcher = new FileSystemWatcher("watchfolder");
watcher.Created += (s, e) => Console.WriteLine($"File created: {e.Name}");
watcher.EnableRaisingEvents = true;
Console.WriteLine("Monitoring started (press any key to exit)");

// Clean up
Directory.Delete("watchfolder");
