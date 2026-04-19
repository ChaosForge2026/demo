using ChaosForge.EnumContractMapper.Demo.Entities;
using ChaosForge.EnumContractMapper.Demo.Enums;
using Microsoft.EntityFrameworkCore;

namespace ChaosForge.EnumContractMapper.Demo.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyEnumContractMapperConverters();
    }
}
