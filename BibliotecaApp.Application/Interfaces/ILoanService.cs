using System.Collections.Generic;
using System.Threading.Tasks;
using BibliotecaApp.Application.DTOs;

namespace BibliotecaApp.Application.Interfaces;

public interface ILoanService
{
    Task<LoanDto> CreateLoanAsync(CreateLoanDto createLoanDto);
    Task<LoanDto> ReturnLoanAsync(int loanId);
    Task<IEnumerable<LoanDto>> GetActiveLoansAsync();
    Task<IEnumerable<dynamic>> GetMostBorrowedBooksByCategoryAsync();
}
