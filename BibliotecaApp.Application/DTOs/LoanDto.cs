using System;

namespace BibliotecaApp.Application.DTOs;

public class LoanDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int BookInstanceId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public DateTime LoanDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public decimal FineAmount { get; set; }
}

public class CreateLoanDto
{
    public int UserId { get; set; }
    public int BookId { get; set; } // Will find an available instance automatically
}
