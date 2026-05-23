using System;

namespace BibliotecaApp.Domain.Entities;

public class Reservation
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public DateTime ReservationDate { get; set; }
    
    public bool IsActive { get; set; } = true;
}
