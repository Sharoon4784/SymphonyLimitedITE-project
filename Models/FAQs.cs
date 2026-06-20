using System.ComponentModel.DataAnnotations;

namespace SymphonyLimitedE_project.Models
{
    public class FAQs
    {
        [Key]
        public int FAQID { get; set; }

        public string Question { get; set; }

        public string Answer { get; set; }
    }
}
