using BeginnerECommerce.Services;
using Microsoft.AspNetCore.Mvc;

namespace BeginnerECommerce.Controllers;

public class ProductsController(StoreService storeService) : Controller
{
    // Shows all products.
    public IActionResult Index(string? search, string? category, string? sort)
    {
        var products = storeService.GetProducts().AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            products = products.Where(product =>
                product.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                product.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            products = products.Where(product => product.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        products = sort switch
        {
            "price-low-high" => products.OrderBy(product => product.Price),
            "price-high-low" => products.OrderByDescending(product => product.Price),
            "rating" => products.OrderByDescending(product => product.Rating),
            _ => products.OrderBy(product => product.Id)
        };

        ViewBag.Search = search;
        ViewBag.Category = category;
        ViewBag.Sort = sort;
        ViewBag.Categories = storeService.GetProducts()
            .Select(product => product.Category)
            .Distinct()
            .OrderBy(categoryName => categoryName)
            .ToList();

        return View(products.ToList());
    }

    // Shows one product details page.
    public IActionResult Details(int id)
    {
        var product = storeService.GetProductById(id);
        if (product is null)
        {
            return NotFound();
        }

        ViewBag.SimilarProducts = storeService.GetProducts()
            .Where(item => item.Category == product.Category && item.Id != product.Id)
            .OrderByDescending(item => item.Rating)
            .Take(4)
            .ToList();

        return View(product);
    }

    [HttpPost]
    public IActionResult AddToCart(int productId)
    {
        // Add selected product to cart, then move user to cart page.
        storeService.AddToCart(productId);
        return RedirectToAction("Index", "Cart");
    }
}
