using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLBaiViet.Data;
using QLBaiViet.Models;

namespace QLBaiViet.Controllers
{
    public class ArticlesController : Controller
    {

        private readonly AppDbContext _context;
        public ArticlesController(AppDbContext context)
        {

            _context = context;
        }

        // Hiển thị danh sách bài viết
        public IActionResult Manage()
        {
            var username = HttpContext.Session.GetString("username");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            if (user == null)
            {
                return NotFound("Người dùng không tồn tại.");
            }

            // Lọc bài viết theo UserId của người dùng hiện tại và bao gồm thông tin User
            var articles = _context.Articles
                .Where(a => a.UserId == user.Id)
                .Include(a => a.User)
                .OrderByDescending(a => a.SubmissionDate)
                .ToList();

            return View(articles);
        }

        //xoa bai viet
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var article = _context.Articles.Find(id);
            if (article != null && (article.Status == "Pending" || article.Status == "Rejected"))
            {
                _context.Articles.Remove(article);
                _context.SaveChanges();
            }
            return RedirectToAction("Manage");
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Thêm bài viết (POST)
        [HttpPost]
        public IActionResult Create(Article article)
        {
            if (ModelState.IsValid)
            {
                var username = HttpContext.Session.GetString("username");
                if (string.IsNullOrEmpty(username))
                {
                    return BadRequest("Session không tồn tại hoặc đã hết hạn.");
                }
                var user = _context.Users.FirstOrDefault(u => u.Username == username);
                if (user == null)
                {
                    return NotFound("Người dùng không tồn tại.");
                }
                article.UserId = user.Id;
                article.SubmissionDate = DateTime.Now;
                article.Status = "Pending";

                _context.Articles.Add(article);
                _context.SaveChanges();

                // Chuyển hướng về trang quản lý bài viết
                return RedirectToAction("Manage");
            }
            return View(article);
        }

        // Sửa bài viết (GET)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var article = _context.Articles.Find(id);
            if (article == null || article.Status != "Pending")
            {
                return NotFound();
            }
            return View(article);
        }



        //cap nhat bai viet
        [HttpPost]
        public IActionResult Edit(Article article)
        {
            if (ModelState.IsValid)
            {
                var existingArticle = _context.Articles.Find(article.Id);
                if (existingArticle != null && existingArticle.Status == "Pending")
                {
                    existingArticle.Title = article.Title;
                    existingArticle.Summary = article.Summary;
                    existingArticle.Content = article.Content;
                    existingArticle.Topic = article.Topic;
                    _context.SaveChanges();
                }
                return RedirectToAction("Manage");
            }
            return View(article);
        }

        // Xem chi tiết bài viết
        public IActionResult Details(int id)
        {
            var article = _context.Articles
                .Include(a => a.User)
                .FirstOrDefault(a => a.Id == id);
            return View(article);
        }
        // Xem danh sách bài viết đã duyệt
        public IActionResult Index()
        {
            var articles = _context.Articles
                .Where(a => a.Status == "Approved")
                .Include(a => a.User)
                .OrderByDescending(a => a.SubmissionDate)
                .ToList();

            return View(articles);
        }

    }
}