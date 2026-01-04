using LearnDotNet.Application.Models.Author;

namespace LearnDotNet.Application.Interfaces
{
    public interface IAuthorService
    {
        Task<int> AddAuthorAsync(AuthorsModel authorModel, CancellationToken cancellationToken);
        Task<bool> DeleteAuthorAsync(int id, CancellationToken cancellationToken);
        Task<IEnumerable<AuthorsModel>> GetAllAuthorsAsync(CancellationToken cancellationToken);
        Task<AuthorsModel> GetAuthorByIdAsync(int id, CancellationToken cancellationToken);
        Task<bool> UpdateAuthorAsync(AuthorsModel authorModel, CancellationToken cancellationToken);
    }
}
