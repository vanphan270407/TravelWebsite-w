using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TravelWebsite.Models;

namespace TravelWebsite.Models
{
    public class UserRepository
    {
        private TravelWebsiteEntities db = new TravelWebsiteEntities();

        // Hàm Login
        public User Login(string email, string password)
        {
            return db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
        }

        //đăng ký
        public bool Register(User newUser)
        {
            try
            {
                db.Users.Add(newUser);
                db.SaveChanges();
                return true; // Lưu thành công
            }
            catch
            {
                return false; // Lỗi (ví dụ trùng email)
            }
        }
    }
}