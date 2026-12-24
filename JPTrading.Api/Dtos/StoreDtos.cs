using System.ComponentModel.DataAnnotations;

namespace JPTrading.Api.Dtos;

// Orders
public class OrderDto
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public string VehicleTitle { get; set; } = "";
    public int BuyerId { get; set; }
    public string BuyerName { get; set; } = "";
    public string BuyerEmail { get; set; } = "";
    public long PriceJpy { get; set; }
    public string Country { get; set; } = "";
    public string Currency { get; set; } = "";
    public long TotalLocal { get; set; }
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class CreateOrderRequest
{
    [Range(1, int.MaxValue)] public int VehicleId { get; set; }
    [Required] public string Country { get; set; } = "";
}

public class OrderStatusRequest
{
    [Required] public string Status { get; set; } = "";
}

// Notifications
public class NotificationDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Message { get; set; } = "";
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class SendNotificationRequest
{
    // "all" or a buyer's email
    [Required] public string Target { get; set; } = "all";
    [Required] public string Title { get; set; } = "";
    [Required] public string Message { get; set; } = "";
}

// Inquiries
public class InquiryDto
{
    public int Id { get; set; }
    public string BuyerName { get; set; } = "";
    public string BuyerEmail { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Message { get; set; } = "";
    public string Reply { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class CreateInquiryRequest
{
    [Required] public string Subject { get; set; } = "";
    [Required] public string Message { get; set; } = "";
}

public class ReplyRequest
{
    [Required] public string Reply { get; set; } = "";
}

// Reviews
public class ReviewDto
{
    public int Id { get; set; }
    public string BuyerName { get; set; } = "";
    public string VehicleTitle { get; set; } = "";
    public int Rating { get; set; }
    public string Comment { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class CreateReviewRequest
{
    [Range(1, int.MaxValue)] public int OrderId { get; set; }
    [Range(1, 5)] public int Rating { get; set; }
    [Required] public string Comment { get; set; } = "";
}

// Bank
public class BankDto
{
    public string BankName { get; set; } = "";
    public string AccountTitle { get; set; } = "";
    public string AccountNumber { get; set; } = "";
    public string Iban { get; set; } = "";
    public string SwiftCode { get; set; } = "";
    public string Branch { get; set; } = "";
}

// Currency rates
public class CountryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Currency { get; set; } = "";
    public decimal RatePerJpy { get; set; }
    public decimal DutyPercent { get; set; }
}

public class CountryRequest
{
    [Required] public string Name { get; set; } = "";
    [Required] public string Currency { get; set; } = "";
    [Range(typeof(decimal), "0.000001", "100000000")] public decimal RatePerJpy { get; set; }
    [Range(typeof(decimal), "0", "100")] public decimal DutyPercent { get; set; }
}

// Admin
public class UserListItemDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Country { get; set; } = "";
    public int OrderCount { get; set; }
}

public class StatsDto
{
    public int TotalVehicles { get; set; }
    public int AvailableVehicles { get; set; }
    public int TotalOrders { get; set; }
    public int NewRequests { get; set; }
    public int Buyers { get; set; }
    public int OpenInquiries { get; set; }
}