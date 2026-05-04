namespace BeginnerECommerce.Models;

public class CartViewModel
{
    public List<CartItem> Items { get; set; } = [];
    public string AppliedCouponCode { get; set; } = string.Empty;
    public decimal Subtotal => Items.Sum(item => item.LineTotal);
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount => (Subtotal - DiscountAmount) * 0.05m;
    public decimal ShippingAmount => Subtotal > 0 ? 99m : 0m;
    public decimal GrandTotal => (Subtotal - DiscountAmount) + TaxAmount + ShippingAmount;
}
