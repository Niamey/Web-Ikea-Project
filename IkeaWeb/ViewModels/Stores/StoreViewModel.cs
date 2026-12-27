namespace IkeaWeb.ViewModels.Stores;

public class StoreViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string? Address { get; set; }

    public string? PostalCode { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    public TimeOnly OpeningTime { get; set; }

    public TimeOnly? ClosingTime { get; set; }
}