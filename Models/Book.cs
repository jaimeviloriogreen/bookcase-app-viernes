using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookcaseApp.Models;

[Table("libro")]
public class Book {
  [Key]
  [Column("id_libro")]
  public int IdBook { get; set; }

  [Column("titulo")]
  public required string Title { get; set; }

  [Column("descripcion")]
  public required string Description { get; set; }

  [Column("isbn")]
  public required string Isbn { get; set; }

  [Column("fecha")]
  public string? DatePurchased { get; set; }
}