using System.Text.Json;
using BeginnerECommerce.Data;
using BeginnerECommerce.Models;
using Microsoft.EntityFrameworkCore;

namespace BeginnerECommerce.Services;

public class StoreService(AppDbContext db, IHttpContextAccessor contextAccessor)
{
    private const string CartSessionKey = "vk_cart";
    private const string CouponSessionKey = "vk_coupon";

    public List<Product> GetProducts()
    {
        return db.Products.OrderBy(product => product.Id).ToList();
    }

    public Product? GetProductById(int id)
    {
        return db.Products.FirstOrDefault(product => product.Id == id);
    }

    public CartViewModel GetCart()
    {
        var sessionItems = GetCartSessionItems();
        var items = sessionItems
            .Select(item =>
            {
                var product = GetProductById(item.ProductId);
                return product is null ? null : new CartItem { Product = product, Quantity = item.Quantity };
            })
            .Where(item => item is not null)
            .Select(item => item!)
            .ToList();

        var couponCode = contextAccessor.HttpContext?.Session.GetString(CouponSessionKey) ?? string.Empty;
        var subtotal = items.Sum(item => item.LineTotal);
        var discountAmount = CalculateDiscount(couponCode, subtotal);

        return new CartViewModel
        {
            Items = items,
            AppliedCouponCode = couponCode,
            DiscountAmount = discountAmount
        };
    }

    public void AddToCart(int productId)
    {
        var product = GetProductById(productId);
        if (product is null || !product.InStock || product.StockQuantity <= 0)
        {
            return;
        }

        var sessionItems = GetCartSessionItems();
        var existingItem = sessionItems.FirstOrDefault(item => item.ProductId == productId);

        if (existingItem is null)
        {
            sessionItems.Add(new CartSessionItem { ProductId = productId, Quantity = 1 });
        }
        else if (existingItem.Quantity < product.StockQuantity)
        {
            existingItem.Quantity += 1;
        }

        SaveCartSessionItems(sessionItems);
    }

    public void RemoveFromCart(int productId)
    {
        var sessionItems = GetCartSessionItems();
        var item = sessionItems.FirstOrDefault(cartItem => cartItem.ProductId == productId);
        if (item is not null)
        {
            sessionItems.Remove(item);
            SaveCartSessionItems(sessionItems);
        }
    }

    public void ClearCart()
    {
        contextAccessor.HttpContext?.Session.Remove(CartSessionKey);
        contextAccessor.HttpContext?.Session.Remove(CouponSessionKey);
    }

    public void UpdateQuantity(int productId, int quantity)
    {
        var sessionItems = GetCartSessionItems();
        var item = sessionItems.FirstOrDefault(cartItem => cartItem.ProductId == productId);
        if (item is null)
        {
            return;
        }

        if (quantity <= 0)
        {
            sessionItems.Remove(item);
            SaveCartSessionItems(sessionItems);
            return;
        }

        var product = GetProductById(productId);
        if (product is null)
        {
            return;
        }

        item.Quantity = Math.Min(quantity, product.StockQuantity);
        SaveCartSessionItems(sessionItems);
    }

    public bool ApplyCoupon(string couponCode)
    {
        var normalized = couponCode.Trim().ToUpperInvariant();
        if (normalized is not ("SAVE10" or "WELCOME5"))
        {
            return false;
        }

        contextAccessor.HttpContext?.Session.SetString(CouponSessionKey, normalized);
        return true;
    }

    public List<Order> GetOrders()
    {
        return db.Orders
            .Include(order => order.Items)
            .OrderByDescending(order => order.OrderedAt)
            .ToList();
    }

    public List<Product> GetAiSuggestions(int take = 4)
    {
        var cart = GetCart();
        var cartCategories = cart.Items
            .Select(item => item.Product.Category)
            .Distinct()
            .ToList();

        var query = db.Products.AsQueryable();
        if (cartCategories.Count > 0)
        {
            query = query.Where(product => cartCategories.Contains(product.Category));
        }

        var cartProductIds = cart.Items.Select(item => item.Product.Id).ToHashSet();
        return query
            .Where(product => product.InStock && !cartProductIds.Contains(product.Id))
            .OrderByDescending(product => product.Rating)
            .ThenByDescending(product => product.ReviewsCount)
            .Take(take)
            .ToList();
    }

    public Order CreateOrder(CheckoutViewModel checkout)
    {
        var cart = GetCart();
        var paymentStatus = checkout.PaymentMethod == "COD" ? "Pending (Pay on Delivery)" : "Paid";
        var latestOrderNumber = db.Orders.OrderByDescending(order => order.OrderNumber).Select(order => order.OrderNumber).FirstOrDefault();

        var order = new Order
        {
            OrderNumber = latestOrderNumber == 0 ? 1001 : latestOrderNumber + 1,
            CustomerName = checkout.FullName,
            Email = checkout.Email,
            Address = checkout.Address,
            PhoneNumber = checkout.PhoneNumber,
            City = checkout.City,
            Pincode = checkout.Pincode,
            PaymentMethod = checkout.PaymentMethod,
            PaymentStatus = paymentStatus,
            AppliedCouponCode = cart.AppliedCouponCode,
            OrderedAt = DateTime.Now,
            DiscountAmount = cart.DiscountAmount,
            TaxAmount = cart.TaxAmount,
            ShippingAmount = cart.ShippingAmount
        };

        foreach (var cartItem in cart.Items)
        {
            order.Items.Add(new OrderItem
            {
                ProductId = cartItem.Product.Id,
                ProductName = cartItem.Product.Name,
                UnitPrice = cartItem.Product.Price,
                Quantity = cartItem.Quantity
            });

            var product = db.Products.FirstOrDefault(productItem => productItem.Id == cartItem.Product.Id);
            if (product is not null)
            {
                product.StockQuantity -= cartItem.Quantity;
                if (product.StockQuantity <= 0)
                {
                    product.StockQuantity = 0;
                    product.InStock = false;
                }
            }
        }

        db.Orders.Add(order);
        db.SaveChanges();
        ClearCart();

        return order;
    }

    private decimal CalculateDiscount(string couponCode, decimal subtotal)
    {
        if (couponCode.Equals("SAVE10", StringComparison.OrdinalIgnoreCase))
        {
            return subtotal * 0.10m;
        }

        if (couponCode.Equals("WELCOME5", StringComparison.OrdinalIgnoreCase))
        {
            return 5m;
        }

        return 0m;
    }

    private List<CartSessionItem> GetCartSessionItems()
    {
        var session = contextAccessor.HttpContext?.Session;
        if (session is null)
        {
            return [];
        }

        var data = session.GetString(CartSessionKey);
        if (string.IsNullOrWhiteSpace(data))
        {
            return [];
        }

        return JsonSerializer.Deserialize<List<CartSessionItem>>(data) ?? [];
    }

    private void SaveCartSessionItems(List<CartSessionItem> items)
    {
        var session = contextAccessor.HttpContext?.Session;
        if (session is null)
        {
            return;
        }

        session.SetString(CartSessionKey, JsonSerializer.Serialize(items));
    }

    private class CartSessionItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
