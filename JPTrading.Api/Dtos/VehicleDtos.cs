using System.ComponentModel.DataAnnotations;

namespace JPTrading.Api.Dtos;

public class SheetNoteDto
{
    public string Japanese { get; set; } = "";
    public string English { get; set; } = "";
}

public class VehicleDto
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
    public string Status { get; set; } = "";
    public string Description { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public string AuctionHouse { get; set; } = "";
    public string OverallGrade { get; set; } = "";
    public string ExteriorGrade { get; set; } = "";
    public string InteriorGrade { get; set; } = "";
    public List<SheetNoteDto> Notes { get; set; } = new();
}

public class VehicleRequest
{
    [Required] public string Make { get; set; } = "";
    [Required] public string Model { get; set; } = "";
    [Range(1950, 2100)] public int Year { get; set; }
    [Range(0, int.MaxValue)] public int Mileage { get; set; }
    [Range(1, long.MaxValue)] public long PriceJpy { get; set; }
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
    public List<SheetNoteDto> Notes { get; set; } = new();
}

public class StatusRequest
{
    [Required] public string Status { get; set; } = "";
}