using BookcaseApp.Connection;
using BookcaseApp.Models;
using Microsoft.Data.Sqlite;

namespace BookcaseApp.Repository;

public class BookRepository(AppDbContext dbContext) {
  /// <summary>
  /// Campo privado al cual se le inyecta una referencia de la coneción a la base de datos.
  /// </summary>
  private readonly AppDbContext _dbContext = dbContext;


  /// <summary>
  /// Este método consulta la base de datos para traer una colección de libros.
  /// </summary>
  /// <returns>Una colección de libros de la base de datos</returns>
  public List<Book> FindAll() {
    List<Book> books = _dbContext.Books.ToList();

    return books;
  }

  public bool ExistOne() {
    return _dbContext.Books.Any();
  }

  public int Delete(int id) {
    var book = _dbContext.Books.FirstOrDefault(b => b.IdBook == id);

    if (book is null) return 0;

    _dbContext.Books.Remove(book);
    _dbContext.SaveChanges();

    return 1;
  }

  public int Create(string title, string description, string isbn, string datePurchased) {
    Book book = new() { Title = title, Description = description, Isbn = isbn, DatePurchased = datePurchased };

    _dbContext.Add(book);

    return _dbContext.SaveChanges();
  }

  public int Update(int id, string title, string description, string isbn, string datePurchased) {
    var book = _dbContext.Books.FirstOrDefault(b => b.IdBook == id);

    if (book is null) return 0;

    book.Title = title;
    book.Description = description;
    book.Isbn = isbn;
    book.DatePurchased = datePurchased;

    return _dbContext.SaveChanges();
  }
}