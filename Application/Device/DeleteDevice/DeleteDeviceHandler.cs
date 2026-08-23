using DeviceApi.Common;
using DeviceApi.Infrsastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DeviceApi.Application.Device.DeleteDevice;

public class DeleteDeviceHandler : ICommandHandler<DeleteDeviceCommand, bool>
{
    private readonly AppDbContext _context;

    public DeleteDeviceHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> HandleAsync(DeleteDeviceCommand command, CancellationToken cancellationToken = default)
    {
        var device = await _context.Devices
            .FirstOrDefaultAsync(d  => d.Id == command.Id, cancellationToken);

        if (device == null)
        {
            return false; //Urzadzenie nie istnieje
        }

        _context.Devices.Remove(device);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
