namespace Exercises
{
    public class ImageScape
    {
        public static void GetScape()
        {
            Console.WriteLine("Input the width of the image");
            var width = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Input the height of the image");
            var height = Convert.ToInt32(Console.ReadLine());

            if(height > width)
            {
                Console.WriteLine(" It is a portrait image");
            } else
            {
                Console.WriteLine("It is a landscape image");
            }
        }
    }
}