using MyWebSite.Dal.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MyWebSite.Dal.Mappers
{
    internal static class Mappers
    {
        extension(IDataReader reader)
        {
            internal Student ToStudent()
            {
                return new Student()
                {
                    Id = (int)reader["Student_Id"],
                    LastName = (string)reader["last_name"],
                    FirstName = (string)reader["first_name"],
                    YearResult = (int)reader["year_result"],
                    SectionId = (int)reader["section_id"],
                };
            }
        }
    }
}
