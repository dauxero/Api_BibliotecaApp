using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BibliotecaApp.Application.DTOs;
using BibliotecaApp.Application.Services;
using BibliotecaApp.Domain.Entities;
using BibliotecaApp.Domain.Interfaces;
using Moq;
using Xunit;

namespace BibliotecaApp.Tests.Application;

public class LoanServiceTests
{
    private readonly Mock<ILoanRepository> _loanRepositoryMock;
    private readonly Mock<IBookInstanceRepository> _bookInstanceRepositoryMock;
    private readonly LoanService _loanService;

    public LoanServiceTests()
    {
        _loanRepositoryMock = new Mock<ILoanRepository>();
        _bookInstanceRepositoryMock = new Mock<IBookInstanceRepository>();
        _loanService = new LoanService(_loanRepositoryMock.Object, _bookInstanceRepositoryMock.Object);
    }

    [Fact]
    public async Task CreateLoanAsync_ShouldThrowException_WhenNoInstancesAvailable()
    {
        // Arrange
        var dto = new CreateLoanDto { UserId = 1, BookId = 1 };
        _bookInstanceRepositoryMock.Setup(repo => repo.GetAvailableInstancesByBookIdAsync(1))
            .ReturnsAsync(new List<BookInstance>());

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _loanService.CreateLoanAsync(dto));
    }

    [Fact]
    public async Task ReturnLoanAsync_ShouldCalculateFine_WhenReturnedLate()
    {
        // Arrange
        var loan = new Loan
        {
            Id = 1,
            UserId = 1,
            BookInstanceId = 1,
            LoanDate = DateTime.UtcNow.AddDays(-20),
            DueDate = DateTime.UtcNow.AddDays(-6) 
        };

        _loanRepositoryMock.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(loan);
        _bookInstanceRepositoryMock.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(new BookInstance { Id = 1, IsAvailable = false });

        // Act
        var result = await _loanService.ReturnLoanAsync(1);

        // Assert
        Assert.NotNull(result.ReturnDate);
        Assert.True(result.FineAmount > 0);
        Assert.Equal(12.0m, result.FineAmount); 
    }
}
