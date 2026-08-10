using DeviceApi.Application.Device.GetDeviceList;
using Microsoft.AspNetCore.Mvc;

namespace DeviceApi.Controllers;

[ApiController]
[Route("api/device")]
public class DeviceController : ControllerBase
{
    //wstrzykujemy wszystkie handlery ziwazane z Device do konstruktora, jeśli uzywamy jednego wspólnego kontrolera DeviceController
    private readonly GetDeviceListHandler _listHandler;


    public DeviceController(GetDeviceListHandler listHandler)
    {
        _listHandler = listHandler;
    }

    [HttpGet(Name = "GetDeviceList")]
    //public async Task<ActionResult<List<DeviceToListVm>>> GetAsync()
    public async Task<ActionResult<IEnumerable<DeviceListDto>>> GetList(CancellationToken cancellationToken)
    {
        var query = new GetDeviceListQuery();
        var result = await _listHandler.HandleAsync(query, cancellationToken);
        return Ok(result);
    } 
}