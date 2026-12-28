namespace JPTrading.Client.Models;

public class ApiSheetNote
{
    public string Japanese { get; set; } = "";
    public string English { get; set; } = "";
}

public class ApiVehicle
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
    public List<ApiSheetNote> Notes { get; set; } = new();

    public static Vehicle ToVehicle(ApiVehicle a) => new()
    {
        Id = a.Id,
        Make = a.Make,
        Model = a.Model,
        Year = a.Year,
        Mileage = a.Mileage,
        PriceJpy = a.PriceJpy,
        FuelType = a.FuelType,
        Transmission = a.Transmission,
        BodyType = a.BodyType,
        Color = a.Color,
        EngineCc = a.EngineCc,
        Location = a.Location,
        Status = a.Status,
        Description = a.Description,
        ImageUrl = a.ImageUrl,
        Sheet = new AuctionSheet
        {
            AuctionHouse = a.AuctionHouse,
            OverallGrade = a.OverallGrade,
            ExteriorGrade = a.ExteriorGrade,
            InteriorGrade = a.InteriorGrade,
            Notes = a.Notes.Select(n => new SheetNote { Japanese = n.Japanese, English = n.English }).ToList()
        }
    };

    public static ApiVehicle FromVehicle(Vehicle v) => new()
    {
        Id = v.Id,
        Make = v.Make,
        Model = v.Model,
        Year = v.Year,
        Mileage = v.Mileage,
        PriceJpy = (long)v.PriceJpy,
        FuelType = v.FuelType,
        Transmission = v.Transmission,
        BodyType = v.BodyType,
        Color = v.Color,
        EngineCc = v.EngineCc,
        Location = v.Location,
        Status = v.Status,
        Description = v.Description,
        ImageUrl = v.ImageUrl,
        AuctionHouse = v.Sheet.AuctionHouse,
        OverallGrade = v.Sheet.OverallGrade,
        ExteriorGrade = v.Sheet.ExteriorGrade,
        InteriorGrade = v.Sheet.InteriorGrade,
        Notes = v.Sheet.Notes.Select(n => new ApiSheetNote { Japanese = n.Japanese, English = n.English }).ToList()
    };
}

public class AdminStats
{
    public int TotalVehicles { get; set; }
    public int AvailableVehicles { get; set; }
    public int TotalOrders { get; set; }
    public int NewRequests { get; set; }
    public int Buyers { get; set; }
    public int OpenInquiries { get; set; }
}

public class BuyerSummary
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Country { get; set; } = "";
    public int OrderCount { get; set; }
}