using Microsoft.AspNetCore.Mvc;
using MySqlDemo.DTOs;
using MySqlDemo.Services.Interfaces;

namespace MySqlDemo.Controllers;

public class ProductController : Controller
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    // GET: Product
    public async Task<IActionResult> Index(string searchTerm, string category)
    {
        var products = await _productService.GetAllProductsAsync();
        var allProducts = products.Select(p => new MySqlDemo.Models.Product
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            Category = p.Category,
            ImageUrl = p.ImageUrl,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        }).ToList();

        // Get all categories for filter dropdown
        ViewBag.Categories = allProducts.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();
        ViewBag.SearchTerm = searchTerm;
        ViewBag.SelectedCategory = category;

        // Apply filters
        if (!string.IsNullOrEmpty(searchTerm))
        {
            allProducts = allProducts.Where(p => 
                p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                p.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                p.Category.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        if (!string.IsNullOrEmpty(category))
        {
            allProducts = allProducts.Where(p => p.Category == category).ToList();
        }

        return View(allProducts);
    }

    // GET: Product/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var productDto = await _productService.GetProductByIdAsync(id);
        if (productDto == null)
        {
            return NotFound();
        }

        var product = new MySqlDemo.Models.Product
        {
            Id = productDto.Id,
            Name = productDto.Name,
            Description = productDto.Description,
            Price = productDto.Price,
            Stock = productDto.Stock,
            Category = productDto.Category,
            ImageUrl = productDto.ImageUrl,
            CreatedAt = productDto.CreatedAt,
            UpdatedAt = productDto.UpdatedAt
        };

        return View(product);
    }

    // GET: Product/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Product/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductCreateDto dto)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _productService.CreateProductAsync(dto);
                TempData["Success"] = "Product created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error creating product: {ex.Message}";
            }
        }
        return View(dto);
    }

    // GET: Product/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var productDto = await _productService.GetProductByIdAsync(id);
        if (productDto == null)
        {
            return NotFound();
        }

        var product = new MySqlDemo.Models.Product
        {
            Id = productDto.Id,
            Name = productDto.Name,
            Description = productDto.Description,
            Price = productDto.Price,
            Stock = productDto.Stock,
            Category = productDto.Category,
            ImageUrl = productDto.ImageUrl,
            CreatedAt = productDto.CreatedAt,
            UpdatedAt = productDto.UpdatedAt
        };

        return View(product);
    }

    // POST: Product/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MySqlDemo.Models.Product product)
    {
        if (id != product.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var updateDto = new ProductUpdateDto
                {
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    Stock = product.Stock,
                    Category = product.Category,
                    ImageUrl = product.ImageUrl
                };

                await _productService.UpdateProductAsync(id, updateDto);
                TempData["Success"] = "Product updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating product: {ex.Message}";
            }
        }
        return View(product);
    }

    // POST: Product/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var result = await _productService.DeleteProductAsync(id);
            if (result)
            {
                TempData["Success"] = "Product deleted successfully!";
            }
            else
            {
                TempData["Error"] = "Product not found!";
            }
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Error deleting product: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }
}
