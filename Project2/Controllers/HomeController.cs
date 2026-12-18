using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project2.Models;
using System.Diagnostics;

namespace Project2.Controllers
{
    public class HomeController : Controller
    {
        public readonly OnlineShopContext _context;
        public HomeController(OnlineShopContext context) => _context = context;
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        [HttpGet]
        public async Task<IActionResult> SearchAjax(string keyword)
        {
            keyword = (keyword ?? string.Empty).Trim();

            var query = _context.Products.AsNoTracking().AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(p => p.Name.Contains(keyword));
            }

            var results = await query.ToListAsync();
            return PartialView("_ProductSearchList", results);
        }
        [HttpGet]
        public ActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SignUp(Customer model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            bool exists = _context.Customers.Any(c => c.Email == model.Email);
            if (exists)
            {
                ModelState.AddModelError("Email", "Email đã tồn tại.");
                return View(model);
            }

            var customer = new Customer
            {
                Fullname = model.Fullname,
                Email = model.Email,
                Password = model.Password 
            };

            _context.Customers.Add(customer);
            _context.SaveChanges();

            TempData["Success"] = "Đăng ký thành công!";
            return RedirectToAction("Index", "Home");
        }
    }
}
