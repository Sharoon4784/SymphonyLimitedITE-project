using System.ComponentModel.DataAnnotations;

namespace SymphonyLimitedE_project.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        public string CourseName { get; set; }

        [Required]
        public string CourseDescription { get; set; }

        [Required]
        public string TopicsCovered { get; set; }

        // Image file name only (e.g. java.png)
        public string CourseImage { get; set; }
    }
}
