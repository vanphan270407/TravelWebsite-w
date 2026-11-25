
using System;
using System.Linq;
using System.Data.Entity;
using System.Web.Mvc;
using TravelWebsite.Models;

namespace TravelWebsite.Controllers
{
    public class HomeController : Controller
    {
        private TravelWebsiteEntities db = new TravelWebsiteEntities();

        public ActionResult Index(
            string departure,
            string destination,
            DateTime? startDate)
        {
            var tours = db.Tours
                .Include(t => t.TourImages)
                .Include(t => t.Category)
                .Include(t => t.TourItineraries)
                .AsQueryable();

            // Tìm kiếm điểm khởi hành
            if (!string.IsNullOrWhiteSpace(departure))
            {
                tours = tours.Where(t =>
                    t.TourItineraries.Any(i =>
                        i.Title.Contains(departure) ||
                        i.Description.Contains(departure)));
            }

            // Tìm kiếm điểm đến
            if (!string.IsNullOrWhiteSpace(destination))
            {
                tours = tours.Where(t =>
                    t.TourName.Contains(destination) ||
                    t.TourItineraries.Any(i =>
                        i.Title.Contains(destination) ||
                        i.Description.Contains(destination)));
            }

            // Lọc ngày khởi hành theo Booking
            if (startDate.HasValue)
            {
                DateTime date = startDate.Value.Date;
                DateTime nextDate = date.AddDays(1);

                tours = tours.Where(t =>
                    t.Bookings.Any(b =>
                        b.DepartureDate.HasValue &&
                        b.DepartureDate.Value >= date &&
                        b.DepartureDate.Value < nextDate));
            }

            var result = tours.ToList();

            ViewBag.Departure = departure;
            ViewBag.Destination = destination;
            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");

            return View(result);
        }

        public ActionResult Contact()
        {
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
