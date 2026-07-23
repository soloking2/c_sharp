namespace WorkflowEngine
{
    public class WorkFlowEngine
    {
        
        public void Run(IEnumerable<IActivity> activities)
        {
            foreach(var activity in activities)
            {
                activity.Execute();
            }
        }
    }
}