using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BibliotecaApp.Domain.Entities;
using BibliotecaApp.Domain.Interfaces;
using BibliotecaApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApp.Infrastructure.Repositories;

public class LoanRepository : GenericRepository<Loan>, ILoanRepository
{
    public LoanRepository(BibliotecaDbContext context) : base(context) { }

    public async Task<IEnumerable<Loan>> GetLoansByUserIdAsync(int userId)
    {
        return await _dbSet
            .Include(l => l.BookInstance)
            .ThenInclude(i => i.Book)
            .Where(l => l.UserId == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Loan>> GetActiveLoansAsync()
    {
        return await _dbSet
            .Include(l => l.BookInstance)
            .ThenInclude(i => i.Book)
            .Where(l => l.ReturnDate == null)
            .ToListAsync();
    }

    public async Task<IEnumerable<dynamic>> GetMostBorrowedBooksByCategoryAsync()
    {
        var query = await _dbSet
            .Include(l => l.BookInstance)
            .ThenInclude(i => i.Book)
            .ThenInclude(b => b.Categories)
            .GroupBy(l => new { l.BookInstance.BookId, CategoryName = l.BookInstance.Book.Categories.FirstOrDefault().Name })
            .Select(g => new
            {
                BookId = g.Key.BookId,
                Category = g.Key.CategoryName,
                BorrowCount = g.Count()
            })
            .OrderByDescending(g => g.BorrowCount)
            .ToListAsync();

        return query;
    }
}
