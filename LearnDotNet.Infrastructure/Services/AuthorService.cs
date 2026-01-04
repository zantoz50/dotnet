using LearnDotNet.Application.Exceptions;
using LearnDotNet.Application.Interfaces;
using LearnDotNet.Application.Models.Author;
using LearnDotNet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LearnDotNet.Infrastructure.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly ILearnDbContext _dbContext;

        public AuthorService(ILearnDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<int> AddAuthorAsync(AuthorsModel autherModel, CancellationToken cancellationToken)
        {
            // insert using sql query
            //var query = @$"Insert into Books 
            //                (Author,Title,ISBN,IsActive,CreatedAt,CreatedBy)  
            //                values
            //                ('{bookModel.Author}','{bookModel.Title}','{bookModel.ISBN}',1,'{DateTime.Now}','{bookModel.CreatedBy}')";

            //var result = await _dbContext.Database.ExecuteSqlRawAsync(query, cancellationToken);
            //return result;

            // insert using entityframework
            var dbAuther = new Author
            {
                DOB = autherModel.DOB,
                IsActive = autherModel.IsActive,
                Name = autherModel.Name,
                CreatedBy= autherModel.CreatedBy,
                CreatedAt=DateTime.Now
            };

            _dbContext.Authors.Add(dbAuther);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return dbAuther.Id;
        }

        public async Task<bool> DeleteAuthorAsync(int id, CancellationToken cancellationToken)
        {
            var dbAuthor = await _dbContext.Authors.FindAsync(id, cancellationToken);

            if (dbAuthor == null)
            {
                throw new NotFoundException();
            }
            //delete using sql query
            var query = $@"Delete from Author where id={id}";
            await _dbContext.Database.ExecuteSqlRawAsync(query, cancellationToken);
            return true;

            //delete using entityframework

            //_dbContext.Authors.Remove(dbAuthor);
            //await _dbContext.SaveChangesAsync();

            //return true;
        }

        public async Task<AuthorsModel> GetAuthorByIdAsync(int id, CancellationToken cancellationToken)
        {
            var dbAuthor = await _dbContext.Authors.FindAsync(id, cancellationToken);

            if (dbAuthor == null)
            {
                throw new NotFoundException();
            }

            //get author by id using sql query

            //var query = $@"Select Id, Author, Title, ISBN, IsActive, CreatedBy, LastUpdatedBy from Books where id = {id}";

            //var response = await _dbContext.Database.SqlQueryRaw<BookModel>(query).FirstOrDefaultAsync();
            //return response;


            //get Author by id using entityframework
            var response = new AuthorsModel
            {
                Id = id,
                Name = dbAuthor.Name,
                IsActive = dbAuthor.IsActive
                         };
            return response;
        }

        public async Task<IEnumerable<AuthorsModel>> GetAllAuthorsAsync(CancellationToken cancellationToken)
        {
            //get all authors by sql query
            //var query = $@"Select Id, Author, Title, ISBN, IsActive, CreatedBy, LastUpdatedBy from Books;";

            //var response = await _dbContext.Database.SqlQueryRaw<AuthorsModel>(query).ToListAsync(cancellationToken);
            //return response;

            //get all authors by entityframework
            var dbAuthors = await _dbContext.Authors.ToListAsync(cancellationToken);

            var response = await _dbContext.Authors.Select(x => new AuthorsModel
            {
                Id = x.Id,
                IsActive = x.IsActive,
                Name = x.Name,
                DOB = x.DOB,
            }).ToListAsync(cancellationToken);

            return response;
        }

        public async Task<bool> UpdateAuthorAsync(AuthorsModel authorModel, CancellationToken cancellationToken)
        {
            //update author using sql query

            //var query = $@"Update Author  Set Title = '{authorModel.Name}',Author = '{authorModel.DOB}',ISBN = '{authorModel.ISBN}',IsActive = 1,LastUpdatedBy= '{authorModel.LastUpdatedBy}'";

            //var result = await _dbContext.Database.ExecuteSqlRawAsync(query, cancellationToken);
            //return true;

            //update book using entityframework
            var dbBook = await _dbContext.Authors.FindAsync(authorModel.Id, cancellationToken);

            if (dbBook == null)
                throw new NotFoundException();

            dbBook.Name = authorModel.Name;
            dbBook.Id = authorModel.Id;
            dbBook.DOB = authorModel.DOB;
            dbBook.LastUpdatedAt = DateTime.Now;
            dbBook.LastUpdatedBy = dbBook.LastUpdatedBy;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
