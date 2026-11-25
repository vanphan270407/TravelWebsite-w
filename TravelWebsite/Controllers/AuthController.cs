using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TravelWebsite.Models;

namespace TravelWebsite.Controllers
{
    public class AuthController : Controller
    {
        private TravelWebsiteEntities db = new TravelWebsiteEntities();
        private UserRepository _userRepo = new UserRepository();
        // GET: Auth
        public ActionResult Index()
        {
            return View();
        }

        
       

        //  Hiển thị form Đăng nhập
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        //  Xử lý Đăng nhập
        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            // Tìm user trong UserRepo xem email và pass có khớp không
            var user = _userRepo.Login(email, password);

            if (user != null)
            {
                // Đăng nhập thành công -> Lưu Session
                Session["UserId"] = user.UserId;
                Session["UserName"] = user.FullName;
                Session["Role"] = user.Role;

                return RedirectToAction("Index", "Home"); // Về trang chủ
            }

            ViewBag.Error = "Email hoặc mật khẩu không đúng!";
            return View();
        }

        //  Đăng xuất
        public ActionResult Logout()
        {
            Session.Clear(); // Xóa Session
            return RedirectToAction("Index", "Home");
        }

        //hiệnr thị trang thông tin cá nhân
        public ActionResult ThongTinCaNhan()
        {
            // Kiểm tra xem đã đăng nhập chưa, nếu chưa thì đá về trang Login
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login");
            }
            int userId = Convert.ToInt32(Session["UserId"]);
            var user = db.Users.FirstOrDefault(u => u.UserId == userId);

            if (user == null)
            {
                return HttpNotFound();
            }
            return View(user); 
        }

        //ĐĂNG KÝ
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        //  Xử lý khi bấm nút Đăng ký
        [HttpPost]
        public ActionResult Register(string fullName, string email, string password)
        {
           
            var checkUser = _userRepo.Login(email, password); // Cách tạm, thực tế nên check riêng email
                                                              // Hoặc viết hàm riêng trong Repository: _userRepo.CheckEmailExists(email)

            // Tạo đối tượng User mới
            var newUser = new User
            {
                FullName = fullName,
                Email = email,
                Password = password, // Đồ án cơ bản có thể lưu thường, thực tế phải mã hóa (Hash)
                Role = "Customer"    // Mặc định là khách hàng
            };

            bool isSuccess = _userRepo.Register(newUser);

            if (isSuccess)
            {
                // Đăng ký xong, chuyển hướng sang trang Đăng nhập
                TempData["SuccessMsg"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToAction("Login");
            }
            else
            {
                ViewBag.Error = "Đã có lỗi xảy ra hoặc Email đã tồn tại!";
                return View();
            }
        }
    }
}