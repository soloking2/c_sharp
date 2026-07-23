using Csharpfundamentals.Math;

namespace Csharpfundamentals
{

    class Program
    {
        public enum ShippingMethod
        {
            RegularAirMail,
            RegisteredAirMail,
            Express

        }
        static void Main(string[] args)
        {
            var person = new Person();
            person.FirstName = "Solomon";
            person.LastName = "Umeh";
            person.Introduce();

            Calculator add = new Calculator();

            var numbers = new int[4] {1,2,3,4};

            var text = @"Hi JohnLook into the following path
            c:\folder\folder2";

            var method = ShippingMethod.Express;

            System.Console.WriteLine(add.Add(10, 3));
            Console.WriteLine(string.Join(", ", numbers));
            Console.WriteLine(text);
            Console.WriteLine((int) method);
            Console.WriteLine(method.ToString());


            //Convert strings to Enum using Enum.Parse
            var convertStringToEnum = (ShippingMethod) Enum.Parse(typeof(ShippingMethod), "RegisteredAirMail");
            Console.WriteLine(convertStringToEnum);

            var season = Season.Autumn;

            switch (season)
            {
                case Season.Autumn:
                case Season.Summer:
                Console.WriteLine("We've got promotion");
                break;
                default:
                Console.WriteLine("I don't understand the season");
                break;
            }
        }
    }
}


