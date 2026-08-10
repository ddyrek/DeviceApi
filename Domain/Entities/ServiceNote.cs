using System.Net.Sockets;

namespace DeviceApi.Domain.Entities;

public class ServiceNote
{
    public int Id { get; set; }
    public string Tresc { get; set; } = string.Empty;

    public string DataUtworzenia { get; set; } = string.Empty;

    public int DeviceId { get; set; }
    public Device? Device { get; set; }
}

