using MyWebSite.Bll.Entities;

namespace MyWebSite.Bll.Repositories
{
    public interface IStudentRepository
    {
        IEnumerable<Student> Get();
        Student? Get(int id);
        void Insert(Student student);
    }
}
