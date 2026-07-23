namespace Constructors
{
    public class Car : Vehicle
    {
        public string Model { get; set; }
        public Car(string registrationNumber, string model)
        :base(registrationNumber)
        {
            this.Model = model;
            System.Console.WriteLine($"The {model} with {registrationNumber} was provided");
        }
    }
}