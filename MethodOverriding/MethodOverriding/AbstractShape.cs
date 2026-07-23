namespace MethodOverriding
{
    //POLYMORPHISM
    public class AbstractCircle : AbstractShape
    {
        public override void Draw()
        {
            Console.WriteLine($"Drawing A circle with Width: {Width} and height: {Height}");
        }
    }

    public class AbstractTriange : AbstractShape
    {
        public override void Draw()
        {
            Console.WriteLine("Drawing A Triangle");
        }
    }
    public abstract class AbstractShape
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public Position Position { get; set; }

        public abstract void Draw();

        public void Copy() {}
    }
}