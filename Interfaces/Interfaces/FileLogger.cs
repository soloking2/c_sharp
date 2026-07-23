namespace Interfaces
{
    public class FileLogger : ILogger
    {
        private readonly string _path;
        public FileLogger(string path)
        {
            _path = path;
        }
        public void LogError(string message)
        {
            ReadStream(message, "ERROR");
        }

        public void LogInfo(string message)
        {
            ReadStream(message, "INFO");
        }

        private void ReadStream(string message, string messageType)
        {
            using(var streamWriter = new StreamWriter(_path, true))
            {
                streamWriter.WriteLine($"{messageType}: {message}");
            }
        }
    }
}