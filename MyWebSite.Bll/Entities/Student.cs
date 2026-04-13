namespace MyWebSite.Bll.Entities
{
    public class Student
    {      
        public int Id { get; }
        public string LastName { get; }
        public string FirstName { get; }
        public int YearResult { get; set; }
        public int SectionId { get; set; }

        public Student(string lastName, string firstName, int yearResult, int sectionId)
        {
            LastName = lastName;
            FirstName = firstName;
            YearResult = yearResult;
            SectionId = sectionId;
        }

        internal Student(int id, string lastName, string firstName, int yearResult, int sectionId)
            : this(lastName, firstName, yearResult, sectionId)
        {
            Id = id;
        }
    }
}
