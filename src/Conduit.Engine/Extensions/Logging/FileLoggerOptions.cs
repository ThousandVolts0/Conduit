namespace Conduit.Engine.Extensions.Logging
{
    public class FileLoggerOptions
    {
        public string Path { get; set; } = $"{AppContext.BaseDirectory}log.txt";
    }
}