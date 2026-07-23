namespace MethodOverriding
{
    //POLYMORPHISM
    public class Circle : Shape
    {
        public override void Draw()
        {
            Console.WriteLine($"Drawing A circle with Width: {Width} and height: {Height}");
        }
    }

    public class Triangle : Shape
    {
        public override void Draw()
        {
            Console.WriteLine("Drawing A Triangle");
        }
    }
    public class Shape
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public Position Position { get; set; }

        public virtual void Draw()
        {
            
        }
    }
}