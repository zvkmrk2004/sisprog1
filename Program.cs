namespace Projekat
{
    public class Program
    {
        internal static Cache cache = new Cache();
        public static void Main(string[] args)
        {
            Server.StartServ();
        }
    }
}