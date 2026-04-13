using MyWebSite.Bll.Entities;
using MyWebSite.Bll.Mappers;
using MyWebSite.Bll.Repositories;
using System.Data;

using IDalStudentRepository = MyWebSite.Dal.Repositories.IStudentRepository;

namespace MyWebSite.Bll.Services
{
    public class StudentService : IStudentRepository
    {
        private readonly IDalStudentRepository _studentRepository;

        public StudentService(IDalStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public IEnumerable<Student> Get()
        {
            return _studentRepository.Get().Select(st => st.ToBll());
        }

        public Student? Get(int id)
        {
            return _studentRepository.Get(id)?.ToBll();
        }

        public void Insert(Student student)
        {
            _studentRepository.Insert(student.ToDal());
        }
    }
}
