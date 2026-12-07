using Microsoft.EntityFrameworkCore;
using Menu.Models;
namespace Menu.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> dbContextOptions)
    : base(dbContextOptions)
    {

    }
    public DbSet<Food> Food { get; set; }
    public DbSet<Ingrident> Ingrident { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

    }
}