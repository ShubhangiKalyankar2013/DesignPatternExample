namespace ObservableDesignPattern;

internal class Program
{
    static void Main(string[] args)
    {
        Channel channel = new Channel("DigitalSaathi");

        Subscriber subscriber = new Subscriber("Varun", channel);
        Subscriber subscriber1 = new Subscriber("Tarun", channel);

        //subscribe channel
        channel.Subscribe(subscriber);
        channel.Subscribe(subscriber1);

        //upload a vedeo: both Varun and Tarun are notified
        channel.UploadVideo("Observer pattern video");

        //one subscriber unsubscriber
        channel.Unsubscribe(subscriber1);

        //updaload onther video
        channel.UploadVideo("test video");
    }
}
