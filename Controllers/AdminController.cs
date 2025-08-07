using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLBaiViet.Data;
using QLBaiViet.Models;


namespace QLBaiViet.Controllers
{

    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult ManageArticles()
        {
            var articles = _context.Articles
                .Include(a => a.User)
                .OrderBy(a => a.Status)
                .ThenByDescending(a => a.SubmissionDate)
                .ToList();

            return View(articles);
        }
        // Duyệt bài viết
        [HttpPost]
        public IActionResult ApproveArticle(int id)
        {
            var article = _context.Articles.Find(id);
            if (article == null)
            {
                TempData["Error"] = "Bài viết không tồn tại.";
                return RedirectToAction("ManageArticles");
            }

            article.Status = "Approved";
            _context.SaveChanges();

            TempData["Success"] = "Bài viết đã được duyệt.";
            return RedirectToAction("ManageArticles");
        }

        // Từ chối bài viết
        [HttpPost]
        public IActionResult RejectArticle(int id)
        {
            var article = _context.Articles.Find(id);
            if (article == null)
            {
                TempData["Error"] = "Bài viết không tồn tại.";
                return RedirectToAction("ManageArticles");
            }

            article.Status = "Rejected";
            _context.SaveChanges();

            TempData["Success"] = "Bài viết đã bị từ chối.";
            return RedirectToAction("ManageArticles");
        }
        public IActionResult Statistics()

        {
            var articlesByAuthor = _context.Articles

                .Include(a => a.User)
                .GroupBy(a => a.User!.FullName)
                .Select(g => new
                {
                    Author = string.IsNullOrEmpty(g.Key) ? "Không xác định" : g.Key,
                    ArticleCount = g.Count()
                })
                .ToList();
            var articlesByTopic = _context.Articles
                .GroupBy(a => a.Topic)
                .Select(g => new
                {
                    Topic = string.IsNullOrEmpty(g.Key) ? "Không xác định" : g.Key,
                    ArticleCount = g.Count()

                })

                .ToList();
            var articlesByStatus = _context.Articles
                .GroupBy(a => a.Status)
                .Select(g => new
                {
                    Status = g.Key!,
                    Count = g.Count()
                })
                .ToList();
            ViewBag.ArticlesByAuthor = articlesByAuthor;
            ViewBag.ArticlesByTopic = articlesByTopic;
            ViewBag.ArticlesByStatus = articlesByStatus;
            return View();
        }
    }


}