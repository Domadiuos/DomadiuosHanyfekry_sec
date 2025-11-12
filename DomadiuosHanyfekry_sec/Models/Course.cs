using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomadiuosHanyfekry_sec.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }
        [Required]
        [MaxLength(100)]
        public string Title { get; set; }
        [MaxLength(500)]
        public string Description { get; set; }
        public string Status { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }
        public Student  Student{ get; set; }
    }
}
