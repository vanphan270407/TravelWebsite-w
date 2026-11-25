using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TravelWebsite.Models.ViewModels
{
    public class ReviewDetailsViewModel
    {
        public int TourId { get; set; }

        public string TourName { get; set; }

        public double AverageRating { get; set; }

        public int ReviewCount { get; set; }

        public List<Review> Reviews { get; set; }
    }
}