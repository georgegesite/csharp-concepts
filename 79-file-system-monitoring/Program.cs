// Create a folder to monitor
Directory.CreateDirectory("watchfolder");

// FileSystemWatcher reports changes in the specified folder. Register a handler with +=, then
// turn on event delivery. The event argument e describes the change, including the file name.
using var watcher = new FileSystemWatcher("watchfolder");
watcher.Created += (s, e) => Console.WriteLine($"File created: {e.Name}");
watcher.EnableRaisingEvents = true;
// This message only prints text. The sample immediately attempts cleanup, so a long-running demo
// would need to wait here before deleting the folder.
Console.WriteLine("Monitoring started (press any key to exit)");

// Clean up
Directory.Delete("watchfolder");
