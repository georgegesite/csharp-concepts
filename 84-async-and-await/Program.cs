// A Task represents an operation that can finish later. await suspends this method while an
// unfinished task is pending, freeing the current thread. The caller also awaits DelayedOutput so
// the program waits for the message before exiting.

await DelayedOutput();

async Task DelayedOutput()
{
    // Task.Delay completes after a timer. The next line runs when the awaited task completes,
    // without blocking a thread for the delay.
    await Task.Delay(100);
    Console.WriteLine("Delayed output");
}
