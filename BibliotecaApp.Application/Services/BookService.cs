using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BibliotecaApp.Application.DTOs;
using BibliotecaApp.Application.Interfaces;
using BibliotecaApp.Domain.Entities;
using BibliotecaApp.Domain.Interfaces;

namespace BibliotecaApp.Application.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<IEnumerable<BookDto>> GetAllBooksAsync(int page, int pageSize)
    {
        var books = await _bookRepository.GetBooksWithDetailsAsync(page, pageSize);
        return books.Select(MapToDto);
    }

    public async Task<BookDto?> GetBookByIdAsync(int id)
    {
        var book = await _bookRepository.GetBookWithDetailsAsync(id);
        return book != null ? MapToDto(book) : null;
    }

    public async Task<BookDto> CreateBookAsync(CreateBookDto dto)
    {
        var book = new Book
        {
            Title = dto.Title,
            ISBN = dto.ISBN,
            PublishYear = dto.PublishYear
        };

        
        for (int i = 0; i < dto.NumberOfInstances; i++)
        {
            book.Instances.Add(new BookInstance { IsAvailable = true });
        }

        await _bookRepository.AddAsync(book);
        await _bookRepository.SaveChangesAsync();

        return MapToDto(book);
    }

    public async Task UpdateBookAsync(int id, CreateBookDto dto)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book == null) throw new Exception("Libro no encontrado");

        book.Title = dto.Title;
        book.ISBN = dto.ISBN;
        book.PublishYear = dto.PublishYear;

        _bookRepository.Update(book);
        await _bookRepository.SaveChangesAsync();
    }

    public async Task DeleteBookAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book == null) throw new Exception("Libro no encontrado");

        _bookRepository.Delete(book);
        await _bookRepository.SaveChangesAsync();
    }

    public async Task<IEnumerable<BookDto>> SearchBooksAsync(string title, string author, string category)
    {
        var books = await _bookRepository.SearchBooksAsync(title, author, category);
        return books.Select(MapToDto);
    }

    private BookDto MapToDto(Book book)
    {
        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            ISBN = book.ISBN,
            PublishYear = book.PublishYear,
            AvailableInstancesCount = book.Instances?.Count(i => i.IsAvailable) ?? 0,
            Authors = book.Authors?.Select(a => a.Name).ToList() ?? new List<string>(),
            Categories = book.Categories?.Select(c => c.Name).ToList() ?? new List<string>()
        };
    }
}
