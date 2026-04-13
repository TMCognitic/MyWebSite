using Dapper;
using MyWebSite.Dal.Entities;
using MyWebSite.Dal.Mappers;
using MyWebSite.Dal.Repositories;
using System.Data;

namespace MyWebSite.Dal.Services
{
    public class StudentService : IStudentRepository
    {
        private readonly IDbConnection _connection;

        public StudentService(IDbConnection connection)
        {
            _connection = connection;
            _connection.Open();
        }

        public IEnumerable<Student> Get()
        {
            using IDataReader reader = _connection.ExecuteReader("SELECT Student_Id, last_name, first_name, year_result, section_id FROM student");

            while (reader.Read())
            {
                yield return reader.ToStudent();
            }
        }

        public Student? Get(int id)
        {
            using IDataReader reader = _connection.ExecuteReader("SELECT Student_Id, last_name, first_name, year_result, section_id FROM student WHERE Id = @Id", param: new { id });

            if (reader.Read())
            {
                return reader.ToStudent();
            }

            return null;
        }

        public void Insert(Student student)
        {
            _connection.Execute("Insert Into Student (last_name, first_name, year_result, section_id) VALUES (@LastName, @FirstName, @YearResult, @SectionId)", param: student);
        }
    }
}
