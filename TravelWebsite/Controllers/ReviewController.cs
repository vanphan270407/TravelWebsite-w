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
                .Include(t => t.Reviews.Select(r => r.ReviewImages))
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
            // 1. Kiểm tra đăng nhập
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

            int userId = Convert.ToInt32(Session["UserId"]);
            var user = db.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null)
            {
                return HttpNotFound();
            }

            // Gán lại tên để hiển thị nếu có lỗi
            model.TourName = tour.TourName;
            model.CustomerName = user.FullName;

            // 2. Kiểm tra dữ liệu nhập (Validation)
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 3. Kiểm tra đã đánh giá chưa
            bool alreadyReviewed = db.Reviews.Any(r => r.UserId == userId && r.TourId == model.TourId);
            if (alreadyReviewed)
            {
                ModelState.AddModelError("", "Bạn đã đánh giá tour này rồi.");
                return View(model);
            }

            // 4. Kiểm tra đã thanh toán tour chưa
            bool hasPaidBooking = db.Bookings.Any(b => b.UserId == userId && b.TourId == model.TourId && b.Status == "Paid");
            if (!hasPaidBooking)
            {
                ModelState.AddModelError("", "Bạn cần đặt và thanh toán tour trước khi đánh giá.");
                return View(model);
            }

            // 5. Lưu Review vào Database trước (để lấy ReviewId)
            Review review = new Review
            {
                UserId = userId,
                TourId = model.TourId,
                Rating = model.Rating,
                Comment = model.Comment,
                CreatedAt = DateTime.Now
            };

            db.Reviews.Add(review);
            db.SaveChanges(); // Lưu để có ReviewId

            // 6. XỬ LÝ UPLOAD ẢNH (Nếu có)
            if (model.Images != null && model.Images.Length > 0)
            {
                int count = 0; // Giới hạn số lượng ảnh upload
                foreach (var file in model.Images)
                {
                    if (count >= 3) break; // Chỉ lấy tối đa 3 ảnh

                    if (file != null && file.ContentLength > 0)
                    {
                        // Tạo tên file duy nhất để tránh trùng lặp
                        string fileName = System.IO.Path.GetFileName(file.FileName);
                        string uniqueName = Guid.NewGuid().ToString() + "_" + fileName;

                        // Đường dẫn thư mục lưu ảnh
                        string folderPath = Server.MapPath("~/Content/Images/Reviews");
                        if (!System.IO.Directory.Exists(folderPath))
                        {
                            System.IO.Directory.CreateDirectory(folderPath);
                        }

                        string fullPath = System.IO.Path.Combine(folderPath, uniqueName);

                        // Lưu file vào ổ cứng
                        file.SaveAs(fullPath);

                        // Lưu đường dẫn vào Database (bảng ReviewImage)
                        var reviewImage = new ReviewImage
                        {
                            ReviewId = review.ReviewId,
                            ImagePath = "/Content/Images/Reviews/" + uniqueName
                        };
                        db.ReviewImages.Add(reviewImage);
                    }
                    count++;
                }
                db.SaveChanges(); // Lưu thông tin ảnh
            }

            // Chuyển hướng về trang chi tiết tour
            return RedirectToAction("Details", new { id = model.TourId });
        }
    }
}
    