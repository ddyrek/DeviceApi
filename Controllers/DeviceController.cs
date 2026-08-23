using DeviceApi.Application.Device.CreateDevice;
using DeviceApi.Application.Device.DeleteDevice;
using DeviceApi.Application.Device.GetDeviceById;
using DeviceApi.Application.Device.GetDeviceList;
using DeviceApi.Application.Device.UpdateDevice;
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
    private readonly UpdateDeviceHandler _updateHandler;
    private readonly DeleteDeviceHandler _deleteHandler;


    public DeviceController(
        GetDeviceListHandler listHandler,
        CreateDeviceHandler createHandler,
        GetDeviceByIdHandler getByIdHandler,
        UpdateDeviceHandler updateHandler,
        DeleteDeviceHandler deleteHandler)
    {
        _listHandler = listHandler;
        _createHandler = createHandler;
        _getByIdHandler = getByIdHandler;
        _updateHandler = updateHandler;
        _deleteHandler = deleteHandler;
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

    //PUT: api/device/{id}  Aktualizacja device
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateDeviceCommand command, CancellationToken cancelationToken)
    {
        var isSuccess = await _updateHandler.HandleAsync(id, command, cancelationToken); //dołożony id
        return isSuccess ? NoContent() : NotFound(); //Zwraca 204 (No Content) lub 404
    }

    //Delete
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var isSuccess = await _deleteHandler.HandleAsync(new DeleteDeviceCommand(id), cancellationToken);
        return isSuccess ? NoContent() : NotFound();  //Zwraca 204 (No Content) lub 404
    }
}