using System.Collections.Generic;

namespace BibliotecaApp.Domain.Entities;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int PublishYear { get; set; }

    // Relationships
    public ICollection<Author> Authors { get; set; } = new List<Author>();
    public ICollection<Category> Categories { get; set; } = new List<Category>();
    public ICollection<BookInstance> Instances { get; set; } = new List<BookInstance>();
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
