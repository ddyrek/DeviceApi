using DeviceApi.Application.Device.CreateDevice;
using DeviceApi.Application.Device.GetDeviceById;
using DeviceApi.Application.Device.GetDeviceList;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DeviceApi.Controllers;

[ApiController]
[Route("api/device")]
public class DeviceController : ControllerBase
{
    //wstrzykujemy wszystkie handlery ziwazane z Device do konstruktora, jeśli uzywamy jednego wspólnego kontrolera DeviceController
    private readonly GetDeviceListHandler _listHandler;
    private readonly CreateDeviceHandler _createHandler;
    private readonly GetDeviceByIdHandler _getByIdHandler;


    public DeviceController(GetDeviceListHandler listHandler, CreateDeviceHandler createHandler, GetDeviceByIdHandler getByIdHandler)
    {
        _listHandler = listHandler;
        _createHandler = createHandler;
        _getByIdHandler = getByIdHandler;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DeviceDetailsDto>> GetById([FromRoute] int id)
    {
        var query = new GetDeviceByIdQuery(id); //przekazujemy id do rekordu
        var device = await _getByIdHandler.HandleAsync(query);

        if (device == null)
        {
            return NotFound(); //Zwróci 404, jeśli dvice nie istnieje
        }
        return Ok(device);
    }

    [HttpGet(Name = "GetDeviceList")]
    //public async Task<ActionResult<List<DeviceToListVm>>> GetAsync()
    public async Task<ActionResult<IEnumerable<DeviceListDto>>> GetList(CancellationToken cancellationToken)
    {
        var query = new GetDeviceListQuery();
        var result = await _listHandler.HandleAsync(query, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDeviceCommand command, CancellationToken cancellationToken)
    {
        var deviceId = await _createHandler.HandleAsync(command, cancellationToken);
        return CreatedAtRoute("GetDeviceList", null, new { id = deviceId });
        //return CreatedAtAction(nameof(GetById), new { id = deviceId }, new { id = deviceId });
    }
}