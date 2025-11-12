using System.ComponentModel.DataAnnotations;

namespace DomadiuosHanyfekry_sec.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [MaxLength(100)]
        [EmailAddress]
        public string Email { get; set; }
        public string? Phone { get; set; }
        [Required]
        public string Password { get; set; }
         public ICollection<Course> Courses { get; set; }
    }
}
