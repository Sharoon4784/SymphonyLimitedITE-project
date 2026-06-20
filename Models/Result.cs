using System.ComponentModel.DataAnnotations;

namespace SymphonyLimitedE_project.Models
{
    public class Result
    {
        [Key]
        public int ResultID { get; set; }

        public string RollNumber { get; set; }

        public string StudentName { get; set; }

        public int Marks { get; set; }

        public string ResultStatus { get; set; }     

        public string ClassAssigned { get; set; }     

        public decimal CourseFees { get; set; }

        public DateTime? PaymentLastDate { get; set; }  

        public bool AdmissionConfirmed { get; set; }
    }
}
