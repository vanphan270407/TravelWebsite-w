using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelWebsite.Models;

namespace TravelWebsite.Controllers
{
    public class BusBookingsController : Controller
    {
        // GET: BusBookings
        TravelWebsiteEntities db = new TravelWebsiteEntities();

        // Danh sách đơn đặt vé xe: /BusBookings
        public ActionResult Index()
        {
            var list = db.BusBookings.OrderByDescending(b => b.BusBookingId).ToList();
            return View(list);
        }

        // Chi tiết: /BusBookings/Details/1
        public ActionResult Details(int id)
        {
            var booking = db.BusBookings.Find(id);
            return View(booking);
        }

        // Hiện form đặt vé: /BusBookings/Create?busTripId=3
        public ActionResult Create(int? busTripId)
        {
            LoadLists();

            var booking = new BusBooking();
            booking.BusTripId = busTripId ?? 0;
            booking.NumberOfSeats = 1;
            booking.TravelDate = DateTime.Today.AddDays(1);   // gợi ý sẵn ngày đi là ngày mai
            return View(booking);
        }

        // Bấm nút "Đặt vé"
        [HttpPost]
        public ActionResult Create(BusBooking booking)
        {
            // Số ghế phải từ 1 trở lên
            if (booking.NumberOfSeats < 1)
            {
                ModelState.AddModelError("", "Số ghế phải từ 1 trở lên");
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

            var trip = db.BusTrips.Find(booking.BusTripId);

            booking.TotalAmount = trip.Price * booking.NumberOfSeats;   // giá vé × số ghế
            booking.BookingDate = DateTime.Now;
            booking.Status = "Pending";
            booking.UserId = Session["UserId"] as int?;   // chưa đăng nhập thì để trống

            db.BusBookings.Add(booking);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Xóa đơn
        [HttpPost]
        public ActionResult Delete(int id)
        {
            var booking = db.BusBookings.Find(id);
            db.BusBookings.Remove(booking);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // Lấy danh sách chuyến xe cho ô chọn
        private void LoadLists()
        {
            // Ô chọn chuyến xe
            var items = new List<SelectListItem>();
            var trips = db.BusTrips.ToList()
                          .OrderBy(x => x.DepartureCity)
                          .ThenBy(x => x.ArrivalCity)
                          .ThenBy(x => x.DepartureTime);

            foreach (var t in trips)
            {
                items.Add(new SelectListItem
                {
                    Value = t.BusTripId.ToString(),
                    Text = t.Company + ": " + t.DepartureCity + " → " + t.ArrivalCity + " (" + t.DepartureTime.ToString(@"hh\:mm") + ")"
                });
            }
            ViewBag.TripList = items;

        }
    }
}