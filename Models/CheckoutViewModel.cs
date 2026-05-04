using System.ComponentModel.DataAnnotations;

namespace BeginnerECommerce.Models;

public class CheckoutViewModel
{
    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Address { get; set; } = string.Empty;

    [Required]
    [Phone]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    public string City { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Pincode must be 6 digits.")]
    public string Pincode { get; set; } = string.Empty;

    [Required]
    public string PaymentMethod { get; set; } = "COD";
    public string? PaymentId { get; set; }

    public string? UpiId { get; set; }
    public string? CardHolderName { get; set; }
    public string? CardNumber { get; set; }
    public string? Expiry { get; set; }
    public string? Cvv { get; set; }
}
