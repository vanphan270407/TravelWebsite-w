using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelWebsite.Models;

namespace TravelWebsite.Controllers
{
    public class FlightBookingsController : Controller
    {
        // GET: FlightBookings
        TravelWebsiteEntities db = new TravelWebsiteEntities();

        // Danh sách đơn đặt vé: /FlightBookings
        // Danh sách đơn đặt vé: /FlightBookings
        public ActionResult Index()
        {
            var list = db.FlightBookings.OrderByDescending(b => b.FlightBookingId).ToList();
            return View(list);
        }

        // Chi tiết: /FlightBookings/Details/1
        public ActionResult Details(int id)
        {
            var booking = db.FlightBookings.Find(id);
            return View(booking);
        }

        // Hiện form đặt vé: /FlightBookings/Create?flightId=3
        public ActionResult Create(int? flightId)
        {
            LoadLists();

            var booking = new FlightBooking();
            booking.FlightId = flightId ?? 0;
            booking.NumberOfTickets = 1;
            booking.TravelDate = DateTime.Today.AddDays(1);   // gợi ý sẵn ngày đi là ngày mai
            return View(booking);
        }

        // Bấm nút "Đặt vé"
        [HttpPost]
        public ActionResult Create(FlightBooking booking)
        {
            // Số vé phải từ 1 trở lên
            if (booking.NumberOfTickets < 1)
            {
                ModelState.AddModelError("", "Số vé phải từ 1 trở lên");
                LoadLists();
                return View(booking);
            }

            // Phải chọn ngày đi, và ngày đi không được ở quá khứ
            if (booking.TravelDate == null || booking.TravelDate.Value.Date < DateTime.Today)
            {
                ModelState.AddModelError("", "Vui lòng chọn ngày đi từ hôm nay trở đi");
                LoadLists();
                return View(booking);
            }

            var flight = db.Flights.Find(booking.FlightId);

            booking.TotalAmount = flight.Price * booking.NumberOfTickets;   // giá vé × số vé
            booking.BookingDate = DateTime.Now;
            booking.Status = "Pending";
            booking.UserId = Session["UserId"] as int?;   // chưa đăng nhập thì để trống

            db.FlightBookings.Add(booking);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Xóa đơn
        [HttpPost]
        public ActionResult Delete(int id)
        {
            var booking = db.FlightBookings.Find(id);
            db.FlightBookings.Remove(booking);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // Lấy danh sách chuyến bay cho ô chọn
        private void LoadLists()
        {
            // Ô chọn chuyến bay
            var items = new List<SelectListItem>();
            var flights = db.Flights.ToList()
                            .OrderBy(x => x.DepartureCity)
                            .ThenBy(x => x.ArrivalCity)
                            .ThenBy(x => x.DepartureTime);

            foreach (var f in flights)
            {
                items.Add(new SelectListItem
                {
                    Value = f.FlightId.ToString(),
                    Text = f.FlightNumber + ": " + f.DepartureCity + " → " + f.ArrivalCity + " (" + f.DepartureTime.ToString(@"hh\:mm") + ")"
                });
            }
            ViewBag.FlightList = items;

        }
    }
}
