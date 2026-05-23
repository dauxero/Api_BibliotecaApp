using System.Collections.Generic;
using System.Threading.Tasks;
using BibliotecaApp.Domain.Entities;

namespace BibliotecaApp.Domain.Interfaces;

public interface IBookInstanceRepository : IGenericRepository<BookInstance>
{
    Task<IEnumerable<BookInstance>> GetAvailableInstancesByBookIdAsync(int bookId);
}
