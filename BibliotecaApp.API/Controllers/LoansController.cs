using System;
using System.Security.Claims;
using System.Threading.Tasks;
using BibliotecaApp.Application.DTOs;
using BibliotecaApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LoansController : ControllerBase
{
    private readonly ILoanService _loanService;

    public LoansController(ILoanService loanService)
    {
        _loanService = loanService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateLoan(CreateLoanDto dto)
    {
        try
        {
            // Validar que el usuario que solicita el préstamo sea el mismo del token (o sea un admin)
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (userIdStr != dto.UserId.ToString() && userRole != "Admin")
            {
                return Forbid();
            }

            var result = await _loanService.CreateLoanAsync(dto);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/return")]
    public async Task<IActionResult> ReturnLoan(int id)
    {
        try
        {
            var result = await _loanService.ReturnLoanAsync(id);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("active")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetActiveLoans()
    {
        var loans = await _loanService.GetActiveLoansAsync();
        return Ok(loans);
    }

    [HttpGet("most-borrowed-by-category")]
    public async Task<IActionResult> GetMostBorrowedBooksByCategory()
    {
        var result = await _loanService.GetMostBorrowedBooksByCategoryAsync();
        return Ok(result);
    }
}
