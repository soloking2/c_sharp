namespace AdvancedCSharp
{
    public static class Linq
    {
       public static void LinqQuery()
        {
             var books = new List<Book>()
        {
            new Book() {Id = 1, Title = "Practical 1", Price = 10},
            new Book() {Id = 2, Title = "Change logs book", Price = 7},
            new Book() {Id = 3, Title = "Data science book", Price = 14}
        };
        var pagedBooks = books.Skip(1).Take(2);
        foreach(var b in pagedBooks)
            {
                Console.WriteLine(b.Title);
            }
            var book = books.Last();
            Console.WriteLine(book.Title);
        }
    
    }
}