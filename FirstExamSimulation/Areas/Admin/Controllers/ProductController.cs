using System.Threading.Tasks;
using FirstExamSimulation.Contexts;
using FirstExamSimulation.ViewModels.ProductViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FirstExamSimulation.Areas.Admin.Controllers
{
    [Area("Area")]
    public class ProductController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.Select(product => new ProductGetVM()
            {
                Id = product.Id,
                Title = product.Title,
                Description = product.Description,
                CategoryName = product.Category.Name,
                ImagePath = product.ImagePath,
                Price = product.Price,
                Rating = product.Rating,
            }).ToListAsync();
            return View();
        }
    }
}
