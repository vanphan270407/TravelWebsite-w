using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelWebsite.Models;

namespace TravelWebsite.Controllers
{
    public class PaymentController : Controller
    {
        // GET: Payment
        TravelWebsiteEntities db = new TravelWebsiteEntities();
        // nút thanh toán  
        [HttpPost]
        public ActionResult Pay(string orderType, int orderId)
        {
            return RedirectToAction("Checkout", new { orderType = orderType, orderId = orderId });
        }
        // phương thức thanh toán 
        public ActionResult Checkout(string orderType, int orderId)
        {
            decimal amount = GetAmountIfPending(orderType, orderId);
            if (amount <= 0)
            {
                return Content("Đơn này không thể thanh toán (đã thanh toán rồi hoặc không tồn tại).");
            }

            ViewBag.OrderType = orderType;
            ViewBag.OrderId = orderId;
            ViewBag.Amount = amount;
            ViewBag.OrderName = GetOrderName(orderType);
            ViewBag.ControllerName = GetControllerName(orderType);
            return View();
        }
        // xác định thanh toán 
        [HttpPost]
        public ActionResult Confirm(string orderType, int orderId, string method)
        {
            decimal amount = GetAmountIfPending(orderType, orderId);
            if (amount <= 0)
            {
                return Content("Đơn này không thể thanh toán (đã thanh toán rồi hoặc không tồn tại).");
            }

            // Lưu giao dịch (thanh toán thử nên coi như thành công luôn)
            var tran = new PaymentTransaction();
            tran.OrderType = orderType;
            tran.OrderId = orderId;
            tran.Amount = amount;
            tran.Status = "Success";
            tran.ResponseCode = "00";
            tran.BankCode = method;                                           // lưu phương thức đã chọn
            tran.VnpTransactionNo = "TT" + DateTime.Now.ToString("yyyyMMddHHmmss");   // mã giao dịch tự tạo
            tran.CreatedAt = DateTime.Now;
            tran.PaidAt = DateTime.Now;
            // tran.UserId = Session["UserId"] as int?;   // bỏ dấu // ở đầu dòng này nếu bà đã nối bảng User với PaymentTransaction
            db.PaymentTransactions.Add(tran);

            // Đổi trạng thái đơn thành "Paid"
            MarkOrderPaid(orderType, orderId);

            db.SaveChanges();

            return RedirectToAction("Result", new { id = tran.TransactionId });

        }
        // kết quả 
        public ActionResult Result(int id)
        {
            var tran = db.PaymentTransactions.Find(id);

            if (tran != null && tran.Status == "Success")
            {
                ViewBag.Success = true;
                ViewBag.Message = "Thanh toán thành công!";
            }
            else
            {
                ViewBag.Success = false;
                ViewBag.Message = "Không tìm thấy giao dịch.";
            }
            ViewBag.Tran = tran;
            return View();
        }
        // thanh toán tổng 
        [HttpPost]
        public ActionResult CheckoutMany(string[] orders)
        {
            var items = new List<HistoryItem>();   // các đơn hợp lệ để hiện ra
            var keys = new List<string>();         // "Loại:Mã" của các đơn hợp lệ
            decimal total = 0;
            int skipped = 0;                        // số đơn bị bỏ qua (đã thanh toán rồi)

            if (orders != null)
            {
                foreach (string key in orders)
                {
                    string orderType;
                    int orderId;
                    if (!ParseKey(key, out orderType, out orderId)) continue;

                    decimal amount = GetAmountIfPending(orderType, orderId);
                    if (amount <= 0)
                    {
                        skipped++;
                        continue;
                    }

                    var item = new HistoryItem();
                    item.Type = GetTypeLabel(orderType);
                    item.Id = orderId;
                    item.TotalAmount = amount;
                    items.Add(item);

                    keys.Add(orderType + ":" + orderId);
                    total += amount;
                }
            }

            if (items.Count == 0)
            {
                return Content("Không có đơn nào cần thanh toán (các đơn đã chọn đã thanh toán rồi).");
            }

            ViewBag.Keys = keys;
            ViewBag.Total = total;
            ViewBag.Skipped = skipped;
            return View(items);
        }

        // Khách bấm "Xác nhận thanh toán tất cả"
        [HttpPost]
        public ActionResult ConfirmMany(string[] orders, string method)
        {
            var trans = new List<PaymentTransaction>();

            if (orders != null)
            {
                foreach (string key in orders)
                {
                    string orderType;
                    int orderId;
                    if (!ParseKey(key, out orderType, out orderId)) continue;

                    decimal amount = GetAmountIfPending(orderType, orderId);
                    if (amount <= 0) continue;

                    // Mỗi đơn lưu một giao dịch riêng
                    var tran = new PaymentTransaction();
                    tran.OrderType = orderType;
                    tran.OrderId = orderId;
                    tran.Amount = amount;
                    tran.Status = "Success";
                    tran.ResponseCode = "00";
                    tran.BankCode = method;
                    tran.VnpTransactionNo = "TT" + DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + (trans.Count + 1);
                    tran.CreatedAt = DateTime.Now;
                    tran.PaidAt = DateTime.Now;
                    db.PaymentTransactions.Add(tran);

                    MarkOrderPaid(orderType, orderId);   // đổi đơn thành Paid
                    trans.Add(tran);
                }
            }

            db.SaveChanges();

            string ids = string.Join(",", trans.Select(t => t.TransactionId));
            return RedirectToAction("ResultMany", new { ids = ids });
        }

        // Kết quả thanh toán nhiều đơn: /Payment/ResultMany?ids=5,6,7
        public ActionResult ResultMany(string ids)
        {
            var list = new List<PaymentTransaction>();

            if (!string.IsNullOrEmpty(ids))
            {
                foreach (string part in ids.Split(','))
                {
                    int id;
                    if (int.TryParse(part, out id))
                    {
                        var tran = db.PaymentTransactions.Find(id);
                        if (tran != null) list.Add(tran);
                    }
                }
            }
            return View(list);
        }
        private decimal GetAmountIfPending(string orderType, int orderId)
        {
            if (orderType == "Tour")
            {
                var order = db.Bookings.Find(orderId);
                if (order != null && order.Status == "Pending") return order.TotalAmount;
            }
            if (orderType == "Hotel")
            {
                var order = db.HotelBookings.Find(orderId);
                if (order != null && order.Status == "Pending") return order.TotalAmount;
            }
            if (orderType == "Flight")
            {
                var order = db.FlightBookings.Find(orderId);
                if (order != null && order.Status == "Pending") return order.TotalAmount;
            }
            if (orderType == "Bus")
            {
                var order = db.BusBookings.Find(orderId);
                if (order != null && order.Status == "Pending") return order.TotalAmount;
            }
            return 0;
        }

        // Đổi trạng thái đơn thành "Paid" (đã thanh toán)
        private void MarkOrderPaid(string orderType, int orderId)
        {
            if (orderType == "Tour") db.Bookings.Find(orderId).Status = "Paid";
            if (orderType == "Hotel") db.HotelBookings.Find(orderId).Status = "Paid";
            if (orderType == "Flight") db.FlightBookings.Find(orderId).Status = "Paid";
            if (orderType == "Bus") db.BusBookings.Find(orderId).Status = "Paid";
        }

        // Tên loại đơn để hiện trên trang
        private string GetOrderName(string orderType)
        {
            if (orderType == "Tour") return "tour";
            if (orderType == "Hotel") return "khách sạn";
            if (orderType == "Flight") return "vé máy bay";
            if (orderType == "Bus") return "xe khách";
            return orderType;
        }

        // Tên controller của trang chi tiết (để làm nút "Quay lại đơn")
        private string GetControllerName(string orderType)
        {
            if (orderType == "Hotel") return "HotelBookings";
            if (orderType == "Flight") return "FlightBookings";
            if (orderType == "Bus") return "BusBookings";
            return "Bookings";
        }

        // Tên loại đơn để hiện trong bảng (viết hoa chữ đầu)
        private string GetTypeLabel(string orderType)
        {
            if (orderType == "Tour") return "Tour";
            if (orderType == "Hotel") return "Khách sạn";
            if (orderType == "Flight") return "Máy bay";
            if (orderType == "Bus") return "Xe khách";
            return orderType;
        }

        // Tách "Hotel:4" thành loại đơn "Hotel" và mã đơn 4
        private bool ParseKey(string key, out string orderType, out int orderId)
        {
            orderType = "";
            orderId = 0;
            if (string.IsNullOrEmpty(key)) return false;

            string[] parts = key.Split(':');
            if (parts.Length != 2) return false;

            orderType = parts[0];
            return int.TryParse(parts[1], out orderId);
        }
    }

}

