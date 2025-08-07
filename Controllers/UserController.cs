using Microsoft.AspNetCore.Mvc;
using QLBaiViet.Models;
using System.Linq;
using QLBaiViet.Data;

namespace QLBaiViet.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }


        public IActionResult Edit_User(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
            {
                TempData["Error"] = "Người dùng không tồn tại.";
                return RedirectToAction("Edit_User", new { id });
            }

            return View(user);
        }


        [HttpPost]
        public IActionResult Edit_User(User model)
        {
            if (ModelState.IsValid)
            {
                var user = _context.Users.Find(model.Id);
                if (user == null)
                {
                    TempData["Error"] = "Người dùng không tồn tại.";
                    return View(model);
                }
                user.FullName = model.FullName;
                user.Email = model.Email;
                user.Password = model.Password;
                user.DateOfBirth = model.DateOfBirth;
                TempData["SuccessMessage"] = "Người dùng đã được cập nhật thành công!";
                _context.Users.Update(user);
                _context.SaveChanges();

            }
            return View(model);
        }
    }
}