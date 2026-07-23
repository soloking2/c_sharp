namespace InterfacesAndPolymorphism
{
    public class SmsNotification : INotificationChannel
    {
        public void Send(Message message)
        {
            Console.WriteLine("Sending SMS...");
        }
    }
}