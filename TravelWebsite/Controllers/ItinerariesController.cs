using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using TravelWebsite.Models;

namespace TravelWebsite.Controllers
{
    public class ItinerariesController : Controller
    {
        private TravelWebsiteEntities db = new TravelWebsiteEntities();

        // ===== Các hàm lấy/ghi dữ liệu từ database =====

        private Tour LayTour(int id)
        {
            return db.Tours.Find(id);
        }

        private List<TourItinerary> LayDanhSach(int tourId)
        {
            return db.TourItineraries
                .Where(i => i.TourId == tourId)
                .OrderBy(i => i.DayNumber)
                .ToList();
        }

        private TourItinerary LayNgay(int id)
        {
            return db.TourItineraries.Find(id);
        }

        private void ThemNgay(TourItinerary item)
        {
            db.TourItineraries.Add(item);
            db.SaveChanges();
        }

        private void LuuThayDoi()
        {
            db.SaveChanges();
        }

        private void XoaNgay(TourItinerary item)
        {
            db.TourItineraries.Remove(item);
            db.SaveChanges();
        }

        // ===== Trang 1: danh sách tour để chọn =====
        public ActionResult Index()
        {
            List<Tour> tours = db.Tours
                .Include(t => t.Category)
                .OrderBy(t => t.TourId)
                .ToList();

            Dictionary<int, int> counts = db.TourItineraries
                .GroupBy(i => i.TourId)
                .ToDictionary(g => g.Key, g => g.Count());

            ViewBag.Counts = counts;
            return View(tours);
        }

        // ===== Trang 2: lịch trình của một tour (id = mã tour) =====
        public ActionResult Manage(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Tour tour = LayTour(id.Value);
            if (tour == null)
                return HttpNotFound();

            LoadManage(tour);
            return View(new TourItinerary { TourId = tour.TourId, DayNumber = NextDay(tour.TourId) });
        }

        // Thêm một ngày mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Manage(
            [Bind(Include = "TourId,DayNumber,Title,Description")] TourItinerary item,
            bool? sang, bool? trua, bool? toi)
        {
            Tour tour = LayTour(item.TourId);
            if (tour == null)
                return HttpNotFound();

            item.Title = (item.Title ?? "").Trim();
            KiemTra(item);

            if (ModelState.IsValid)
            {
                item.Meals = GhepBuaAn(sang == true, trua == true, toi == true);
                ThemNgay(item);
                return RedirectToAction("Manage", new { id = item.TourId });
            }

            LoadManage(tour);
            return View(item);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            TourItinerary item = LayNgay(id.Value);
            if (item == null)
                return HttpNotFound();

            Tour tour = LayTour(item.TourId);
            if (tour == null)
                return HttpNotFound();

            ViewBag.TourName = tour.TourName;
            ViewBag.DanhSachNgay = LayDanhSach(item.TourId);
            TachBuaAn(item.Meals);

            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(
            [Bind(Include = "ItineraryId,DayNumber,Title,Description")] TourItinerary item,
            bool? sang, bool? trua, bool? toi)
        {
            TourItinerary old = LayNgay(item.ItineraryId);
            if (old == null)
                return HttpNotFound();

            item.TourId = old.TourId;
            item.Title = (item.Title ?? "").Trim();

            KiemTra(item);

            if (ModelState.IsValid)
            {
                old.DayNumber = item.DayNumber;
                old.Title = item.Title;
                old.Description = item.Description;
                old.Meals = GhepBuaAn(sang == true, trua == true, toi == true);

                LuuThayDoi();
                return RedirectToAction("Manage", new { id = old.TourId });
            }

            Tour tour = LayTour(old.TourId);
            ViewBag.TourName = tour.TourName;
            ViewBag.DanhSachNgay = LayDanhSach(old.TourId);

            ViewBag.Sang = sang == true;
            ViewBag.Trua = trua == true;
            ViewBag.Toi = toi == true;

            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            TourItinerary item = LayNgay(id);
            if (item == null)
                return RedirectToAction("Index");

            int tourId = item.TourId;
            XoaNgay(item);
            return RedirectToAction("Manage", new { id = tourId });
        }

        // ===== Hàm phụ =====

        private void LoadManage(Tour tour)
        {
            ViewBag.Tour = tour;
            ViewBag.Items = LayDanhSach(tour.TourId);
        }

        private int NextDay(int tourId)
        {
            var days = LayDanhSach(tourId).Select(i => i.DayNumber).ToList();
            return days.Count == 0 ? 1 : days.Max() + 1;
        }

        private void KiemTra(TourItinerary item)
        {
            if (item.DayNumber < 1)
                ModelState.AddModelError("DayNumber", "Số ngày phải từ 1 trở lên.");

            if (string.IsNullOrWhiteSpace(item.Title))
                ModelState.AddModelError("Title", "Vui lòng nhập tiêu đề.");
            else if (item.Title.Length > 200)
                ModelState.AddModelError("Title", "Tiêu đề tối đa 200 ký tự.");

            bool trung = LayDanhSach(item.TourId)
                .Any(i => i.DayNumber == item.DayNumber && i.ItineraryId != item.ItineraryId);
            if (trung)
                ModelState.AddModelError("DayNumber", "Ngày " + item.DayNumber + " đã có trong lịch trình này.");
        }

        // Ghép ba ô tích thành chuỗi: "Ăn sáng, trưa, tối"
        private static string GhepBuaAn(bool sang, bool trua, bool toi)
        {
            var parts = new List<string>();
            if (sang) parts.Add("sáng");
            if (trua) parts.Add("trưa");
            if (toi) parts.Add("tối");
            return parts.Count == 0 ? null : "Ăn " + string.Join(", ", parts);
        }

        // Tách chuỗi bữa ăn để tích sẵn các ô khi mở trang Sửa
        private void TachBuaAn(string meals)
        {
            meals = meals ?? "";
            ViewBag.Sang = meals.Contains("sáng");
            ViewBag.Trua = meals.Contains("trưa");
            ViewBag.Toi = meals.Contains("tối");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}