namespace ObservableDesignPattern;
internal class Channel : IChannel
{
    private readonly List<ISubscriber> _subscribers = new List<ISubscriber>();
    private readonly string _name;
    private  string _latestvideo = string.Empty;

    public Channel(string name)
    {
      _name = name;
    }

    public void NotifySubscribers()
    {
        foreach(ISubscriber sub in _subscribers)
        {
            sub.Upgrade();
        }
    }

    public void Subscribe(ISubscriber subscriber)
    {
        _subscribers.Add(subscriber);
    }

    public void Unsubscribe(ISubscriber subscriber)
    {
        _subscribers.Remove(subscriber);
    }

    //upload a bew video and notify all subscribers
    public void UploadVideo(string title)
    {
        _latestvideo = title;
        Console.WriteLine($"{_name} uploaded {title}");
        NotifySubscribers();

    }

    //read video data
    public string GetVideoData()
    {
        return $"Checkout our new video {_latestvideo}";
    }
}
