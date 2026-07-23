namespace CSharpIntermediate
{
    public class Program
    {
        static void Main(string[] args)
        {
            var customer = new Customer(2, "Solomon");

            Calculator.Add(new int[]{1,2,4,5});
            Calculator.Add(1,2,5,6);

            var person = new Person(new DateTime(1992, 1, 29));
            System.Console.WriteLine(person.Age);

            var httpCookie = new HttpCookie();
            httpCookie["name"] = "John";
            System.Console.WriteLine(httpCookie["name"]);
            
        }

        static void UsePoints()
        {
            try
            {
                var point = new Point(10, 2);
            point.Move(null);
            point.Move(55, 60);

            System.Console.WriteLine($"Point is at ({point.x}) ({point.y})");
            }
            catch (Exception)
            {
                
                System.Console.WriteLine("There was an error");
            }
            
        }
    }
}
