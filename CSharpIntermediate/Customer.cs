namespace CSharpIntermediate
{
    public class Calculator
    {
        public static int Add(params int[] numbers)
        {
            var sum = 0;
            foreach(var num in numbers)
            {
                sum += num;
            }
            return sum;
        }
    }
    public class Point
    {
        public int x;
        public int y;

        public Point(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public void Move(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public void Move(Point newLocation)
        {
            if(newLocation == null) 
                throw new ArgumentNullException("newLocation");
            Move(newLocation.x, newLocation.y);
        }
    }

    public class Order
    {
        
    }
    public class Customer
    {
        public int Id;
        public string Name;
        public List<Order> Orders = new List<Order>();


        public Customer()
        {
            
        }
        public Customer(int id)
        {
            this.Id = id;
        }
        public Customer(int id, string name)
        : this(id)
        {
            this.Name = name;
        }
    }
}