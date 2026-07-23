namespace InterfacesAndPolymorphism
{
    public class VideoEncoder
    {
        private readonly List<INotificationChannel> _notificationChannel;
        public VideoEncoder()
        {
            _notificationChannel = new List<INotificationChannel>();
        }
        public void Encode(Video video)
        {
            foreach(var channel in _notificationChannel)
            {
                channel.Send(new Message());
            }
        }

        public void AddChannel(INotificationChannel channel)
        {
            _notificationChannel.Add(channel);
        }
    }
}