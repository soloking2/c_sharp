namespace AdvancedCSharp
{
   
        public class MailService
        {
            public void OnVideoEncoded(object source, VideoEventArgs args)
            {
                Console.WriteLine("Mailservice: Sending an email " + args.Video.Title);
            }
        }
    
}
