using LearnDotNet.Application.Models.Books;

namespace LearnDotNet.Application.Interfaces
{
    public interface IBookService
    {
        Task<int> AddBookAsync(BookModel bookModel, CancellationToken cancellationToken);
        Task<bool> DeleteBookAsync(int id, CancellationToken cancellationToken);
        Task<IEnumerable<BookModel>> GetAllBooksAsync(CancellationToken cancellationToken);
        Task<BookModel> GetBookByIdAsync(int id, CancellationToken cancellationToken);
        Task<bool> UpdateBookAsync(BookModel bookModel, CancellationToken cancellationToken);
    }
}
