using SymphonyLimitedE_project.Database;
using SymphonyLimitedE_project.Models;

namespace SymphonyLimitedE_project.Data
{
    public static class DbSeeder
    {
        public static void Seed(sqldb context)
        {
            context.Database.EnsureCreated();

            // ABOUT US
            if (!context.AboutUs.Any())
            {
                context.AboutUs.Add(new AboutUs
                {
                    Title = "Welcome to Symphony Limited",
                    Description = "Symphony Limited is a leading educational institute dedicated to academic excellence.",
                    Mission = "Provide quality education and professional skills.",
                    Vision = "Become the leading educational institute in Pakistan."
                });
            }

            // CONTACT US
            if (!context.ContactUs.Any())
            {
                context.ContactUs.Add(new ContactUs
                {
                    BranchName = "Karachi Main Campus",
                    Address = "Shahrah-e-Faisal Karachi",
                    PhoneNumber = "+92-300-1234567",
                    Email = "info@symphonylimited.com"
                });
            }

            // FAQS
            if (!context.FAQs.Any())
            {
                context.FAQs.AddRange(

                    new FAQs
                    {
                        Question = "How can I apply for admission?",
                        Answer = "You can apply using the online registration form."
                    },

                    new FAQs
                    {
                        Question = "How do I check my result?",
                        Answer = "Visit the Result page and enter your roll number."
                    },

                    new FAQs
                    {
                        Question = "Do you offer online classes?",
                        Answer = "Yes, online and physical classes are available."
                    }

                );
            }

            // COURSES
            if (!context.Courses.Any())
            {
                context.Courses.AddRange(

                    new Course
                    {
                        CourseName = "ASP.NET Core MVC",
                        CourseDescription = "Complete ASP.NET Core MVC Development",
                        TopicsCovered = "C#, MVC, Entity Framework Core, SQL Server",
                        CourseImage = "aspnet.png"
                    },

                    new Course
                    {
                        CourseName = "Web Development",
                        CourseDescription = "Frontend Development Course",
                        TopicsCovered = "HTML, CSS, JavaScript, Bootstrap",
                        CourseImage = "webdev.png"
                    },

                    new Course
                    {
                        CourseName = "Database Development",
                        CourseDescription = "Learn SQL Server and Database Design",
                        TopicsCovered = "SQL, Stored Procedures, Views, Joins",
                        CourseImage = "sql.png"
                    }

                );
            }

            // ENTRANCE EXAMS
            if (!context.EntranceExams.Any())
            {
                context.EntranceExams.AddRange(

                    new EntranceExam
                    {
                        CourseName = "ASP.NET Core MVC",
                        ExamDate = DateTime.Now.AddDays(15),
                        ExamFee = 1500,
                        Description = "Admission Test for ASP.NET Course"
                    },

                    new EntranceExam
                    {
                        CourseName = "Web Development",
                        ExamDate = DateTime.Now.AddDays(20),
                        ExamFee = 1000,
                        Description = "Admission Test for Web Development"
                    }

                );
            }

            // RESULTS
            if (!context.Results.Any())
            {
                context.Results.AddRange(

                    new Result
                    {
                        RollNumber = "SL001",
                        StudentName = "Ali Khan",
                        Marks = 890,
                        ResultStatus = "Pass",
                        ClassAssigned = "Morning",
                        CourseFees = 25000,
                        PaymentLastDate = DateTime.Now.AddDays(10),
                        AdmissionConfirmed = false
                    },

                    new Result
                    {
                        RollNumber = "SL002",
                        StudentName = "Sara Ahmed",
                        Marks = 845,
                        ResultStatus = "Pass",
                        ClassAssigned = "Evening",
                        CourseFees = 25000,
                        PaymentLastDate = DateTime.Now.AddDays(10),
                        AdmissionConfirmed = false
                    }

                );
            }

            // DEFAULT ADMIN USER
            if (!context.RegisterUser.Any())
            {
                context.RegisterUser.Add(new RegisterUser
                {
                    UserName = "Admin",
                    UserEmail = "admin@symphony.com",
                    UserAddress = "Karachi",
                    UserPassword = "Admin123",
                    UserRole = "Admin",
                    IsEmailVerified = true
                });
            }

            context.SaveChanges();
        }
    }
}