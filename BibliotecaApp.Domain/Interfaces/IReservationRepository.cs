using System.Collections.Generic;
using System.Threading.Tasks;
using BibliotecaApp.Domain.Entities;

namespace BibliotecaApp.Domain.Interfaces;

public interface IReservationRepository : IGenericRepository<Reservation>
{
    Task<IEnumerable<Reservation>> GetActiveReservationsByUserIdAsync(int userId);
    Task<IEnumerable<Reservation>> GetActiveReservationsByBookIdAsync(int bookId);
}
