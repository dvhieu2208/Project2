using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project2.Models;

namespace Project2.ViewComponents
{
    public class _4ProductMinViewComponent:ViewComponent
    {
        public readonly OnlineShopContext _context;
        public _4ProductMinViewComponent(OnlineShopContext context) => _context = context;
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var product = await _context.Products.AsNoTracking().OrderBy(a => a.UnitPrice).Take(4).ToListAsync();
            return View(product);
        }
    }
}
