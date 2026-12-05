using BookcaseApp.Models;
using Microsoft.EntityFrameworkCore;
namespace BookcaseApp.Connection;

public class AppDbContext(string dbPath) : DbContext {
  private readonly string _dbPath = dbPath;
  public DbSet<Book> Books => Set<Book>();
  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
    optionsBuilder.UseSqlite($"Data Source={_dbPath}");
  }

  //TODO:  Crear un seed(alimenta mi app con datos iniciales)

}