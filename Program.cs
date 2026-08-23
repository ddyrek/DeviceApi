using DeviceApi.Application.Device.CreateDevice;
using DeviceApi.Application.Device.DeleteDevice;
using DeviceApi.Application.Device.GetDeviceById;
using DeviceApi.Application.Device.GetDeviceList;
using DeviceApi.Application.Device.UpdateDevice;
using DeviceApi.Common;
using DeviceApi.Infrsastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("SqlLiteConnString")
                ?? throw new InvalidOperationException("Connection string"
                + "'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

// Add services to the container.
builder.Services.AddScoped<GetDeviceListHandler>();
//builder.Services.AddScoped<IQueryHandler<GetDeviceListQuery, IEnumerable<DeviceListDto>>, GetDeviceListHandler>();
builder.Services.AddScoped<CreateDeviceHandler>();
builder.Services.AddScoped<GetDeviceByIdHandler>();
builder.Services.AddScoped<UpdateDeviceHandler>();
builder.Services.AddScoped<DeleteDeviceHandler>();


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
