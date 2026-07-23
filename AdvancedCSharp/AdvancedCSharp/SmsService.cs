namespace AdvancedCSharp
{

    
        public class SmsService
        {
            public void OnVideoEncoded(object source, VideoEventArgs args)
            {
                Console.WriteLine("SmsService: Sending an SMS " + args.Video.Title);
            }
        }
    
}
