await DelayedOutput();

async Task DelayedOutput()
{
    await Task.Delay(100);
    Console.WriteLine("Delayed output");
}
