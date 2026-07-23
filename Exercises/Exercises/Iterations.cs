namespace Exercises
{
    public class Iterations
    {
        public static void Echo()
        {
            while(true)
            {
                Console.Write("Type your name: ");
                var input = Console.ReadLine();

                if(String.IsNullOrWhiteSpace(input))
                {
                    break;
                }
                Console.WriteLine("@Echo: " + input);
            }
        }
    }
}