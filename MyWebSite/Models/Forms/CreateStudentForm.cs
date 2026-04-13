using System.ComponentModel.DataAnnotations;

namespace MyWebSite.Models.Forms
{
    public class CreateStudentForm
    {
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string LastName { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string FirstName { get; set; }
        [Range(0, 20)]
        public int YearResult { get; set; }
        public int SectionId { get; set; }

    }
}
