namespace MethodOverriding
{
    public class DbCommand
    {
        //Using composition
        private readonly DbConnection _dbConnection;
        public string Instruction { get; set; }

        public DbCommand(DbConnection dbConnection, string instruction)
        {
            _dbConnection = dbConnection ?? throw new ArgumentNullException(nameof(dbConnection));
            Instruction = instruction ?? throw new ArgumentNullException(nameof(instruction));
        }

        public void Execute()
        {
            _dbConnection.Opening();
            Console.WriteLine($"Running the instruction {Instruction}");
            _dbConnection.Closing();
        }
    }
}