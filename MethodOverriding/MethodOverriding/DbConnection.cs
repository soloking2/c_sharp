namespace MethodOverriding
{
    public abstract class DbConnection
    {
        public string ConnectionString { get; set; }
        public TimeSpan Timeout { get; set; }

        public DbConnection(string connectionString)
        {
            if(string.IsNullOrEmpty(connectionString)) throw new InvalidOperationException("Please provide a connection string");
            
            ConnectionString = connectionString;
        }

        public abstract void Opening();
        public abstract void Closing();
    }
}