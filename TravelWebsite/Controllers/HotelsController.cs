using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelWebsite.Models;

namespace TravelWebsite.Controllers
{
    public class HotelsController : Controller
    {
        // GET: Hotels
        TravelWebsiteEntities db = new TravelWebsiteEntities();

        // Trang danh sách khách sạn: /Hotels
        public ActionResult Index()
        {
            var list = db.Hotels.OrderBy(h => h.City).ToList();
            return View(list);
        }
    }
}