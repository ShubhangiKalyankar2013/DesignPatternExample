namespace SingletonPattern;
public sealed class ConfigurationManager
{
    private static readonly Lazy<ConfigurationManager> _instance = new Lazy<ConfigurationManager>(() => new ConfigurationManager());

    //step 2 : define private constructor
    private ConfigurationManager()
    {
        //Intialise configuration settings
    }

    //Step 3 : Provide a public static method to get the instance
    public static ConfigurationManager GetInstance()
    {
        return _instance.Value;
    }

    public string GetConfiguration(string key)
    {
        //return configuration value based on key
        return "SomeValue";
    }


}