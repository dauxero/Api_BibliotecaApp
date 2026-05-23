using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BibliotecaApp.Domain.Entities;
using BibliotecaApp.Domain.Interfaces;
using BibliotecaApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApp.Infrastructure.Repositories;

public class BookRepository : GenericRepository<Book>, IBookRepository
{
    public BookRepository(BibliotecaDbContext context) : base(context) { }

    public async Task<IEnumerable<Book>> SearchBooksAsync(string title, string author, string category)
    {
        var query = _dbSet
            .Include(b => b.Authors)
            .Include(b => b.Categories)
            .Include(b => b.Instances)
            .AsQueryable();

        if (!string.IsNullOrEmpty(title))
            query = query.Where(b => b.Title.Contains(title));
            
        if (!string.IsNullOrEmpty(author))
            query = query.Where(b => b.Authors.Any(a => a.Name.Contains(author)));
            
        if (!string.IsNullOrEmpty(category))
            query = query.Where(b => b.Categories.Any(c => c.Name.Contains(category)));

        return await query.ToListAsync();
    }

    public async Task<IEnumerable<Book>> GetBooksWithDetailsAsync(int page, int pageSize)
    {
        return await _dbSet
            .Include(b => b.Authors)
            .Include(b => b.Categories)
            .Include(b => b.Instances)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<Book?> GetBookWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(b => b.Authors)
            .Include(b => b.Categories)
            .Include(b => b.Instances)
            .FirstOrDefaultAsync(b => b.Id == id);
    }
}
