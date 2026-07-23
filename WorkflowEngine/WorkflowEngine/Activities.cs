namespace WorkflowEngine
{
    public class UploadVideoToCloud : IActivity
    {
        public void Execute()
        {
            Console.WriteLine("Uploading to a cloud storage");
        }
    }
    public class WebserviceForEncoding : IActivity
    {
        public void Execute()
        {
            Console.WriteLine("The video is ready for encoding");
        }
    }
    public class SendAnEmail : IActivity
    {
        public void Execute()
        {
            Console.WriteLine("Notifying the owner that the video has started processing");
        }
    }
    public class StatusChangeActivity : IActivity
    {
        public void Execute()
        {
            Console.WriteLine("The video's status has changed to Processing");
        }
    }
}