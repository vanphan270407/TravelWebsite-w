using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using TravelWebsite.Models;


namespace TravelWebsite.Controllers
{
    public class BookingsController : Controller
    {
        TravelWebsiteEntities db = new TravelWebsiteEntities();

        // Trang danh sách: /Bookings
        public ActionResult Index()
        {
            var list = db.Bookings.OrderByDescending(b => b.BookingId).ToList();
            return View(list);
        }

        // Trang chi tiết: /Bookings/Details/1
        public ActionResult Details(int id)
        {
            var booking = db.Bookings.Find(id);
            return View(booking);
        }

        // Hiện form đặt tour: /Bookings/Create
        public ActionResult Create()
        {
            ViewBag.TourId = new SelectList(db.Tours, "TourId", "TourName");
            return View();
        }

        // Bấm nút "Đặt tour" thì chạy hàm này
        [HttpPost]
        public ActionResult Create(Booking booking)
        {
            // Kiểm tra ngày về phải sau ngày đi
            if (booking.ReturnDate < booking.DepartureDate)
            {
                ModelState.AddModelError("", "Ngày về phải sau ngày đi");
                ViewBag.TourId = new SelectList(db.Tours, "TourId", "TourName");
                return View(booking);
            }

            // Lấy tour ra để tính tiền
            var tour = db.Tours.Find(booking.TourId);

            booking.BookingDate = DateTime.Now;                                   // ngày đặt vé
            booking.TotalAmount = Convert.ToDecimal(tour.Price) * booking.NumberOfPeople;  // tổng tiền
            booking.Status = "Pending";                                           // chờ xác nhận

            db.Bookings.Add(booking);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult Delete(int id)
        {
            var booking = db.Bookings.Find(id);
            db.Bookings.Remove(booking);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }


}
