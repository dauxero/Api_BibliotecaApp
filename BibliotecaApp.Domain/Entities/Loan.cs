using System;

namespace BibliotecaApp.Domain.Entities;

public class Loan
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int BookInstanceId { get; set; }
    public BookInstance BookInstance { get; set; } = null!;

    public DateTime LoanDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    public decimal FineAmount { get; set; } = 0; 
}
