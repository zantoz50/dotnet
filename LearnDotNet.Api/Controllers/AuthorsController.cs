using LearnDotNet.Application.Exceptions;
using LearnDotNet.Application.Interfaces;
using LearnDotNet.Application.Models.Author;
using Microsoft.AspNetCore.Mvc;

namespace LearnDotNet.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : BaseController
    {
        private readonly IAuthorService _authorService;

        public AuthorsController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        [Produces("application/json")]
        [ProducesResponseType(typeof(int), 200)]
        [ProducesResponseType(typeof(int), 400)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AuthorsModel authorModel, CancellationToken cancellationToken)
        {
            try
            {
                authorModel.CreatedBy = CurrentUser.ToString();
                var result = await _authorService.AddAuthorAsync(authorModel, cancellationToken);

                return Ok(result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [Produces("application/json")]
        [ProducesResponseType(typeof(AuthorsModel), 200)]
        [ProducesResponseType(404)]
        [HttpGet("{id}")]
        public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
        {
            try
            {

                var response = await _authorService.GetAuthorByIdAsync(id, cancellationToken);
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

                var response = await _authorService.DeleteAuthorAsync(id, cancellationToken);
                return Ok(response);
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
        }

        [Produces("application/json")]
        [ProducesResponseType(typeof(List<AuthorsModel>), 200)]
        [HttpGet]

        public async Task<IActionResult> List(CancellationToken cancellationToken)
        {
            var response = await _authorService.GetAllAuthorsAsync(cancellationToken);
            return Ok(response);
        }

        [Produces("application/json")]
        [ProducesResponseType(typeof(bool), 200)]
        [ProducesResponseType(typeof(string), 400)]
        [ProducesResponseType(404)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] AuthorsModel authorModel, CancellationToken cancellationToken)
        {
            try
            {
                authorModel.Id = id;
                var response = await _authorService.UpdateAuthorAsync(authorModel, cancellationToken);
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
