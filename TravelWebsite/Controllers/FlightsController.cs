using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelWebsite.Models;

namespace TravelWebsite.Controllers
{
    public class FlightsController : Controller
    {
        // GET: Flights
        TravelWebsiteEntities db = new TravelWebsiteEntities();

        // Danh sách chuyến bay: /Flights
        public ActionResult Index()
        {
            var list = db.Flights.ToList()
              .OrderBy(f => f.DepartureCity)
              .ThenBy(f => f.ArrivalCity)
              .ThenBy(f => f.DepartureTime)
              .ToList();
            return View(list);
        }

    }
}
