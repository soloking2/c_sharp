namespace Exercises
{
    
    public class Program
    {
        public static void Main(string[] args)
        {
            // Console.WriteLine("Please enter a number");

            // var num = Convert.ToInt32(Console.ReadLine());

            // if(num >= 1 && num <= 10)
            // {
            //     Console.WriteLine("Valid");
            // } else
            // {
            //     Console.WriteLine("Invalid");
            // }

            // Console.WriteLine("Find the maximum of these numbers");
            // Console.WriteLine("Input the first number");

            // var first = Convert.ToInt32(Console.ReadLine());

            // Console.WriteLine("Input the second number");
            // var second = Convert.ToInt32(Console.ReadLine());
            // var result = first > second ? first : second;
            // Console.WriteLine(result);

            // ImageScape.GetScape();
            // var maxCount = 0;
            // for(var i = 1; i <= 100; i++)
            // {
            //     if(i % 3 == 0)
            //     {
            //         maxCount += 1;
            //     }
            // }
            // Console.WriteLine(maxCount);

            // Iterations.Echo();
            
            /*
            *Factorial
            */

            Console.WriteLine("Input a number to calculate the factorial");
            var num = Convert.ToInt32(Console.ReadLine());
            var factorial = 1;
            
            while (num > 1)
            {
                if(num == 1)
                {
                    break;
                }
                factorial *= num;
                num -= 1;
            }
            Console.WriteLine(factorial);
        }
    }
}
