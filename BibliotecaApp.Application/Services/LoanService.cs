using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BibliotecaApp.Application.DTOs;
using BibliotecaApp.Application.Interfaces;
using BibliotecaApp.Domain.Entities;
using BibliotecaApp.Domain.Interfaces;

namespace BibliotecaApp.Application.Services;

public class LoanService : ILoanService
{
    private readonly ILoanRepository _loanRepository;
    private readonly IBookInstanceRepository _bookInstanceRepository;

    public LoanService(ILoanRepository loanRepository, IBookInstanceRepository bookInstanceRepository)
    {
        _loanRepository = loanRepository;
        _bookInstanceRepository = bookInstanceRepository;
    }

    public async Task<LoanDto> CreateLoanAsync(CreateLoanDto dto)
    {
        var availableInstances = await _bookInstanceRepository.GetAvailableInstancesByBookIdAsync(dto.BookId);
        var instance = availableInstances.FirstOrDefault();

        if (instance == null)
            throw new Exception("No hay ejemplares disponibles para este libro.");

        instance.IsAvailable = false;
        _bookInstanceRepository.Update(instance);

        var loan = new Loan
        {
            UserId = dto.UserId,
            BookInstanceId = instance.Id,
            LoanDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(14) 
        };

        await _loanRepository.AddAsync(loan);
        await _loanRepository.SaveChangesAsync();

        return new LoanDto
        {
            Id = loan.Id,
            UserId = loan.UserId,
            BookInstanceId = loan.BookInstanceId,
            LoanDate = loan.LoanDate,
            DueDate = loan.DueDate
        };
    }

    public async Task<LoanDto> ReturnLoanAsync(int loanId)
    {
        var loan = await _loanRepository.GetByIdAsync(loanId);
        if (loan == null || loan.ReturnDate != null)
            throw new Exception("Préstamo no encontrado o ya devuelto.");

        loan.ReturnDate = DateTime.UtcNow;
        
        if (loan.ReturnDate > loan.DueDate)
        {
            var daysLate = (loan.ReturnDate.Value - loan.DueDate).Days;
            loan.FineAmount = daysLate * 2.0m; 
        }

        var instance = await _bookInstanceRepository.GetByIdAsync(loan.BookInstanceId);
        if (instance != null)
        {
            instance.IsAvailable = true;
            _bookInstanceRepository.Update(instance);
        }

        _loanRepository.Update(loan);
        await _loanRepository.SaveChangesAsync();

        return new LoanDto
        {
            Id = loan.Id,
            UserId = loan.UserId,
            BookInstanceId = loan.BookInstanceId,
            LoanDate = loan.LoanDate,
            DueDate = loan.DueDate,
            ReturnDate = loan.ReturnDate,
            FineAmount = loan.FineAmount
        };
    }

    public async Task<IEnumerable<LoanDto>> GetActiveLoansAsync()
    {
        var loans = await _loanRepository.GetActiveLoansAsync();
        return loans.Select(l => new LoanDto
        {
            Id = l.Id,
            UserId = l.UserId,
            BookInstanceId = l.BookInstanceId,
            LoanDate = l.LoanDate,
            DueDate = l.DueDate
        });
    }

    public async Task<IEnumerable<dynamic>> GetMostBorrowedBooksByCategoryAsync()
    {
        return await _loanRepository.GetMostBorrowedBooksByCategoryAsync();
    }
}
