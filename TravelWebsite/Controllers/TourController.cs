using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelWebsite.Models;

namespace TravelWebsite.Controllers
{
    public class TourController : Controller
    {
        TravelWebsiteEntities database = new TravelWebsiteEntities();
        List<Tour> DStour = new List<Tour>()
    {
        new Tour { TourName = "Sapa", Price = 4000000, CategoryId = 1 },
        new Tour { TourName = "Hạ Long", Price = 4200000, CategoryId = 2 },
        new Tour { TourName = "Hà Nội", Price = 2500000, CategoryId = 3 },

        new Tour { TourName = "Bà Nà", Price = 3500000, CategoryId = 4 },
        new Tour { TourName = "Đà Nẵng", Price = 3000000, CategoryId = 5 },
        new Tour { TourName = "Huế", Price = 2800000, CategoryId = 6 },

        new Tour { TourName = "Đà Lạt", Price = 4000000, CategoryId = 7 },
        new Tour { TourName = "Phú Quốc", Price = 5000000, CategoryId = 8 },
        new Tour { TourName = "Miền Tây", Price = 1800000, CategoryId = 9 }
    };
        // GET: Tour
        public ActionResult Index()
        {
            var tourMienBac = DStour.Where(t => t.CategoryId >= 1 && t.CategoryId <= 3).Take(3).ToList();
            var tourMienTrung = DStour.Where(t => t.CategoryId >= 4 && t.CategoryId <= 6).Take(3).ToList();
            var tourMienNam = DStour.Where(t => t.CategoryId >= 7 && t.CategoryId <= 9).Take(3).ToList();
            ViewBag.MienBac = tourMienBac;
            ViewBag.MienTrung = tourMienTrung;
            ViewBag.MienNam = tourMienNam;

            return View();
        }
        public ActionResult Region(string region,
            string tuKhoa,
            decimal? GiaTour
            )
        {
            //Lọc miền các tour
            IEnumerable<Tour> DanhsachTour = DStour;
            if (region=="MienBac")
            {
                DanhsachTour = DStour.Where(t => t.CategoryId >= 1 && t.CategoryId <= 3).ToList();
                ViewBag.RegionName = "MIỀN BẮC";
            }  
            else if(region=="MienTrung")
            {
                DanhsachTour = DStour.Where(t => t.CategoryId >= 4 && t.CategoryId <= 6).ToList();
                ViewBag.RegionName = "MIỀN TRUNG";
            }
            else if (region == "MienNam")
            {
                DanhsachTour = DStour.Where(t => t.CategoryId >= 7 && t.CategoryId <= 9).ToList();
                ViewBag.RegionName = "MIỀN NAM";
            }
            //Lọc theo từ khoá
            if(!string.IsNullOrEmpty(tuKhoa))
            {

            }    

            return View("Region",DanhsachTour);
        }
        public ActionResult Details()
        {
            return View();
        }
    }
}