using System.Threading.Tasks;
using FirstExamSimulation.Contexts;
using FirstExamSimulation.Models;
using FirstExamSimulation.ViewModels.ProductViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FirstExamSimulation.Areas.Admin.Controllers;

[Area("Area")]
public class ProductController(AppDbContext _context, IWebHostEnvironment _environment) : Controller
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

    public async Task<IActionResult> Create()
    {
        await SendCathegoryWithViewBag();

        return View();
    }

    private async Task SendCathegoryWithViewBag()
    {
        var categories = await _context.Categories.Select(c => new SelectListItem() { Text=c.Name, Value = c.Id.ToString() }).ToListAsync();

        ViewBag.Categories = categories;
    }

    [HttpPost]
    public async IActionResult Create(ProductCreateVM vm)
    {

        await SendCathegoryWithViewBag();

        if(!ModelState.IsValid)
        {
            return View(vm);
        }

        var isExistCategory = await _context.Categories.AnyAsync(x => x.Id == vm.CategoryId);

        if(!isExistCategory)
        {
            ModelState.AddModelError("CategoryId", "This category is not found");
            return View(vm);
        }

        if (vm.Image.Length > 2 * 1024 * 1024)
        {
            ModelState.AddModelError("Image", "Image maximus 2 mb");
            return View(vm);

        }

        if (!vm.Image.ContentType.Contains("image"))
        {
            ModelState.AddModelError("Image", "You can only upload an image file");
            return View(vm);

        }

        string uniqueFileName = Guid.NewGuid().ToString() + vm.Image.FileName;
        string folderPath = Path.Combine(_environment.WebRootPath, "assets", "images");

        string path = Path.Combine(folderPath, uniqueFileName);


        using FileStream stream = new(path, FileMode.Create);

        await vm.Image.CopyToAsync(stream);

        Product product = new()
        {
            Title = vm.Title,
            Description = vm.Description,
            Rating = vm.Rating,
            Price = vm.Price,
            CategoryId = vm.CategoryId,
            ImagePath = uniqueFileName,
        };
         
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
