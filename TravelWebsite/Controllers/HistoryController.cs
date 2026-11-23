using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelWebsite.Models;

namespace TravelWebsite.Controllers
{
    public class HistoryController : Controller
    {
        TravelWebsiteEntities db = new TravelWebsiteEntities();
        // GET: History
        // Trang lịch sử đặt chỗ: /History
        // Lọc theo tên/số điện thoại/email: /History?q=0901234567
        // Lọc theo loại: /History?type=Máy bay
        public ActionResult Index(string q, string type)
        {
            var list = new List<HistoryItem>();

            // 1. Các đơn đặt TOUR
            foreach (var b in db.Bookings.ToList())
            {
                var item = new HistoryItem();
                item.Type = "Tour";
                item.ControllerName = "Bookings";
                item.Id = b.BookingId;
                item.CustomerName = b.CustomerName;
                item.Phone = b.Phone;
                item.Email = b.Email;
                item.Description = b.Tour.TourName;
                item.BookingDate = b.BookingDate;
                item.TotalAmount = b.TotalAmount;
                item.Status = b.Status;
                list.Add(item);
            }

            // 2. Các đơn đặt KHÁCH SẠN
            foreach (var b in db.HotelBookings.ToList())
            {
                var item = new HistoryItem();
                item.Type = "Khách sạn";
                item.ControllerName = "HotelBookings";
                item.Id = b.HotelBookingId;
                item.CustomerName = b.CustomerName;
                item.Phone = b.Phone;
                item.Email = b.Email;
                item.Description = b.Hotel.HotelName + ": " + b.CheckInDate.ToString("dd/MM/yyyy") + " - " + b.CheckOutDate.ToString("dd/MM/yyyy");
                item.BookingDate = b.BookingDate;
                item.TotalAmount = b.TotalAmount;
                item.Status = b.Status;
                list.Add(item);
            }

            // 3. Các đơn đặt VÉ MÁY BAY
            foreach (var b in db.FlightBookings.ToList())
            {
                var item = new HistoryItem();
                item.Type = "Máy bay";
                item.ControllerName = "FlightBookings";
                item.Id = b.FlightBookingId;
                item.CustomerName = b.CustomerName;
                item.Phone = b.Phone;
                item.Email = b.Email;
                item.Description = b.Flight.FlightNumber + ": " + b.Flight.DepartureCity + " → " + b.Flight.ArrivalCity + TripInfo(b.TravelDate, b.Flight.DepartureTime);
                item.BookingDate = b.BookingDate;
                item.TotalAmount = b.TotalAmount;
                item.Status = b.Status;
                list.Add(item);
            }

            // 4. Các đơn đặt XE KHÁCH
            foreach (var b in db.BusBookings.ToList())
            {
                var item = new HistoryItem();
                item.Type = "Xe khách";
                item.ControllerName = "BusBookings";
                item.Id = b.BusBookingId;
                item.CustomerName = b.CustomerName;
                item.Phone = b.Phone;
                item.Email = b.Email;
                item.Description = b.BusTrip.Company + ": " + b.BusTrip.DepartureCity + " → " + b.BusTrip.ArrivalCity + TripInfo(b.TravelDate, b.BusTrip.DepartureTime);
                item.BookingDate = b.BookingDate;
                item.TotalAmount = b.TotalAmount;
                item.Status = b.Status;
                list.Add(item);
            }

            // Lọc theo tên / số điện thoại / email nếu khách có gõ vào ô tìm kiếm
            if (!string.IsNullOrWhiteSpace(q))
            {
                string keyword = q.Trim().ToLower();
                list = list.Where(x => (x.CustomerName ?? "").ToLower().Contains(keyword)
                                    || (x.Phone ?? "").Contains(keyword)
                                    || (x.Email ?? "").ToLower().Contains(keyword)).ToList();
            }

            // Lọc theo loại nếu có chọn
            if (!string.IsNullOrEmpty(type))
            {
                list = list.Where(x => x.Type == type).ToList();
            }

            ViewBag.Q = q;
            ViewBag.Type = type;

            // Đơn mới đặt nằm trên cùng
            return View(list.OrderByDescending(x => x.BookingDate).ToList());
        }

        // Ghép ngày đi và giờ đi thành một chuỗi, ví dụ " (25/11/2026 07:00)"
        private string TripInfo(DateTime? goDate, TimeSpan time)
        {
            string text = "";
            if (goDate.HasValue) text = goDate.Value.ToString("dd/MM/yyyy") + " ";
            text += time.ToString(@"hh\:mm");
            return " (" + text + ")";
        }
    }
}
