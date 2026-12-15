namespace ObservableDesignPattern;
internal class Subscriber : ISubscriber
{
    private string _name;
    private readonly Channel _channel;

    public Subscriber(string name, Channel channel)
    {
        _name = name;
        _channel = channel;
    }

    public void Upgrade()
    {
        Console.WriteLine($"Hey {_name}  {_channel.GetVideoData()}");
    }
}
