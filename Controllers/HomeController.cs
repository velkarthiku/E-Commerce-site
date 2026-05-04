using System.Diagnostics;
using BeginnerECommerce.Models;
using BeginnerECommerce.Services;
using Microsoft.AspNetCore.Mvc;

namespace BeginnerECommerce.Controllers;

public class HomeController(StoreService storeService) : Controller
{
    public IActionResult Index()
    {
        var allProducts = storeService.GetProducts();
        var featuredProducts = allProducts.OrderByDescending(product => product.Rating).Take(6).ToList();
        ViewBag.TotalProducts = allProducts.Count;
        ViewBag.TopCategories = allProducts
            .GroupBy(product => product.Category)
            .OrderByDescending(group => group.Count())
            .Take(4)
            .Select(group => group.Key)
            .ToList();

        return View(featuredProducts);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
