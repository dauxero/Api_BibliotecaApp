using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BibliotecaApp.Domain.Entities;
using BibliotecaApp.Domain.Interfaces;
using BibliotecaApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApp.Infrastructure.Repositories;

public class ReservationRepository : GenericRepository<Reservation>, IReservationRepository
{
    public ReservationRepository(BibliotecaDbContext context) : base(context) { }

    public async Task<IEnumerable<Reservation>> GetActiveReservationsByUserIdAsync(int userId)
    {
        return await _dbSet
            .Include(r => r.Book)
            .Where(r => r.UserId == userId && r.IsActive)
            .ToListAsync();
    }

    public async Task<IEnumerable<Reservation>> GetActiveReservationsByBookIdAsync(int bookId)
    {
        return await _dbSet
            .Include(r => r.User)
            .Where(r => r.BookId == bookId && r.IsActive)
            .ToListAsync();
    }
}
