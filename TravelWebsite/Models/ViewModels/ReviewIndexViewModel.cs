using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TravelWebsite.Models.ViewModels
{
    public class ReviewIndexViewModel
    {
        public int TourId { get; set; }

        public string TourName { get; set; }

        public int ReviewCount { get; set; }

        public double AverageRating { get; set; }
        public string CategoryName { get; set; }
    }
}