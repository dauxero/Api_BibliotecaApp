using System.Collections.Generic;
using System.Threading.Tasks;
using BibliotecaApp.Domain.Entities;

namespace BibliotecaApp.Domain.Interfaces;

public interface ILoanRepository : IGenericRepository<Loan>
{
    Task<IEnumerable<Loan>> GetLoansByUserIdAsync(int userId);
    Task<IEnumerable<Loan>> GetActiveLoansAsync();
    
    Task<IEnumerable<dynamic>> GetMostBorrowedBooksByCategoryAsync();
}
