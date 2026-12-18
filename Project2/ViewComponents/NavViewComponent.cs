using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project2.Models;

namespace Project2.ViewComponents
{
    public class NavViewComponent:ViewComponent
    {
        public readonly OnlineShopContext _context;
        public NavViewComponent(OnlineShopContext context) => _context = context;
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var item = await _context.NavItems.ToListAsync();
            return View(item);
        }
    }
}
