namespace InterfacesAndPolymorphism
{
    public class MailNotification : INotificationChannel
    {
        public void Send(Message message)
        {
            Console.WriteLine("Sending to Mail...");
        }
    }
}