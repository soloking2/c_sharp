namespace Arrays
{
    public class Exercises
    {
        public static string Consecutive()
        {
            //Write a program that you check for consecutive numbers
            Console.WriteLine("Write your numbers separated by hyphen (-)");
            var words = Console.ReadLine();
            if (string.IsNullOrEmpty(words))
            {
                
                return "Not Consecutive";
            }


            var splittedWords = words.Split("-");
            var next = Convert.ToInt32(splittedWords[1]);
            var prev = Convert.ToInt32(splittedWords[0]);
            var difference = Math.Abs(next - prev);
            
            for(var i = 1; i < splittedWords.Length; i++)
            {
                var curInt = Convert.ToInt32(splittedWords[i]);
                var prevInt = Convert.ToInt32(splittedWords[i - 1]);
                if(curInt - prevInt != difference)
                {
                    return "Not Consecutive";
                }
            }

            return "Consecutive";
             

        }
        
        public static string ReversedName(string name)
        {
            var array = new char[name.Length];
            for(var i =name.Length; i > 0; i--)
            {
                array[name.Length - 1] = name[i - 1];
            }
            return new string(array);
        }

        public static List<int> GetUniqueNumbers(List<int> numbers)
        {
            var uniques = new List<int>();

            foreach (var num in numbers)
            {
                if(!uniques.Contains(num))
                {
                    uniques.Add(num);
                }
            }
            return uniques;
        }
    }
}