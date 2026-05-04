using BeginnerECommerce.Models;
using BeginnerECommerce.Services;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace BeginnerECommerce.Controllers;

public class CartController(
    StoreService storeService,
    IOptions<PaymentSettings> paymentSettings,
    IHttpClientFactory httpClientFactory) : Controller
{
    // Shows current cart items.
    public IActionResult Index()
    {
        var cart = storeService.GetCart();
        ViewBag.Suggestions = storeService.GetAiSuggestions(4);
        return View(cart);
    }

    [HttpPost]
    public IActionResult Remove(int productId)
    {
        storeService.RemoveFromCart(productId);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult UpdateQuantity(int productId, int quantity)
    {
        storeService.UpdateQuantity(productId, quantity);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Clear()
    {
        storeService.ClearCart();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult ApplyCoupon(string couponCode)
    {
        var isValid = storeService.ApplyCoupon(couponCode);
        TempData["CouponMessage"] = isValid ? "Coupon applied successfully." : "Invalid coupon code.";
        TempData["CouponSuccess"] = isValid;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Checkout()
    {
        // Do not allow checkout with empty cart.
        var cart = storeService.GetCart();
        if (cart.Items.Count == 0)
        {
            return RedirectToAction(nameof(Index));
        }

        ViewBag.TotalAmount = cart.GrandTotal;
        return View(new CheckoutViewModel { PaymentMethod = "COD" });
    }

    [HttpPost]
    public IActionResult Checkout(CheckoutViewModel checkout)
    {
        // Validate cart and form before creating order.
        var cart = storeService.GetCart();
        if (cart.Items.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Your cart is empty.");
        }

        if (checkout.PaymentMethod == "UPI" && string.IsNullOrWhiteSpace(checkout.UpiId))
        {
            ModelState.AddModelError(nameof(checkout.UpiId), "UPI ID is required for UPI payment.");
        }

        if (checkout.PaymentMethod == "CARD")
        {
            if (string.IsNullOrWhiteSpace(checkout.CardHolderName))
            {
                ModelState.AddModelError(nameof(checkout.CardHolderName), "Card holder name is required.");
            }

            if (string.IsNullOrWhiteSpace(checkout.CardNumber))
            {
                ModelState.AddModelError(nameof(checkout.CardNumber), "Card number is required.");
            }

            if (string.IsNullOrWhiteSpace(checkout.Expiry))
            {
                ModelState.AddModelError(nameof(checkout.Expiry), "Card expiry is required.");
            }

            if (string.IsNullOrWhiteSpace(checkout.Cvv))
            {
                ModelState.AddModelError(nameof(checkout.Cvv), "CVV is required.");
            }
        }

        if (checkout.PaymentMethod == "RAZORPAY" && string.IsNullOrWhiteSpace(checkout.PaymentId))
        {
            ModelState.AddModelError(nameof(checkout.PaymentId), "Please complete Razorpay payment first.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.TotalAmount = cart.GrandTotal;
            return View(checkout);
        }

        var order = storeService.CreateOrder(checkout);
        // Send order number to confirmation page.
        return RedirectToAction(nameof(Confirmation), new { orderNumber = order.OrderNumber });
    }

    [HttpGet]
    public IActionResult Confirmation(int orderNumber)
    {
        ViewBag.OrderNumber = orderNumber;
        return View();
    }

    [HttpGet]
    public IActionResult Orders()
    {
        var orders = storeService.GetOrders();
        return View(orders);
    }

    [HttpPost]
    public async Task<IActionResult> CreateRazorpayOrder([FromBody] RazorpayOrderRequest request)
    {
        var keyId = paymentSettings.Value.RazorpayKeyId;
        var keySecret = paymentSettings.Value.RazorpayKeySecret;
        if (string.IsNullOrWhiteSpace(keyId) || string.IsNullOrWhiteSpace(keySecret) || keyId.Contains("your_key"))
        {
            return BadRequest(new { message = "Razorpay keys are not configured in appsettings.json." });
        }

        var amountInPaise = (int)Math.Round(request.Amount * 100);
        var payload = JsonSerializer.Serialize(new { amount = amountInPaise, currency = "INR", receipt = $"vk_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}" });
        var client = httpClientFactory.CreateClient();
        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{keyId}:{keySecret}"));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);

        var response = await client.PostAsync(
            "https://api.razorpay.com/v1/orders",
            new StringContent(payload, Encoding.UTF8, "application/json"));

        if (!response.IsSuccessStatusCode)
        {
            return BadRequest(new { message = "Unable to create Razorpay order. Check API keys." });
        }

        var resultJson = await response.Content.ReadAsStringAsync();
        using var jsonDoc = JsonDocument.Parse(resultJson);
        var orderId = jsonDoc.RootElement.GetProperty("id").GetString();

        return Json(new { key = keyId, amount = amountInPaise, currency = "INR", orderId });
    }

    public class RazorpayOrderRequest
    {
        public decimal Amount { get; set; }
    }
}
