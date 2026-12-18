// An event lets subscribers register callbacks. The lambda subscribes with +=. Action<string> is
// the delegate type, so each callback takes a string and returns void.

var publisher = new Publisher();
publisher.MessageReceived += msg => Console.WriteLine(msg);
publisher.SendMessage("Hello!");

class Publisher
{
    public event Action<string>? MessageReceived;
    // The publisher raises the event by invoking the delegate. ?. skips invocation when there are
    // no subscribers.
    public void SendMessage(string msg) => MessageReceived?.Invoke(msg);
}
