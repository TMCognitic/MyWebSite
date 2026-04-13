using MyWebSite.Dal.Entities;
using MyWebSite.Dal.Repositories;

namespace MyWebSite.Dal.Services
{
    public class FakeStudentService : IStudentRepository
    {
        private readonly IList<Student> _students;

        public FakeStudentService(IList<Student> students)
        {
            _students = students;
        }

        public IEnumerable<Student> Get()
        {
            return _students;
        }

        public Student? Get(int id)
        {
            return _students.SingleOrDefault(x => x.Id == id);
        }

        public void Insert(Student student)
        {
            student.Id = _students.Count == 0 ? 1 : _students.Max(st => st.Id) + 1;
            _students.Add(student);
        }
    }
}
