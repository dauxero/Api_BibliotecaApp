using System.Collections.Generic;
using System.Threading.Tasks;
using BibliotecaApp.Application.DTOs;

namespace BibliotecaApp.Application.Interfaces;

public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAllBooksAsync(int page, int pageSize);
    Task<BookDto?> GetBookByIdAsync(int id);
    Task<BookDto> CreateBookAsync(CreateBookDto createBookDto);
    Task UpdateBookAsync(int id, CreateBookDto updateBookDto);
    Task DeleteBookAsync(int id);
    Task<IEnumerable<BookDto>> SearchBooksAsync(string title, string author, string category);
}
