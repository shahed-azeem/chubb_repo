using Microsoft.AspNetCore.Mvc;
namespace WebApplication4.Controllers;
public class ReservationController : Controller
{
    public IActionResult Book()
    {
        TempData["Message"] = "Hotel reservation successful!";

        ViewData["HotelName"] = "Taj Krishna";

        ViewBag.RoomType = "Deluxe Room";

        TempData["HotelName"] = ViewData["HotelName"];
        TempData["RoomType"] = ViewBag.RoomType;

        return RedirectToAction("Confirmation");
    }

    public IActionResult Confirmation()
    {
        ViewBag.Message = TempData.Peek("Message");
        ViewBag.HotelName = TempData["HotelName"];
        ViewBag.RoomType = TempData["RoomType"];

        TempData.Keep("Message");

        return View("~/Views/Hotel/Confirmation.cshtml");
    }
}