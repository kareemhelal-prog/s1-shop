using Microsoft.AspNetCore.Mvc;
using Shop.Models;

namespace Shop.Controllers;

public class ProductsController : Controller
{
    private static List<Product> products = new()
    {
        new Product { Id = 1, Name = "Laptop", Price = 25000m, Category = "Electronics", Description = "لابتوب 14 بوصة" },
        new Product { Id = 2, Name = "Headphones", Price = 1500m, Category = "Audio", Description = "هيدفون بلوتوث" },
        new Product { Id = 3, Name = "Keyboard", Price = 900m, Category = "Accessories", Description = "كيبورد ميكانيكال" },
        new Product { Id = 4, Name = "Mouse", Price = 600m, Category = "Accessories", Description = "ماوس لاسلكي" },
        new Product { Id = 5, Name = "Monitor", Price = 8000m, Category = "Electronics", Description = "شاشة 27 بوصة" },
    };

    public IActionResult Index(string? search, string? category)
    {
        var result = products.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
            result = result.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(category))
            result = result.Where(p => p.Category == category);

        ViewBag.Categories = products.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();

        return View(result.ToList());
    }

    public IActionResult Details(int id)
    {
        var p = products.FirstOrDefault(x => x.Id == id);
        if (p == null) return NotFound();
        return View(p);
    }
}