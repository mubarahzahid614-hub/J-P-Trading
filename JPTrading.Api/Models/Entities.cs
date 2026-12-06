namespace JPTrading.Api.Models;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Country { get; set; } = "";
    public string Role { get; set; } = "Buyer";
    public string PasswordHash { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Vehicle
{
    public int Id { get; set; }
    public string Make { get; set; } = "";
    public string Model { get; set; } = "";
    public int Year { get; set; }
    public int Mileage { get; set; }
    public long PriceJpy { get; set; }
    public string FuelType { get; set; } = "";
    public string Transmission { get; set; } = "";
    public string BodyType { get; set; } = "";
    public string Color { get; set; } = "";
    public int EngineCc { get; set; }
    public string Location { get; set; } = "";
    public string Status { get; set; } = "Available";
    public string Description { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public string AuctionHouse { get; set; } = "";
    public string OverallGrade { get; set; } = "";
    public string ExteriorGrade { get; set; } = "";
    public string InteriorGrade { get; set; } = "";
    public List<SheetNote> Notes { get; set; } = new();
}

public class SheetNote
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public string Japanese { get; set; } = "";
    public string English { get; set; } = "";
}

public class Order
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }
    public int BuyerId { get; set; }
    public User? Buyer { get; set; }
    public long PriceJpy { get; set; }
    public string Country { get; set; } = "";
    public string Currency { get; set; } = "";
    public long TotalLocal { get; set; }
    public string Status { get; set; } = "Requested";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Notification
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = "";
    public string Message { get; set; } = "";
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Inquiry
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public string Subject { get; set; } = "";
    public string Message { get; set; } = "";
    public string Reply { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Review
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public string VehicleTitle { get; set; } = "";
    public int Rating { get; set; }
    public string Comment { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Currency { get; set; } = "";
    public decimal RatePerJpy { get; set; }
    public decimal DutyPercent { get; set; }
}

public class BankInfo
{
    public int Id { get; set; }
    public string BankName { get; set; } = "";
    public string AccountTitle { get; set; } = "";
    public string AccountNumber { get; set; } = "";
    public string Iban { get; set; } = "";
    public string SwiftCode { get; set; } = "";
    public string Branch { get; set; } = "";
}