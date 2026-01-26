var publisher = new Publisher();
publisher.MessageReceived += msg => Console.WriteLine(msg);
publisher.SendMessage("Hello!");

class Publisher
{
    public event Action<string>? MessageReceived;
    public void SendMessage(string msg) => MessageReceived?.Invoke(msg);
}
