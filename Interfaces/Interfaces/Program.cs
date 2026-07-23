namespace Interfaces
{
    //Liv-Skov substitution principle using interfaces
    // Not modify the base code but rather extend the function of the code
    public class Program
    {
        static void Main(string[] args)
        {
            var message = new DbMigrator(new FileLogger(@"/Users/vendease/Documents/Projects/c_sharp/Interfaces/Interfaces/log.txt"));
            message.Migrate();
        }
    }
}
