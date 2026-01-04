using LearnDotNet.Application.Exceptions;
using LearnDotNet.Application.Interfaces;
using LearnDotNet.Application.Models.Books;
using Microsoft.AspNetCore.Mvc;

namespace LearnDotNet.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : BaseController
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [Produces("application/json")]
        [ProducesResponseType(typeof(int), 200)]
        [ProducesResponseType(typeof(int), 400)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BookModel bookModel, CancellationToken cancellationToken)
        {
            try
            {
                bookModel.CreatedBy = CurrentUser.ToString();
                var result = await _bookService.AddBookAsync(bookModel, cancellationToken);

                return Ok(result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [Produces("application/json")]
        [ProducesResponseType(typeof(BookModel), 200)]
        [ProducesResponseType(404)]
        [HttpGet("{id}")]
        public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
        {
            try
            {

                var response = await _bookService.GetBookByIdAsync(id, cancellationToken);
                return Ok(response);
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
        }

        [Produces("application/json")]
        [ProducesResponseType(typeof(bool), 200)]
        [ProducesResponseType(404)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
        {
            try
            {

                var response = await _bookService.DeleteBookAsync(id, cancellationToken);
                return Ok(response);
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
        }

        [Produces("application/json")]
        [ProducesResponseType(typeof(List<BookModel>), 200)]
        [HttpGet]

        public async Task<IActionResult> List(CancellationToken cancellationToken)
        {
            var response = await _bookService.GetAllBooksAsync(cancellationToken);
            return Ok(response);
        }

        [Produces("application/json")]
        [ProducesResponseType(typeof(bool), 200)]
        [ProducesResponseType(typeof(string), 400)]
        [ProducesResponseType(404)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] BookModel bookModel, CancellationToken cancellationToken)
        {
            try
            {
                bookModel.Id = id;
                bookModel.LastUpdatedBy = CurrentUser;
                var response = await _bookService.UpdateBookAsync(bookModel, cancellationToken);
                return Ok(response);
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
