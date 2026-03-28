using System;
namespace z2
{
    public interface ILogger
    {
        string Log(string message);
    }
    public class BasicLogger : ILogger
    {
        public string Log(string message)
        {
            return $"log: {message}";
        }
    }
    public abstract class LoggerDecorator : ILogger
    {
        protected ILogger logger;
        protected LoggerDecorator(ILogger logger)
        {
            this.logger = logger;
        }
        public virtual string Log(string message)
        {
            return logger.Log(message);
        }
    }
    public class TimestampDecorator : LoggerDecorator
    {
        public TimestampDecorator(ILogger logger) : base(logger) { }
        public override string Log(string message)
        {
            string baseMsg = base.Log(message);
            return $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {baseMsg}";
        }
    }
    public class SeverityDecorator : LoggerDecorator
    {
        private string severity;
        public SeverityDecorator(ILogger logger, string severity) : base(logger)
        {
            this.severity = severity;
        }
        public override string Log(string message)
        {
            string baseMsg = base.Log(message);
            return $"[{severity}] | {baseMsg}";
        }
    }
    public class UserDecorator : LoggerDecorator
    {
        private string user;
        public UserDecorator(ILogger logger, string user) : base(logger)
        {
            this.user = user;
        }
        public override string Log(string message)
        {
            string baseMsg = base.Log(message);
            return $"{user} | {baseMsg}";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            ILogger logger = new BasicLogger();
            logger = new TimestampDecorator(logger);
            logger = new SeverityDecorator(logger, "INFO");
            logger = new UserDecorator(logger, "victoria");
            string result = logger.Log("система запущена");
            Console.WriteLine(result);
        }
    }
}
