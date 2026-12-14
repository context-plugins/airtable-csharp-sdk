namespace Airtable.Servers;

public enum ServerEnvironment
{
    /// <summary>
    /// Airtable API v0 production server
    /// </summary>
    Production,
}

public static class ServerEnvironmentExtensions
{
    extension(ServerEnvironment)
    {
        public static ServerEnvironment Default() => ServerEnvironment.Production;
    }
}
