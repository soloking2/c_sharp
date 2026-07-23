namespace Inheritance
{
    class Program
    {
        static void Main(string[] args)
        {
            var text = new Text
            {
                Width = 100
            };
            text.Copy();

            var logger = new Logger();

            var migrator = new DbMigrator(logger);
            var installer = new Installer(logger);

            migrator.Migrate();
            installer.Install();


        }
    }
}