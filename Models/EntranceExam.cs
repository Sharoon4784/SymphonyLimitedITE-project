using System.ComponentModel.DataAnnotations;

namespace SymphonyLimitedE_project.Models
{
    public class EntranceExam
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CourseName { get; set; }

        [Required]
        public DateTime ExamDate { get; set; }

        [Required]
        public decimal ExamFee { get; set; }

        [Required]
        public string Description { get; set; }
    }
}
