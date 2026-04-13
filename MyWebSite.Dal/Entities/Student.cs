namespace MyWebSite.Dal.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public int YearResult { get; set; }
        public int SectionId { get; set; }
    }
}
