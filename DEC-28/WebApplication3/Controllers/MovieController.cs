using Microsoft.AspNetCore.Mvc;

namespace WebApplication4.Controllers
{
    public class MovieController : Controller
    {
        // GET: MovieController
        public ActionResult Index()
        {   
            ViewData["Movie Name"]="Interstellar";
            ViewData["Director"]="Christoher Nolan";
            ViewData["Genre"]="Sci-Fi";
            ViewData["Duration"]=169;
            ViewData["Realease Year"]=2014;
            return View();
        }

        public ActionResult Recommendations()
        {
            ViewBag.Movies=new List<string>
            {
                "Inception",
                "The Dark Knight",
                "The Prestige",
                "Oppenheimer",
                "Tenet"
            };
            ViewData["Message"]="Recommended Movies";
            ViewBag.Message = ViewData["Message"];
            
            return View();
        }

    }


}
