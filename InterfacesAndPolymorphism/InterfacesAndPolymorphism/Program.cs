

namespace InterfacesAndPolymorphism
{
    public class Program
    {
        static void Main(string[] args)
        {
            var encoder = new VideoEncoder();
            encoder.AddChannel(new MailNotification());
            encoder.AddChannel(new SmsNotification());

            encoder.Encode(new Video());
        }
    }
}
