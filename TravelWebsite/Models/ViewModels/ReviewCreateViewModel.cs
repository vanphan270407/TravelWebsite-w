using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TravelWebsite.Models.ViewModels
{
    public class ReviewCreateViewModel
    {
        public HttpPostedFileBase[] Images { get; set; }
        public int TourId { get; set; }

        public string TourName { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên khách hàng.")]
        public string CustomerName { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn số sao.")]
        [Range(1, 5, ErrorMessage = "Số sao phải từ 1 đến 5.")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung đánh giá.")]
        [StringLength(1000,
      MinimumLength = 5,
      ErrorMessage = "Nội dung phải từ 5 đến 1000 ký tự.")]
        public string Comment { get; set; }
    }
}