using Microsoft.AspNetCore.Mvc;
using QLBaiViet.Data;
using QLBaiViet.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace QLBaiViet.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        //Dang nhap
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                HttpContext.Session.SetString("userId", user.Id.ToString());
                HttpContext.Session.SetString("username", user.Username);
                HttpContext.Session.SetString("role", user.Role ?? "");


                if (user.Role == "Admin")
                {
                    return RedirectToAction("ManageArticles", "Admin");
                }
                else
                {
                    return RedirectToAction("Manage", "Articles");
                }
            }

            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng!";
            return View();
        }

        // Dang ki
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string username, string password, string confirmPassword, string fullname, string email, DateTime dateOfBirth)
        {
            if (password != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu nhập lại không khớp!";
                return View();
            }

            var exist = _context.Users.FirstOrDefault(u => u.Username == username);
            if (exist != null)
            {
                ViewBag.Error = "Tên đăng nhập đã tồn tại!";
                return View();
            }

            var user = new User
            {
                Username = username,
                Password = password,
                FullName = fullname,
                Email = email,
                DateOfBirth = dateOfBirth,
                Role = "Author"
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            ViewBag.Success = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }



        // ======================= Kiểm tra kết nối DB ========================
        public IActionResult TestConnection()
        {
            var users = _context.Users.ToList();
            return Json(users);
        }
    }
}
