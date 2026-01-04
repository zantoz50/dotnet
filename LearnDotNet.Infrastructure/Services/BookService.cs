using LearnDotNet.Application.Exceptions;
using LearnDotNet.Application.Interfaces;
using LearnDotNet.Application.Models.Books;
using LearnDotNet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LearnDotNet.Infrastructure.Services
{
    public class BookService : IBookService
    {
        private readonly ILearnDbContext _dbContext;

        public BookService(ILearnDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<int> AddBookAsync(BookModel bookModel, CancellationToken cancellationToken)
        {
            // insert using sql query
            //var query = @$"Insert into Books 
            //                (Author,Title,ISBN,IsActive,CreatedAt,CreatedBy)  
            //                values
            //                ('{bookModel.Author}','{bookModel.Title}','{bookModel.ISBN}',1,'{DateTime.Now}','{bookModel.CreatedBy}')";

            //var result = await _dbContext.Database.ExecuteSqlRawAsync(query, cancellationToken);
            //return result;

            // insert using entityframework
            var dbBook = new Book
            {
                Author = bookModel.Author,
                Title = bookModel.Title,
                CreatedAt = DateTime.Now,
                CreatedBy = bookModel.CreatedBy,
                IsActive = true,
                ISBN = bookModel.ISBN,
            };

            _dbContext.Books.Add(dbBook);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return dbBook.Id;
        }

        public async Task<bool> DeleteBookAsync(int id, CancellationToken cancellationToken)
        {
            var dbBook = await _dbContext.Books.FindAsync(id, cancellationToken);

            if (dbBook == null)
            {
                throw new NotFoundException();
            }
            //delete using sql query
            var query = $@"Delete from Books where id={id}";
            await _dbContext.Database.ExecuteSqlRawAsync(query, cancellationToken);
            return true;

            //delete using entityframework

            //_dbContext.Books.Remove(dbBook);
            //await _dbContext.SaveChangesAsync();

            //return true;
        }

        public async Task<BookModel> GetBookByIdAsync(int id, CancellationToken cancellationToken)
        {
            var dbBook = await _dbContext.Books.FindAsync(id, cancellationToken);

            if (dbBook == null)
            {
                throw new NotFoundException();
            }

            //get book by id using sql query

            //var query = $@"Select Id, Author, Title, ISBN, IsActive, CreatedBy, LastUpdatedBy from Books where id = {id}";

            //var response = await _dbContext.Database.SqlQueryRaw<BookModel>(query).FirstOrDefaultAsync();
            //return response;


            //get book by id using entityframework
            var response = new BookModel
            {
                Id = id,
                Author = dbBook.Author,
                IsActive = dbBook.IsActive,
                ISBN = dbBook.ISBN,
                Title = dbBook.Title,
            };
            return response;
        }

        public async Task<IEnumerable<BookModel>> GetAllBooksAsync(CancellationToken cancellationToken)
        {
            //get all books by sql query
            //var query = $@"Select Id, Author, Title, ISBN, IsActive, CreatedBy, LastUpdatedBy from Books;";

            //var response = await _dbContext.Database.SqlQueryRaw<BookModel>(query).ToListAsync(cancellationToken);
            //return response;

            //get all books by entityframework
            var dbBooks = await _dbContext.Books.ToListAsync(cancellationToken);

            var response = await _dbContext.Books.Select(x => new BookModel
            {
                Author = x.Author,
                Id = x.Id,
                IsActive = x.IsActive,
                ISBN = x.ISBN,
                Title = x.Title,
            }).ToListAsync(cancellationToken);

            return response;
        }

        public async Task<bool> UpdateBookAsync(BookModel bookModel, CancellationToken cancellationToken)
        {
            //update book using sql query

            //var query = $@"Update Books Set Title = '{bookModel.Title}',Author = '{bookModel.Author}',ISBN = '{bookModel.ISBN}',IsActive = 1,LastUpdatedBy= '{bookModel.LastUpdatedBy}'";

            //var result = await _dbContext.Database.ExecuteSqlRawAsync(query, cancellationToken);
            //return true;

            //update book using entityframework
            var dbBook = await _dbContext.Books.FindAsync(bookModel.Id, cancellationToken);

            if (dbBook == null)
                throw new NotFoundException();

            dbBook.Title = bookModel.Title;
            dbBook.IsActive = bookModel.IsActive;
            dbBook.ISBN = bookModel.ISBN;
            dbBook.Author = bookModel.Author;
            dbBook.LastUpdatedAt = DateTime.Now;
            dbBook.LastUpdatedBy = dbBook.LastUpdatedBy;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
