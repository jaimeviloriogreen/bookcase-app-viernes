using BookcaseApp.Models;
using Microsoft.EntityFrameworkCore;
namespace BookcaseApp.Connection;

public class AppDbContext(string dbPath) : DbContext {
  private readonly string _dbPath = dbPath;
  public DbSet<Book> Books => Set<Book>();
  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
    optionsBuilder.UseSqlite($"Data Source={_dbPath}");
  }
  public void Seed() {
    if (!Books.Any()) {
      Books.Add(new Book {
        Title = "1984",
        Description = "Novela distótica",
        Isbn = "ABC-001",
        DatePurchased = "01-01-2020"
      });

      SaveChanges();
    }
  }
}