namespace Components.Shared.Exceptions;

public class ConfigurationException : Exception
{
    public ConfigurationException(string configurationName) : base(configurationName)
    {

    }
}