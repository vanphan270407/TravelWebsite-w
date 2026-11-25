using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using TravelWebsite.Models;

namespace TravelWebsite.Controllers
{
    public class CategoriesController : Controller
    {
        private TravelWebsiteEntities db = new TravelWebsiteEntities();

        public ActionResult Index()
        {
            return View(db.Categories.ToList());
        }

        public ActionResult Create()
        {
            LoadCreateInfo();
            return View();
        }

        [HttpPost]
        public ActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                db.Categories.Add(category);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            LoadCreateInfo();
            return View(category);
        }

        private void LoadCreateInfo()
        {
            ViewBag.Total = db.Categories.Count();
            ViewBag.Recent = db.Categories.OrderByDescending(c => c.CategoryId).Take(3).ToList();
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            Category category = db.Categories.Find(id);
            if (category == null) return HttpNotFound();
            ViewBag.OldName = category.Name;   // tên cũ để hiện ở ô "Tên hiện tại"
            return View(category);
        }

        [HttpPost]
        public ActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                db.Entry(category).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.OldName = db.Categories.AsNoTracking()
                .Where(c => c.CategoryId == category.CategoryId)
                .Select(c => c.Name).FirstOrDefault();
            return View(category);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            Category category = db.Categories.Find(id);
            if (category == null) return HttpNotFound();
            LoadDeleteInfo(category.CategoryId);
            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            Category category = db.Categories.Find(id);
            if (category == null) return RedirectToAction("Index");

            // Còn tour thì không cho xóa (tránh lỗi khóa ngoại)
            int tourCount = db.Tours.Count(t => t.CategoryId == id);
            if (tourCount > 0)
            {
                TempData["Error"] = "Không thể xóa \"" + category.Name + "\" vì còn " + tourCount + " tour thuộc danh mục này.";
                return RedirectToAction("Index");
            }

            db.Categories.Remove(category);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        private void LoadDeleteInfo(int id)
        {
            var tourIds = db.Tours.Where(t => t.CategoryId == id).Select(t => t.TourId);
            ViewBag.TourCount = tourIds.Count();
            ViewBag.BookingCount = db.Bookings.Count(b => tourIds.Contains(b.TourId));
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}