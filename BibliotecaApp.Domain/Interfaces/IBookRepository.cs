using System.Collections.Generic;
using System.Threading.Tasks;
using BibliotecaApp.Domain.Entities;

namespace BibliotecaApp.Domain.Interfaces;

public interface IBookRepository : IGenericRepository<Book>
{
    Task<IEnumerable<Book>> SearchBooksAsync(string title, string author, string category);
    Task<IEnumerable<Book>> GetBooksWithDetailsAsync(int page, int pageSize);
    Task<Book?> GetBookWithDetailsAsync(int id);
}
