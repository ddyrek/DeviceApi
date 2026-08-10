using DeviceApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Net.Sockets;

namespace DeviceApi.Infrsastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {


    }

    public DbSet<Device> Devices { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<ServiceNote> ServiceNotes { get; set; } = null!;


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}

