namespace DeviceApi.Domain.Entities;

public class Device
{
    public int Id { get; set; }
    public string Nazwa { get; set; } = string.Empty;
    public string PrzypisanyPracownik { get; set; } = string.Empty;
    public string Opis { get; set; } = string.Empty;
    public Category? Category { get; set; }
    public int CategoryId { get; set; }
}

