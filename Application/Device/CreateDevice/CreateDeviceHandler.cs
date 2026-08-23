using DeviceApi.Common;
using DeviceApi.Infrsastructure.Persistence;
using DeviceApi.Domain.Entities;

namespace DeviceApi.Application.Device.CreateDevice;

public class CreateDeviceHandler : ICommandHandler<CreateDeviceCommand, int>
{
    private readonly AppDbContext _context;

    public CreateDeviceHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> HandleAsync(CreateDeviceCommand command, CancellationToken cancellationToken = default)
    {
        var device = new DeviceApi.Domain.Entities.Device
        {
            Nazwa = command.Name,
            PrzypisanyPracownik = command.Employee,
            Opis = command.Description,
            CategoryId = command.CategoryId      
        };

        _context.Devices.Add(device);
        await _context.SaveChangesAsync(cancellationToken);
        return command.Id;
    }
}
