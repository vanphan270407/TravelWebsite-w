using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelWebsite.Models;

namespace TravelWebsite.Controllers
{
    public class AdminController : Controller
    {
       private TravelWebsiteEntities db = new TravelWebsiteEntities();

        public ActionResult Index()
        {
            var categories = db.Categories.ToList();
            var tours = db.Tours.ToList();
            var bookings = db.Bookings.ToList();
            var payments = db.Payments.ToList();

            ViewBag.TotalCategories = db.Categories.Count();
           ViewBag.TotalTours = db.Tours.Count();
           ViewBag.TotalUsers = db.Users.Count();
           ViewBag.TotalBookings = db.Bookings.Count();

            // Biểu đồ cột: số tour theo danh mục
            // Gộp các danh mục trùng tên

            var chartData = categories
                .GroupBy(c => (c.Name ?? "").Trim(),
                         StringComparer.OrdinalIgnoreCase)
                .Select(g => new
                {
                    Name = g.Key,

                    TotalTours = g.Sum(c =>
                        tours.Count(t => t.CategoryId == c.CategoryId)
                    )
                })
                .OrderBy(x => x.Name)
                .ToList();

            ViewBag.ChartLabels = chartData
                .Select(x => x.Name)
                .ToList();

            ViewBag.ChartValues = chartData
                .Select(x => x.TotalTours)
                .ToList();

            // Đếm số đơn đặt của từng miền
            int bac = 0, trung = 0, nam = 0;
            foreach (var b in bookings)
            {
                var tour = tours.First(t => t.TourId == b.TourId);
                var cat = categories.First(c => c.CategoryId == tour.CategoryId);

                if (cat.Name.StartsWith("Miền Bắc")) bac++;
                else if (cat.Name.StartsWith("Miền Trung")) trung++;
                else if (cat.Name.StartsWith("Miền Nam")) nam++;
            }
            // Đơn đã thanh toán
            int paid = bookings.Count(b => payments.Any(p => p.BookingId == b.BookingId));

            // Đổi ra phần trăm (nếu chưa có đơn thì là 0)
            int total = bookings.Count;
            ViewBag.PctBac = total == 0 ? 0 : bac * 100 / total;
            ViewBag.PctTrung = total == 0 ? 0 : trung * 100 / total;
            ViewBag.PctNam = total == 0 ? 0 : nam * 100 / total;
            ViewBag.PctPaid = total == 0 ? 0 : paid * 100 / total;
            Babangthongtin();
            return View();
        }
        // Tính số liệu cho ba bảng thông tin thêm vào Dashboard    
        private void Babangthongtin()
        {
            var vn = new System.Globalization.CultureInfo("vi-VN");

            var payments = db.Payments.ToList();
            var bookings = db.Bookings.ToList();
            var reviews = db.Reviews.ToList();
            var tours = db.Tours.ToList();
            var users = db.Users.ToList();

            // 1. Doanh thu = cộng tất cả khoản thanh toán
            decimal revenue = 0;
            foreach (var p in payments)
            {
                revenue += Convert.ToDecimal(p.Amount);
            }
            ViewBag.Revenue = revenue.ToString("N0", vn) + "đ";

            // 2. Đơn chờ xử lý = đơn chưa có thanh toán nào
            int pending = 0;
            foreach (var b in bookings)
            {
                bool daThanhToan = payments.Any(p => p.BookingId == b.BookingId);
                if (!daThanhToan) pending++;
            }
            ViewBag.PendingCount = pending;

            // 3. Đánh giá trung bình
            ViewBag.ReviewCount = reviews.Count;
            if (reviews.Count == 0)
            {
                ViewBag.AvgRating = "Chưa có";
            }
            else
            {
                double tong = 0;
                foreach (var r in reviews)
                {
                    tong += Convert.ToDouble(r.Rating);
                }
                ViewBag.AvgRating = (tong / reviews.Count).ToString("0.0", vn) + " / 5";
            }

            // 4. Lấy 6 đơn mới nhất
            var recent = new List<RecentBookingRow>();
            var newest = bookings.OrderByDescending(b => b.BookingDate)
                                 .ThenByDescending(b => b.BookingId)
                                 .Take(6);

            foreach (var b in newest)
            {
                var tour = tours.FirstOrDefault(t => t.TourId == b.TourId);
                var user = users.FirstOrDefault(u => u.UserId == b.UserId);

                // Ưu tiên tên khách ghi trên đơn, không có thì lấy tên tài khoản
                string customer = "";
                if (!string.IsNullOrEmpty(b.CustomerName)) customer = b.CustomerName;
                else if (user != null) customer = user.FullName;

                recent.Add(new RecentBookingRow
                {
                    BookingId = b.BookingId,
                    Customer = customer,
                    TourName = tour != null ? tour.TourName : "(tour đã bị xóa)",
                    Date = string.Format("{0:dd/MM/yyyy}", b.BookingDate),
                    Paid = payments.Any(p => p.BookingId == b.BookingId)
                });
            }
            ViewBag.Recent = recent;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
    public class RecentBookingRow
    {
        public int BookingId { get; set; }
        public string Customer { get; set; }
        public string TourName { get; set; }
        public string Date { get; set; }
        public bool Paid { get; set; }
    }

}