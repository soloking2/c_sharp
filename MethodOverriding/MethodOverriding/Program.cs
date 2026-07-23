namespace MethodOverriding
{
    public class Program
    {
        static void Main(string[] args)
        {
            var circle = new Circle(){Width = 100, Height = 40};
            var triangle = new Triangle();

            var shapes = new List<Shape>() {circle, triangle};

            var canvas = new Canvas();
            canvas.DrawShapes(shapes);

            var command = new DbCommand(new OracleConnection("this_is_an_oracle_string"), "SELECT * FROM table DEALS");
            command.Execute();
        }
    }
}