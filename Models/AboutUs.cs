using System.ComponentModel.DataAnnotations;

namespace SymphonyLimitedE_project.Models
{
    public class AboutUs
    {
        [Key]
        public int AboutID { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Mission { get; set; }

        public string Vision { get; set; }
    }
}
