using BookcaseApp.Connection;
using BookcaseApp.Repository;
using BookcaseApp.Screens;
using BookcaseApp.Services;

var db = new AppDbContext("Database/bookcase.db");
db.Seed(); // Alimenta la aplicación si no existe ningún registro

var bookRepository = new BookRepository(db);
var bookService = new BookService(bookRepository);

var screen = new MainScreen(bookService);
screen.ShowUI();