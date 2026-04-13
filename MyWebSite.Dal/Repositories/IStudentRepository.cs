using MyWebSite.Dal.Entities;

namespace MyWebSite.Dal.Repositories
{
    public interface IStudentRepository
    {
        IEnumerable<Student> Get();
        Student? Get(int id);
        void Insert(Student student);
        
    }
}
