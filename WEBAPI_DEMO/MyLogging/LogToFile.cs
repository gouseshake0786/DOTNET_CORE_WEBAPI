namespace WEBAPI_DEMO.MyLogging
{
    public class LogToFile : IMyLogger
    {
        public void Log(string message) 
        {
            Console.WriteLine(message);
            Console.WriteLine("Logtofile.");
        }
    }
}
