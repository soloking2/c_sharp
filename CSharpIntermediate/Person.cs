namespace CSharpIntermediate
{
    public class Person
    {
        public string FirstName { get; set; } = "";
        public string Username { get; set; } = "";
        public DateTime Birthdate {get; private set;}

        public Person(DateTime birthdate)
        {
            Birthdate = birthdate;
        }

        public int Age
        {
            get
            {
                var timeSpan = DateTime.Now - Birthdate;
                var years = timeSpan.Days / 365;
                return years;
            }
        }
    }
}