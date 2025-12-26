using Microsoft.AspNetCore.Mvc;
using MySqlDemo.Services.Interfaces;

namespace MySqlDemo.Controllers;

public class HomeController : Controller
{
    private readonly IProductService _productService;

    public HomeController(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllProductsAsync();
        
        ViewBag.TotalProducts = products.Count;
        ViewBag.TotalCategories = products.Select(p => p.Category).Distinct().Count();
        ViewBag.TotalStock = products.Sum(p => p.Stock);
        
        return View();
    }
}
