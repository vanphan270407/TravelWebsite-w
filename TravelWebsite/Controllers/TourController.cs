using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelWebsite.Models;
using System.Data.Entity; //Lấy dữ liệu từ data

namespace TravelWebsite.Controllers
{
    public class TourController : Controller
    {
        TravelWebsiteEntities database = new TravelWebsiteEntities();
        //Dữ liệu giả, nào làm sửa lại

        // GET: Tour
        public ActionResult Index()
        {
            var tourMienBac = database.Tours.Where(t => t.CategoryId >= 1 && t.CategoryId <= 3).Take(3).ToList(); //Viết lại  lấy data
            var tourMienTrung = database.Tours.Where(t => t.CategoryId >= 4 && t.CategoryId <= 6).Take(3).ToList();//Viết lại lấy data
            var tourMienNam = database.Tours.Where(t => t.CategoryId >= 7 && t.CategoryId <= 9).Take(3).ToList();//Viết lại lấy data
            ViewBag.MienBac = tourMienBac;
            ViewBag.MienTrung = tourMienTrung;
            ViewBag.MienNam = tourMienNam;
            ViewBag.RegionName = "VIỆT NAM";
            return View();
        }
        public ActionResult Region(string region,
            string tuKhoa,
            decimal? minPrice,
            decimal? maxPrice,
            int? diemDen,
            int? soNgay,
            int page = 1
            )
        {
            //Lọc miền các tour
            var DanhsachTour = database.Tours.Include(t => t.TourImages).AsQueryable();
            if (region=="MienBac")
            {
                DanhsachTour = DanhsachTour.Where(t => t.CategoryId >= 1 && t.CategoryId <= 3);
                ViewBag.RegionName = "MIỀN BẮC";
                ViewBag.Region = "MienBac";
            }  
            else if(region=="MienTrung")
            {
                DanhsachTour = DanhsachTour.Where(t => t.CategoryId >= 4 && t.CategoryId <= 6);
                ViewBag.RegionName = "MIỀN TRUNG";
                ViewBag.Region = "MienTrung";
            }
            else if (region == "MienNam")
            {
                DanhsachTour = DanhsachTour.Where(t => t.CategoryId >= 7 && t.CategoryId <= 9);
                ViewBag.RegionName = "MIỀN NAM";
                ViewBag.Region = "MienNam";
            }
            //1.Lọc theo vùng núi/ biển/ đồng bằng
            if (diemDen.HasValue)
            {
                DanhsachTour = DanhsachTour.Where(t => t.CategoryId == diemDen.Value);

            }
  
            //2.Lọc theo từ khoá
            if(!string.IsNullOrEmpty(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();
                DanhsachTour = DanhsachTour.Where(t => t.TourName.ToLower().Contains(tuKhoa)); // nào chạy data bỏ tolower
                ViewBag.Tukhoa = tuKhoa;
            }  
            //3.Lọc theo giá
            if(minPrice.HasValue)
            {
                DanhsachTour = DanhsachTour.Where(t => t.Price >= minPrice.Value);
                ViewBag.MinPrice = minPrice;
            }  
            if(maxPrice.HasValue)
            {
                DanhsachTour = DanhsachTour.Where(t => t.Price <= maxPrice.Value);
                ViewBag.MaxPrice = maxPrice;
            }
            // 4. Lọc theo số ngày
            if (soNgay.HasValue)
            {
                DanhsachTour = DanhsachTour.Where(t => t.DurationDays == soNgay.Value);
                ViewBag.SoNgay = soNgay;
            }
            //Phân trang
            int pageSize = 6;
            DanhsachTour = DanhsachTour.OrderBy(t => t.TourName);
            int totalItems = DanhsachTour.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            if (page < 1) page = 1;
            if (totalPages > 0 && page > totalPages) page = totalPages;

            // Cắt lấy đúng số tour của trang hiện tại
            var ketQuaPhanTrang = DanhsachTour.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            // Lưu ra ViewBag để dùng ở View
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(ketQuaPhanTrang);
        }
        public ActionResult Details(int id)
        {
            var tours = database.Tours.Include("TourImages").FirstOrDefault(t => t.TourId == id);
            if (tours == null)
            {
                return HttpNotFound();
            }
            return View(tours);
        }
    }
}