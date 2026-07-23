namespace AdvancedCSharp
{
    public class Program
    {
        static void Main(string[] args)
        {
            var photoProcessor = new PhotoProcessor();
            var filters = new PhotoFilters();
            Action<Photo> filterHandler = filters.ApplyBrightness;
            filterHandler += filters.ApplyContrast;
            filterHandler += filters.ApplyResize;

            photoProcessor.Process("photo.jpg", filterHandler);

            //Publisher and subscriber pattern

            var video = new Video() {Title = "Video 1"};
            var videoEncoder = new VideoEncoder(); //Publisher

            var mailService = new MailService(); //Subscriber
            var smsService = new SmsService(); //Subscriber;
            videoEncoder.VideoEncoded += mailService.OnVideoEncoded;

            videoEncoder.VideoEncoded += smsService.OnVideoEncoded;

            videoEncoder.Encode(video);


            //Lambda Expressions
            LambdaExpressions.Lambdas();

            //Linq expressions
            Linq.LinqQuery();

            int? number = null;
            System.Console.WriteLine(number.GetValueOrDefault());
        }
    }
}
