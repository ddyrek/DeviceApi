using DeviceApi.Common;
using DeviceApi.Infrsastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DeviceApi.Application.Device.GetDeviceList;

public class GetDeviceListHandler : IQueryHandler<GetDeviceListQuery, IEnumerable<DeviceListDto>>
{
    private readonly AppDbContext _context;

    //wstrzykujemy kontekts bazay danych
    public GetDeviceListHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DeviceListDto>> HandleAsync(GetDeviceListQuery query, CancellationToken cancellationToken = default)
    {
        //Pobieramy dane z bazy danych
        //Używamy .Select do mapowania i automatycznego JOIN-a tabel w EF Core bez jawnego Include
        var Device = await _context.Devices
            .Select(d => new DeviceListDto(
                d.Id, 
                d.Nazwa, 
                d.PrzypisanyPracownik, 
                d.Opis, 
                d.Category !=null ? d.Category.Nazwa : null))
            .ToListAsync(cancellationToken);
        return Device;
    }
}
