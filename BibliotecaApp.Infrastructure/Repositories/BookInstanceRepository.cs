using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BibliotecaApp.Domain.Entities;
using BibliotecaApp.Domain.Interfaces;
using BibliotecaApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApp.Infrastructure.Repositories;

public class BookInstanceRepository : GenericRepository<BookInstance>, IBookInstanceRepository
{
    public BookInstanceRepository(BibliotecaDbContext context) : base(context) { }

    public async Task<IEnumerable<BookInstance>> GetAvailableInstancesByBookIdAsync(int bookId)
    {
        return await _dbSet
            .Where(i => i.BookId == bookId && i.IsAvailable)
            .ToListAsync();
    }
}
