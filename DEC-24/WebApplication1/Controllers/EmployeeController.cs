using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: EmployeeController
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Department()
        {
            return View();
        }

         public ActionResult Salary()
        {
            return View();
        }

    }
}
