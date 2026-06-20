using Microsoft.EntityFrameworkCore;
using SymphonyLimitedE_project.Models;

namespace SymphonyLimitedE_project.Database
{
    public class sqldb : DbContext
    {
        public sqldb(DbContextOptions<sqldb> options)
            : base(options)
        {
        }

        public DbSet<RegisterUser> RegisterUser { get; set; }
        public DbSet<FAQs> FAQs { get; set; }
        public DbSet<Result> Results { get; set; }
        public DbSet<AboutUs> AboutUs { get; set; }
        public DbSet<EntranceExam> EntranceExams { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<ContactUs> ContactUs { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
    }
}