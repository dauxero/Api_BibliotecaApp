using System.Collections.Generic;

namespace BibliotecaApp.Domain.Entities;

public class BookInstance
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    
    // Status
    public bool IsAvailable { get; set; } = true;

    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
