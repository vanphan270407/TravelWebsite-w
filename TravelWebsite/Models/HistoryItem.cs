using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TravelWebsite.Models
{
    public class HistoryItem
    {
        public string Type { get; set; }             // Tour / Khách sạn / Máy bay / Xe khách
        public string ControllerName { get; set; }   // dùng để tạo nút "Xem" (Bookings, HotelBookings...)
        public int Id { get; set; }                  // mã đơn
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Description { get; set; }      // tên tour / khách sạn / hành trình
        public DateTime BookingDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }
}