using DeviceApi.Common;
using DeviceApi.Infrsastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DeviceApi.Application.Device.UpdateDevice
{
    public class UpdateDeviceHandler //bez interfejcu dla UpdateHandler zalecane w VSA, zato przekazujemy w konstruktorze
    {
        private readonly AppDbContext _context;

        public UpdateDeviceHandler(AppDbContext context) 
        { 
            _context = context; 
        }

        public async Task<bool> HandleAsync(int id, UpdateDeviceCommand command, CancellationToken cancellationToken = default)
        {
            var device = await _context.Devices
                .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

            if (device == null)
            {
                return false; //Urzadzenie nie istnieje
            }

            //Aktualizacja pól encji
            device.Nazwa = command.Name;
            device.PrzypisanyPracownik = command.Employee;
            device.Opis = command.Description;
            device.CategoryId = command.CategoryId;

            await _context.SaveChangesAsync(cancellationToken);
            return true; //bo bool
        }

    }
}
