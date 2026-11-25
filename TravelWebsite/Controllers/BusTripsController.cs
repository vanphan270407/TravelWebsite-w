using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelWebsite.Models;

namespace TravelWebsite.Controllers
{
    public class BusTripsController : Controller
    {
        TravelWebsiteEntities db = new TravelWebsiteEntities();

        // GET: BusTrips
        public ActionResult Index()
        {
            var list = db.BusTrips.ToList()
                        .OrderBy(t => t.DepartureCity)
                        .ThenBy(t => t.ArrivalCity)
                        .ThenBy(t => t.DepartureTime)
                        .ToList();
            return View(list);
        }
    }
}