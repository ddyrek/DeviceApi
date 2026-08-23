
using DeviceApi.Common;
using DeviceApi.Infrsastructure.Persistence;

namespace DeviceApi.Application.Device.CreateDevice;

public record CreateDeviceCommand(int Id, string Name, string Employee, string Description, int CategoryId);
