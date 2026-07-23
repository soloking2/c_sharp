namespace Arrays
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var numbers = new List<int>(){1,23,4};
            numbers.Add(8);
            numbers.AddRange(new int[] {7,5});

            
            Console.WriteLine("The index of 1 is: " + numbers.IndexOf(1));

            var dateTime = new DateTime(2026, 1, 1);
            var now = DateTime.Now;

            dateTime.AddYears(2);
            Console.WriteLine("Hour " + now.Hour);
            Console.WriteLine(now.ToString("yyyy-MM-dd HH:mm"));
            Console.WriteLine(now.Year);

            var sentence = "this is going to be a really really really really long text";
            Console.WriteLine(SummarizeText(sentence));

            Stringbuilder.LearnStringBuilder();
            Console.WriteLine(Exercises.Consecutive());

            var numbersFromInput = new List<int>();

            while(true)
            {
                Console.WriteLine("Enter a number (or 'Quit' to exit): ");
                var input = Console.ReadLine();

                if(input?.ToLower() == "quit")
                {
                    break;
                }
                numbersFromInput.Add(Convert.ToInt32(input));
                Console.WriteLine("Uniques numbers");

                foreach(var u in Exercises.GetUniqueNumbers(numbersFromInput))
                {
                    Console.WriteLine(u);
                }
                

            }

        }

        static string SummarizeText(string text, int delimeter = 20)
        {
            

            if(text.Length < delimeter)
            {
                return text;
            } 

                var splittedWords = text.Split(" ");
                var summarizedWords = new List<string>();
                var totalWords = 0;

                foreach (var word in splittedWords)
                {
                    summarizedWords.Add(word);
                    totalWords += word.Length + 1;
                    if(totalWords > delimeter)
                    {
                        break;
                    }
                }
                return string.Join(" ", summarizedWords) + "...";

            

        }
    }
}
