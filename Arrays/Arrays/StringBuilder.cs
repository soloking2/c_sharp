using System.Text;

namespace Arrays
{
    public class Stringbuilder
    {
        public static void LearnStringBuilder()
        {
            var builder = new StringBuilder();
            builder
            .Append('-', 10)
            .AppendLine()
            .Append("Header")
            .AppendLine()
            .Insert(17, new string("-"), 10);

            var name = " ";
            var result = String.IsNullOrEmpty(name);

            Console.WriteLine(builder);
            Console.WriteLine(result);

        }
    }
}