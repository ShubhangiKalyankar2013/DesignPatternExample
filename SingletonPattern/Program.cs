namespace SingletonPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ConfigurationManager configurationManager = ConfigurationManager.GetInstance();
            ConfigurationManager configurationManager1 = ConfigurationManager.GetInstance();

            if(configurationManager == configurationManager1)
            {
                Console.WriteLine("Both instances are the same");
            }

            string configValue = configurationManager.GetConfiguration("soneKey");
            Console.WriteLine("Configuration Value: " + configValue);
        }
    }
}
