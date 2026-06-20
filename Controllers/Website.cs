using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SymphonyLimitedE_project.Database;
using SymphonyLimitedE_project.Models;
using System.Security.Claims;






namespace SymphonyLimitedE_project.Controllers
{
    
    public class Website : Controller
    {
        private readonly sqldb db;

        public Website(sqldb db)
        {
            this.db = db;
        }
        
        public IActionResult Index()
        {
            return View();
        }
       
        public IActionResult About()
        {
            var data = db.AboutUs.FirstOrDefault();

            if (data == null)
            {
                return Content("No record found in AboutUs table.");
            }

            return View(data);
        }
        
        public IActionResult Contact()
        {
            var data = db.ContactUs.ToList();
            return View(data);
        }
        [HttpPost]
        public IActionResult Contact(
    string Name,
    string Email,
    string Subject,
    string Message)
        {
            var branches = db.ContactUs.ToList();

            ContactMessage cm = new ContactMessage();

            cm.Name = Name;
            cm.Email = Email;
            cm.Subject = Subject;
            cm.Message = Message;

            db.ContactMessages.Add(cm);
            db.SaveChanges();

            ViewBag.msg = "Your message has been sent successfully.";

            ModelState.Clear();

            return View(branches);
        }
        
        public IActionResult Course()
        {
            var data = db.Courses.ToList();

            return View(data);
        }
        
        public IActionResult Result()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Result(string RollNumber)
        {
            if (string.IsNullOrEmpty(RollNumber))
            {
                ViewBag.msg = "Please enter your Roll Number.";
                return View();
            }

            return RedirectToAction("ResultDetails",
                new { rollno = RollNumber });
        }
        public IActionResult ResultDetails(string rollno)
        {
            var data = db.Results
                         .FirstOrDefault(x => x.RollNumber == rollno);

            if (data == null)
            {
                ViewBag.msg = "There is no such roll number in the database.";
                return View("Result");
            }

            return View(data);
        }
        
        public IActionResult FAQs()
        {
            var data = db.FAQs.ToList();

            return View(data);
        }
        
        public IActionResult EntranceExam()
        {
            var data = db.EntranceExams
                         .OrderBy(x => x.ExamDate)
                         .ToList();

            return View(data);
        }


        // Register GET
       
        public IActionResult Register()
        {
            return View();
        }

        // Register POST
        [HttpPost]
        public IActionResult Register(RegisterUser u)
        {
            var checkemail = db.RegisterUser
                               .FirstOrDefault(x => x.UserEmail == u.UserEmail);

            if (checkemail != null)
            {
                ViewBag.msg = "Email Already Exists";
                return View();
            }

            u.UserRole = "Student";
            u.EmailOTP = new Random()
    .Next(100000, 999999)
    .ToString();

            u.OTPExpiry = DateTime.Now.AddMinutes(10);

            u.IsEmailVerified = true;



            db.RegisterUser.Add(u);
            db.SaveChanges();

            return RedirectToAction("Login");
        }

        // Login GET
    
        public IActionResult Login()
        {
            return View();
        }

        // Login POST
        
        [HttpPost]
        public async Task<IActionResult> Login(RegisterUser u)
        {
            var user = db.RegisterUser.FirstOrDefault(x =>
                x.UserEmail == u.UserEmail &&
                x.UserPassword == u.UserPassword);

            if (user == null)
            {
                ViewBag.msg1 = "Invalid Email Or Password";
                return View();
            }

            if (user.IsEmailVerified == false)
            {
                ViewBag.msg1 = "Please Verify Your Email First";
                return View();
            }

            var claims = new List<Claim>()
    {
        new Claim(ClaimTypes.Name, user.UserName),
        new Claim(ClaimTypes.Email, user.UserEmail),
        new Claim(ClaimTypes.Role, user.UserRole)
    };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
    CookieAuthenticationDefaults.AuthenticationScheme,
    principal);

            

            if (user.UserRole == "Admin")
            {
                return RedirectToAction("Index", "admin");
            }

            return RedirectToAction("Index", "Website");
        }
        // Logout
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }
        
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        
        public IActionResult ForgotPassword(string email)
        {
            var user = db.RegisterUser
                .FirstOrDefault(x => x.UserEmail == email);

            if (user == null)
            {
                ViewBag.msg = "Email Not Found";
                return View();
            }

            user.ResetPasswordOTP = Guid.NewGuid().ToString();

            db.SaveChanges();

            string link =
                Url.Action(
                    "ResetPassword",
                    "Website",
                    new { token = user.ResetPasswordOTP },
                    Request.Scheme);

            ViewBag.ResetLink = link;
            ViewBag.msg = "Click the button below to reset your password.";

            return View();
        }
       
        public IActionResult ResetPassword(string token)
        {
            ViewBag.Token = token;
            return View();
        }

        [HttpPost]
        public IActionResult ResetPassword(
            string token,
            string password)
        {
            var user = db.RegisterUser
                .FirstOrDefault(x =>
                    x.ResetPasswordOTP == token);

            if (user == null)
            {
                ViewBag.msg = "Invalid Link";
                return View();
            }

            user.UserPassword = password;

            user.ResetPasswordOTP = null;

            db.SaveChanges();

            return RedirectToAction("Login");
        }
        
        
    }
}