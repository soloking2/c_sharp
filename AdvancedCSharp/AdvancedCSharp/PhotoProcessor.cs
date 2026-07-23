namespace AdvancedCSharp
{
    public class PhotoProcessor
    {
    //Using a custom Delegates and add it as a param to the method that is to use it
    // public delegate void PhotoFilterHandler(Photo photo);

    /*
    * Change to use the built in Delete Action because the Delegate returns void
    */
        public void Process(string path, Action<Photo> filterHandler)
        {
            var photo = Photo.Load(path);

            filterHandler(photo);

            photo.Save();
        }
    }
}