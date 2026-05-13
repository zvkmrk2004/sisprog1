namespace Projekat
{
    internal class Logger
    {
        private static object lockObj = new();
        
        public static void Log(string msg)
        {
            if(lockObj == null)
            {
                lockObj = new object();
            }
            lock (lockObj)
            {
                Console.WriteLine($"[{DateTime.Now}] {msg}");
            }
        }
    }
}