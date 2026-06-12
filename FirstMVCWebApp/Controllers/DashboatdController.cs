using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FirstMVCWebApp.Data;
using FirstMVCWebApp.Dto;
using Microsoft.EntityFrameworkCore;

namespace FirstMVCWebApp.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _context.Products
                .Select(x => new ProductDto
                {
                    Id = x.Id,
                    ProductName = x.ProductName,
                    Description = x.Description,
                    Price = x.Price,
                    Color = x.Color
                }).ToListAsync();

            return View(list);
        }

        public IActionResult ProductForm()
        {
            return View(new ProductDto());
        }

        [HttpPost]
        public async Task<IActionResult> ProductForm(ProductDto dto)
        {
            var product = new Models.Product
            {
                ProductName = dto.ProductName,
                Description = dto.Description,
                Price = dto.Price,
                Color = dto.Color
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var p = await _context.Products.FindAsync(id);

            var dto = new ProductDto
            {
                Id = p.Id,
                ProductName = p.ProductName,
                Description = p.Description,
                Price = p.Price,
                Color = p.Color
            };

            return View("ProductForm", dto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ProductDto dto)
        {
            var p = await _context.Products.FindAsync(dto.Id);

            p.ProductName = dto.ProductName;
            p.Description = dto.Description;
            p.Price = dto.Price;
            p.Color = dto.Color;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _context.Products.FindAsync(id);

            _context.Products.Remove(p);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}