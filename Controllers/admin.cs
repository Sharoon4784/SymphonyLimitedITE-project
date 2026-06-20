using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SymphonyLimitedE_project.Database;
using SymphonyLimitedE_project.Models;
using ClosedXML.Excel;
using System.IO;

namespace SymphonyLimitedE_project.Controllers
{
    [Authorize(Roles = "Admin")]
    public class admin : Controller
    {
        private readonly sqldb db;

        public admin(sqldb db)
        {
            this.db = db;
        }
        public IActionResult Index()
        {
            ViewBag.TotalCourses = db.Courses.Count();
            ViewBag.TotalStudents = db.RegisterUser.Count();
            ViewBag.TotalExams = db.EntranceExams.Count();
            ViewBag.TotalMessages = db.ContactMessages.Count();
            return View();
        }
        public IActionResult ManageFAQ()
        {
            var data = db.FAQs.ToList();
            return View(data);
        }
        public IActionResult AddFAQ()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddFAQ(FAQs f)
        {
            db.FAQs.Add(f);
            db.SaveChanges();

            return RedirectToAction("ManageFAQ");
        }
        public IActionResult EditFAQ(int id)
        {
            var row = db.FAQs.Find(id);
            return View(row);
        }

        [HttpPost]
        public IActionResult EditFAQ(FAQs f)
        {
            db.FAQs.Update(f);
            db.SaveChanges();

            return RedirectToAction("ManageFAQ");
        }
        public IActionResult DeleteFAQ(int id)
        {
            var row = db.FAQs.Find(id);

            db.FAQs.Remove(row);

            db.SaveChanges();

            return RedirectToAction("ManageFAQ");
        }
        public IActionResult ManageResults()
        {
            var data = db.Results.ToList();
            return View(data);
        }
        public IActionResult AddResult()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddResult(Result r)
        {
            db.Results.Add(r);
            db.SaveChanges();

            return RedirectToAction("ManageResults");
        }

        public IActionResult EditResult(int id)
        {
            var row = db.Results.Find(id);
            return View(row);
        }

        [HttpPost]
        public IActionResult EditResult(Result r)
        {
            db.Results.Update(r);
            db.SaveChanges();

            return RedirectToAction("ManageResults");
        }

        public IActionResult DeleteResult(int id)
        {
            var row = db.Results.Find(id);

            db.Results.Remove(row);
            db.SaveChanges();

            return RedirectToAction("ManageResults");
        }
        public IActionResult ManageAbout()
        {
            var data = db.AboutUs.ToList();
            return View(data);
        }

        [HttpGet]
        public IActionResult EditAbout(int id)
        {
            var data = db.AboutUs.Find(id);

            if (data == null)
            {
                return NotFound();
            }

            return View(data);
        }

        [HttpPost]
        public IActionResult EditAbout(AboutUs a)
        {
            db.AboutUs.Update(a);
            db.SaveChanges();

            return RedirectToAction("ManageAbout");
        }
        public IActionResult ShowExam()
        {
            var data = db.EntranceExams
                         .OrderBy(x => x.ExamDate)
                         .ToList();

            return View(data);
        }
        public IActionResult AddExam()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddExam(EntranceExam exam)
        {
            if (ModelState.IsValid)
            {
                db.EntranceExams.Add(exam);
                db.SaveChanges();

                return RedirectToAction("ShowExam");
            }

            return View(exam);
        }
        public IActionResult EditExam(int id)
        {
            var data = db.EntranceExams.Find(id);

            return View(data);
        }
        [HttpPost]
        public IActionResult EditExam(EntranceExam exam)
        {
            db.EntranceExams.Update(exam);
            db.SaveChanges();

            return RedirectToAction("ShowExam");
        }
        public IActionResult DeleteExam(int id)
        {
            var data = db.EntranceExams.Find(id);

            db.EntranceExams.Remove(data);
            db.SaveChanges();

            return RedirectToAction("ShowExam");
        }
        public IActionResult ManageCourse()
        {
            var data = db.Courses.ToList();
            return View(data);
        }
        public IActionResult AddCourse()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddCourse(Course c)
        {
            if (ModelState.IsValid)
            {
                db.Courses.Add(c);
                db.SaveChanges();

                return RedirectToAction("ManageCourse");
            }

            return View(c);
        }
        public IActionResult EditCourse(int id)
        {
            var data = db.Courses.Find(id);

            return View(data);
        }

        [HttpPost]
        public IActionResult EditCourse(Course c)
        {
            db.Courses.Update(c);
            db.SaveChanges();

            return RedirectToAction("ManageCourse");
        }
        public IActionResult DeleteCourse(int id)
        {
            var data = db.Courses.Find(id);

            db.Courses.Remove(data);
            db.SaveChanges();

            return RedirectToAction("ManageCourse");
        }
        public IActionResult ManageContact()
        {
            var data = db.ContactUs.ToList();
            return View(data);
        }
        public IActionResult AddContact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddContact(ContactUs c)
        {
            if (ModelState.IsValid)
            {
                db.ContactUs.Add(c);
                db.SaveChanges();

                return RedirectToAction("ManageContact");
            }

            return View(c);
        }
        public IActionResult EditContact(int id)
        {
            var data = db.ContactUs.Find(id);

            return View(data);
        }

        [HttpPost]
        public IActionResult EditContact(ContactUs c)
        {
            db.ContactUs.Update(c);
            db.SaveChanges();

            return RedirectToAction("ManageContact");
        }
        public IActionResult DeleteContact(int id)
        {
            var data = db.ContactUs.Find(id);

            db.ContactUs.Remove(data);
            db.SaveChanges();

            return RedirectToAction("ManageContact");
        }
        public IActionResult ManageMessages()
        {
            var data = db.ContactMessages.ToList();

            return View(data);
        }
        

public IActionResult ExportResults()
    {
        var results = db.Results.ToList();

        using (var workbook = new XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add("Results");

            // Headers
            worksheet.Cell(1, 1).Value = "Roll Number";
            worksheet.Cell(1, 2).Value = "Student Name";
            worksheet.Cell(1, 3).Value = "Marks";
            worksheet.Cell(1, 4).Value = "Result Status";
            worksheet.Cell(1, 5).Value = "Class Assigned";
            worksheet.Cell(1, 6).Value = "Admission Status";

            int row = 2;

                foreach (var item in results)
                {
                    worksheet.Cell(row, 1).Value = item.RollNumber;
                    worksheet.Cell(row, 2).Value = item.StudentName;
                    worksheet.Cell(row, 3).Value = item.Marks;
                    worksheet.Cell(row, 4).Value = item.ResultStatus;
                    worksheet.Cell(row, 5).Value = item.ClassAssigned;
                    worksheet.Cell(row, 6).Value = item.CourseFees;
                    worksheet.Cell(row, 7).Value = item.PaymentLastDate?.ToString("dd-MM-yyyy");
                    worksheet.Cell(row, 8).Value = item.AdmissionConfirmed ? "Yes" : "No";

                    var currentRow = worksheet.Range(row, 1, row, 8);

                    if (item.AdmissionConfirmed)
                    {
                        currentRow.Style.Fill.BackgroundColor = XLColor.LightGreen;
                    }
                    else if (item.ResultStatus == "Pending")
                    {
                        currentRow.Style.Fill.BackgroundColor = XLColor.Yellow;
                    }
                    else if (item.ResultStatus == "Fail")
                    {
                        currentRow.Style.Fill.BackgroundColor = XLColor.LightCoral;
                    }

                    row++;
                }
                var header = worksheet.Range("A1:H1");

                header.Style.Font.Bold = true;
                header.Style.Fill.BackgroundColor = XLColor.DarkBlue;
                header.Style.Font.FontColor = XLColor.White;
                worksheet.Columns().AdjustToContents();

            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);

                var content = stream.ToArray();

                return File(
                    content,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "Symphony_Results_Report.xlsx");
            }
        }
    }
}
}
