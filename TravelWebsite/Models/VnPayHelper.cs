using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace TravelWebsite.Models
{
    public class VnPayHelper
    {
        // Danh sách thông tin, tự động xếp theo thứ tự A-Z (VNPay bắt buộc xếp như vậy)
        private SortedDictionary<string, string> data = new SortedDictionary<string, string>(StringComparer.Ordinal);

        // Thêm một thông tin, ví dụ Add("vnp_Amount", "1000000")
        public void Add(string key, string value)
        {
            data[key] = value;
        }

        // Lấy lại một thông tin, ví dụ Get("vnp_ResponseCode")
        public string Get(string key)
        {
            if (data.ContainsKey(key)) return data[key];
            return "";
        }

        // Tạo link thanh toán: địa chỉ VNPay + thông tin + chữ ký
        public string CreatePaymentUrl(string vnpUrl, string hashSecret)
        {
            string query = BuildQuery();
            string signature = Sign(query, hashSecret);
            return vnpUrl + "?" + query + "&vnp_SecureHash=" + signature;
        }

        // Kiểm tra chữ ký VNPay gửi về. Đúng thì kết quả là thật, sai thì có người làm giả.
        public bool IsValidSignature(string receivedSignature, string hashSecret)
        {
            string mySignature = Sign(BuildQuery(), hashSecret);
            return string.Equals(mySignature, receivedSignature, StringComparison.InvariantCultureIgnoreCase);
        }

        // Ghép thông tin thành chuỗi: key=value&key=value
        private string BuildQuery()
        {
            var sb = new StringBuilder();
            foreach (var item in data)
            {
                if (!string.IsNullOrEmpty(item.Value))
                {
                    sb.Append(WebUtility.UrlEncode(item.Key) + "=" + WebUtility.UrlEncode(item.Value) + "&");
                }
            }
            if (sb.Length > 0) sb.Remove(sb.Length - 1, 1);   // bỏ dấu & ở cuối
            return sb.ToString();
        }

        // Tạo chữ ký bằng HMAC SHA512 với chuỗi bí mật (HashSecret)
        private string Sign(string text, string hashSecret)
        {
            var result = new StringBuilder();
            using (var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(hashSecret)))
            {
                byte[] bytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(text));
                foreach (byte b in bytes)
                {
                    result.Append(b.ToString("x2"));
                }
            }
            return result.ToString();
        }
    }
}