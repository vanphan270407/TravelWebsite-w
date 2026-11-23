using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelWebsite.Models;
using TravelWebsite.Models.ViewModels;
using System.Data.Entity;

namespace TravelWebsite.Controllers
{
    public class ReviewController : Controller
    {
        // GET: Review
        TravelWebsiteEntities db = new TravelWebsiteEntities();
        public ActionResult Index(string search, string region)
        {
            // Lấy tất cả tour
            var tours = db.Tours.AsQueryable();

            // Tìm kiếm theo tên tour
            if (!string.IsNullOrEmpty(search))
            {
                tours = tours.Where(t => t.TourName.Contains(search));
            }

            // Lọc theo khu vực
            if (!string.IsNullOrEmpty(region))
            {
                tours = tours.Where(t => t.Category.Name.Contains(region));
            }

            // Chuyển dữ liệu sang ViewModel
            var model = tours.Select(t => new ReviewIndexViewModel
            {
                TourId = t.TourId,
                TourName = t.TourName,
                CategoryName = t.Category.Name,

                ReviewCount = t.Reviews.Count(),

                AverageRating = t.Reviews.Any()
                    ? t.Reviews.Average(r => (double)r.Rating)
                    : 0
            }).ToList();

            return View(model);
        }
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            var tour = db.Tours
                .Include(t => t.Reviews.Select(r => r.User))
                .FirstOrDefault(t => t.TourId == id.Value);

            if (tour == null)
            {
                return HttpNotFound();
            }

            var reviews = tour.Reviews
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            var model = new ReviewDetailsViewModel
            {
                TourId = tour.TourId,
                TourName = tour.TourName,
                ReviewCount = reviews.Count,
                AverageRating = reviews.Any()
                    ? reviews.Average(r => (double)r.Rating)
                    : 0,
                Reviews = reviews
            };

            return View(model);
        }
        [HttpGet]
        public ActionResult Create(int? tourId)
        {

            if (Session["UserId"] == null)
            {
                TempData["Message"] = "Bạn chưa đăng nhập. Vui lòng đăng nhập để đánh giá tour.";
                return RedirectToAction("Details", new { id = tourId });
            }

            if (tourId == null)
            {
                return HttpNotFound();
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            var tour = db.Tours.FirstOrDefault(t => t.TourId == tourId.Value);
            var user = db.Users.FirstOrDefault(u => u.UserId == userId);

            if (tour == null || user == null)
            {
                return HttpNotFound();
            }

            var model = new ReviewCreateViewModel
            {
                TourId = tour.TourId,
                TourName = tour.TourName,
                CustomerName = user.FullName
            };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ReviewCreateViewModel model)
        {
            if (Session["UserId"] == null)
            {
                TempData["Message"] = "Bạn chưa đăng nhập. Vui lòng đăng nhập để đánh giá tour.";
                return RedirectToAction("Details", new { id = model.TourId });
            }

            var tour = db.Tours.FirstOrDefault(t => t.TourId == model.TourId);

            if (tour == null)
            {
                return HttpNotFound();
            }

            model.TourName = tour.TourName;

            int userId = Convert.ToInt32(Session["UserId"]);

            var user = db.Users.FirstOrDefault(u => u.UserId == userId);

            if (user == null)
            {
                return HttpNotFound();
            }

            model.CustomerName = user.FullName;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Kiểm tra đã đánh giá chưa
            bool alreadyReviewed = db.Reviews.Any(r =>
                r.UserId == userId &&
                r.TourId == model.TourId);

            if (alreadyReviewed)
            {
                ModelState.AddModelError("", "Bạn đã đánh giá tour này rồi.");
                return View(model);
            }

            // Kiểm tra đã thanh toán tour chưa
            bool hasPaidBooking = db.Bookings.Any(b =>
                b.UserId == userId &&
                b.TourId == model.TourId &&
                b.Status == "Paid");

            if (!hasPaidBooking)
            {
                ModelState.AddModelError("",
                    "Bạn cần đặt và thanh toán tour trước khi đánh giá.");

                return View(model);
            }

            Review review = new Review
            {
                UserId = userId,
                TourId = model.TourId,
                Rating = model.Rating,
                Comment = model.Comment,
                CreatedAt = DateTime.Now
            };

            db.Reviews.Add(review);
            db.SaveChanges();

            return RedirectToAction("Details", new { id = model.TourId });
        }
    }
}
    