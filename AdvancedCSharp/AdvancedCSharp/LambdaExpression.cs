namespace AdvancedCSharp
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public  int Price { get; set; }
    }
    public class LambdaExpressions
    {
        public static void Lambdas()
        {
            //first int -> data type, second int -> return type
            //using a Delegate
        Func<int, int> square = num => num * num;

        Console.WriteLine(square(5));

        var books = new List<Book>()
        {
            new Book() {Id = 1, Title = "Practical 1", Price = 10},
            new Book() {Id = 2, Title = "Change logs book", Price = 7},
            new Book() {Id = 3, Title = "Data science book", Price = 14}
        };

        //Use a lambda as the predicate
        var cheaperBooks =  books.FindAll(book => book.Price < 11);

        foreach(var book in cheaperBooks)
        {
            Console.WriteLine(book.Title);
        }

        

        }

    }
}