using BeginnerECommerce.Models;

namespace BeginnerECommerce.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Products.Any())
        {
            return;
        }

        var products = new List<Product>
        {
            new() { Name = "Wireless Mouse", Description = "Ergonomic mouse with silent clicks.", Price = 999, OriginalPrice = 1299, Category = "Accessories", Rating = 4.5, ReviewsCount = 238, StockQuantity = 20, InStock = true, ImageUrl = "https://images.unsplash.com/photo-1527814050087-3793815479db?auto=format&fit=crop&w=800&q=80" },
            new() { Name = "Mechanical Keyboard", Description = "RGB keyboard with tactile switches.", Price = 2799, OriginalPrice = 3499, Category = "Accessories", Rating = 4.7, ReviewsCount = 412, StockQuantity = 15, InStock = true, ImageUrl = "https://images.unsplash.com/photo-1511467687858-23d96c32e4ae?auto=format&fit=crop&w=800&q=80" },
            new() { Name = "USB-C Hub", Description = "7-in-1 hub for laptops and tablets.", Price = 1699, OriginalPrice = 2199, Category = "Accessories", Rating = 4.3, ReviewsCount = 176, StockQuantity = 30, InStock = true, ImageUrl = "https://images.unsplash.com/photo-1625842268584-8f3296236761?auto=format&fit=crop&w=800&q=80" },
            new() { Name = "HD Webcam", Description = "1080p webcam for classes and meetings.", Price = 2299, OriginalPrice = 2899, Category = "Cameras", Rating = 4.4, ReviewsCount = 124, StockQuantity = 10, InStock = true, ImageUrl = "https://images.unsplash.com/photo-1587829741301-dc798b83add3?auto=format&fit=crop&w=800&q=80" },
            new() { Name = "Bluetooth Headphones", Description = "Over-ear headphones with deep bass.", Price = 3599, OriginalPrice = 4299, Category = "Audio", Rating = 4.6, ReviewsCount = 320, StockQuantity = 12, InStock = true, ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?auto=format&fit=crop&w=800&q=80" },
            new() { Name = "Portable Speaker", Description = "Compact speaker with splash resistance.", Price = 1999, OriginalPrice = 2599, Category = "Audio", Rating = 4.2, ReviewsCount = 95, StockQuantity = 18, InStock = true, ImageUrl = "https://images.unsplash.com/photo-1589003077984-894e133dabab?auto=format&fit=crop&w=800&q=80" },
            new() { Name = "Smart Watch", Description = "Track fitness and notifications quickly.", Price = 4999, OriginalPrice = 5999, Category = "Wearables", Rating = 4.4, ReviewsCount = 210, StockQuantity = 14, InStock = true, ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?auto=format&fit=crop&w=800&q=80" },
            new() { Name = "Laptop Stand", Description = "Improve posture with adjustable stand.", Price = 1399, OriginalPrice = 1799, Category = "Accessories", Rating = 4.3, ReviewsCount = 145, StockQuantity = 25, InStock = true, ImageUrl = "https://images.unsplash.com/photo-1527864550417-7fd91fc51a46?auto=format&fit=crop&w=800&q=80" },
            new() { Name = "Gaming Controller", Description = "Wireless gamepad with vibration support.", Price = 3299, OriginalPrice = 3999, Category = "Gaming", Rating = 4.6, ReviewsCount = 266, StockQuantity = 11, InStock = true, ImageUrl = "https://images.unsplash.com/photo-1592840496694-26d035b52b48?auto=format&fit=crop&w=800&q=80" },
            new() { Name = "1080p Monitor", Description = "24-inch IPS display with sharp colors.", Price = 8999, OriginalPrice = 10499, Category = "Monitors", Rating = 4.5, ReviewsCount = 189, StockQuantity = 8, InStock = true, ImageUrl = "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?auto=format&fit=crop&w=800&q=80" },
            new() { Name = "Gaming Mouse Pad", Description = "Large surface pad for smooth movement.", Price = 599, OriginalPrice = 799, Category = "Gaming", Rating = 4.2, ReviewsCount = 88, StockQuantity = 40, InStock = true, ImageUrl = "https://images.unsplash.com/photo-1617886322207-6f5043d0f4c4?auto=format&fit=crop&w=800&q=80" },
            new() { Name = "Noise Cancelling Earbuds", Description = "TWS earbuds with ANC and clear calls.", Price = 4199, OriginalPrice = 4999, Category = "Audio", Rating = 4.5, ReviewsCount = 256, StockQuantity = 17, InStock = true, ImageUrl = "https://images.unsplash.com/photo-1590658268037-6bf12165a8df?auto=format&fit=crop&w=800&q=80" },
            new() { Name = "4K Action Camera", Description = "Capture adventures in 4K resolution.", Price = 7599, OriginalPrice = 8999, Category = "Cameras", Rating = 4.4, ReviewsCount = 109, StockQuantity = 9, InStock = true, ImageUrl = "https://images.unsplash.com/photo-1495707902641-75cac588d2e9?auto=format&fit=crop&w=800&q=80" },
            new() { Name = "Ring Light", Description = "Perfect desk lighting for streaming.", Price = 1899, OriginalPrice = 2399, Category = "Cameras", Rating = 4.1, ReviewsCount = 72, StockQuantity = 22, InStock = true, ImageUrl = "https://images.unsplash.com/photo-1542744173-8e7e53415bb0?auto=format&fit=crop&w=800&q=80" },
            new() { Name = "External SSD 1TB", Description = "High-speed portable storage drive.", Price = 6999, OriginalPrice = 7999, Category = "Storage", Rating = 4.8, ReviewsCount = 190, StockQuantity = 13, InStock = true, ImageUrl = "https://images.unsplash.com/photo-1597872200969-2b65d56bd16b?auto=format&fit=crop&w=800&q=80" }
        };

        db.Products.AddRange(products);
        db.SaveChanges();
    }
}
