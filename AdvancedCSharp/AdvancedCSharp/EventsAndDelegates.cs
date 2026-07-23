namespace AdvancedCSharp
{
    public class VideoEventArgs : EventArgs
    {
        public required Video Video { get; set; }
    } 
    public class VideoEncoder
    {
        //1. Define a delegate
        //2. Define an event based on that delegate
        //3. Raise the event

        //This method is the same with the delegate that is commented out
        public event EventHandler<VideoEventArgs> VideoEncoded;
        // public delegate void VideoEncodedEventHandler(object source, VideoEventArgs args);

        //Define the event using a verb in the past
        public event EventHandler? VideoEncoding;
        public void Encode(Video video)
        {
            Console.WriteLine("Encoding Video ...");
            Thread.Sleep(3000);
            OnVideoEncoded(video);
        }

        //Raise the event - convention is to use a protected modifier
        protected virtual void OnVideoEncoded(Video video)
        {
            if (VideoEncoded != null) 
                VideoEncoded(this, new VideoEventArgs(){Video = video});
        }
        
    }

    public class Video
    {
        public string Title { get; set; } = "";
    }
}