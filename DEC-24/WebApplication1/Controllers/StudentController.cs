using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class StudentController : Controller
    {
        // GET: HomeController1
        public ActionResult Index()
        {
            // ViewData["Name"]="Mani";
            // ViewData["Age"]=22;
            // ViewData["Course"]="DS";
            // ViewData["Marks"]=88;

            // List<string> students=new List<string>()
            // {
            //     "Rahul","Mani","Arjun","Amit"
            // };

            // ViewData["Students"]=students;

            // ViewBag.Name="Rahul";
            // ViewBag.Age=22;
            // ViewBag.Course="Data Science";
            // ViewBag.Marks=90;

            // ViewBag.Students=students;

            // ViewData["Name"]="Rahul";
            // ViewBag.Course="C#";
            // TempData["Message"]="Student Registered successully.";

            Student student=new Student()
            {
                Id=01,Name="Rahul",Course="C#",Marks=88
            };

            return View(student);
        }

        public ActionResult FirstName()
        {
            return View();
        }

        public ActionResult LastName()
        {
            return View();
        }

        public ActionResult Details()
        {
            return View();
        }

    }
}
