namespace WorkflowEngine
{
    public class Program
    {
        static void Main(string[] args)
        {
            var workflow = new WorkFlowEngine();
            var activites = new Workflow();
            
                activites.AddActivity(new UploadVideoToCloud());
                activites.AddActivity(new WebserviceForEncoding());
                activites.AddActivity(new SendAnEmail());
                activites.AddActivity(new StatusChangeActivity());
                activites.RemoveActivity(new UploadVideoToCloud());
            
            workflow.Run(activites.GetActivities());
        }
    }
}
