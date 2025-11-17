using System.ComponentModel.DataAnnotations;

namespace WebApplicationMVC.Models
{
    public class StudentModel
    {

        public int Id { get; set; }

        [RegularExpression(@"^[A-Z].*")]
        [Required]
        [StringLength(30)]
        public string Name { get; set; }

        [RegularExpression(@"^[A-Z].*")]
        [Required]
        [StringLength(30)]
        public string Surname { get; set; }

        [RegularExpression(@"^\d{4}[\/]\d{4}$")]
        [Required]
        public string Index { get; set; }
    }
}
