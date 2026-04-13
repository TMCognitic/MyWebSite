using MyWebSite.Bll.Entities;
using DE = MyWebSite.Dal.Entities;

namespace MyWebSite.Bll.Mappers
{
    internal static class Mappers
    {
        extension(DE.Student entity)
        {
            internal Student ToBll()
            {
                return new Student(entity.Id, entity.LastName, entity.FirstName, entity.YearResult, entity.SectionId);
            }
        }

        extension(Student entity)
        {
            internal DE.Student ToDal()
            {
                return new DE.Student() { Id = entity.Id, LastName = entity.LastName, FirstName = entity.FirstName, YearResult = entity.YearResult, SectionId = entity.SectionId };
            }
        }
    }
}
