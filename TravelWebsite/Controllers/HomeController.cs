using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelWebsite.Models;

namespace TravelWebsite.Controllers
{
    public class HomeController : Controller
    {
        private TravelWebsiteEntities db = new TravelWebsiteEntities();
        public ActionResult Index()
        {
            // Lấy danh sách Categories để đưa vào thẻ select
            ViewBag.Categories = db.Categories.ToList();

            // Lấy danh sách Tour (ví dụ lấy 6 tour mới nhất)
            var featuredTours = db.Tours.OrderByDescending(t => t.TourId).Take(6).ToList();

            // Truyền sang View
            return View(featuredTours);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}