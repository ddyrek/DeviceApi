using DeviceApi.Application.Device.GetDeviceList;
using DeviceApi.Common;
using DeviceApi.Infrsastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DeviceApi.Application.Device.GetDeviceById;

public class GetDeviceByIdHandler : IQueryHandler<GetDeviceByIdQuery, DeviceDetailsDto?>
{
    private readonly AppDbContext _context;

    public GetDeviceByIdHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DeviceDetailsDto?> HandleAsync(GetDeviceByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await _context.Devices
            .Where(d => d.Id == query.Id) //wykorzystujemy parametr z zapytania
            .Select(d => new DeviceDetailsDto(
                d.Id,
                d.Nazwa,
                d.PrzypisanyPracownik,
                d.Opis,
                d.Category != null ? d.Category.Nazwa : null
                ))
            .FirstOrDefaultAsync(cancellationToken);    
    }
}
