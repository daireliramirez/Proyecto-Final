using LaundryApp.Models;
using Microsoft.EntityFrameworkCore;
namespace LaundryApp.Connection;

public class AppDbContext(string dbPath): DbContext {

private readonly string _dbPath = dbPath;

public DbSet<Laundry> Laundry => Set<Laundry>();

protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
    optionsBuilder.UseSqlite($"Data Source = {_dbPath}");
}

}