using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelWebsite.Models;

namespace TravelWebsite.Controllers
{
    public class HotelBookingsController : Controller
    {
        // GET: HotelBookings
        TravelWebsiteEntities db = new TravelWebsiteEntities();

        // Danh sách đơn đặt phòng: /HotelBookings
        public ActionResult Index()
        {
            var list = db.HotelBookings.OrderByDescending(b => b.HotelBookingId).ToList();
            return View(list);
        }

        // Chi tiết: /HotelBookings/Details/1
        public ActionResult Details(int id)
        {
            var booking = db.HotelBookings.Find(id);
            return View(booking);
        }

        // Hiện form đặt phòng: /HotelBookings/Create?hotelId=3
        public ActionResult Create(int? hotelId)
        {
            ViewBag.HotelList = new SelectList(db.Hotels, "HotelId", "HotelName");

            var booking = new HotelBooking();
            booking.HotelId = hotelId ?? 0;
            booking.CheckInDate = DateTime.Today.AddDays(1);
            booking.CheckOutDate = DateTime.Today.AddDays(2);
            booking.NumberOfRooms = 1;
            return View(booking);
        }

        // Bấm nút "Đặt phòng"
        [HttpPost]
        public ActionResult Create(HotelBooking booking)
        {
            // Ngày trả phòng phải sau ngày nhận phòng
            if (booking.CheckOutDate <= booking.CheckInDate)
            {
                ModelState.AddModelError("", "Ngày trả phòng phải sau ngày nhận phòng");
                ViewBag.HotelList = new SelectList(db.Hotels, "HotelId", "HotelName", booking.HotelId);
                return View(booking);
            }

            var hotel = db.Hotels.Find(booking.HotelId);
            int nights = (booking.CheckOutDate - booking.CheckInDate).Days;   // số đêm

            booking.TotalAmount = hotel.PricePerNight * nights * booking.NumberOfRooms;   // giá × đêm × phòng
            booking.BookingDate = DateTime.Now;
            booking.Status = "Pending";

            db.HotelBookings.Add(booking);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Hủy đơn
        [HttpPost]
        public ActionResult Delete(int id)
        {
            var booking = db.HotelBookings.Find(id);
            db.HotelBookings.Remove(booking);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
