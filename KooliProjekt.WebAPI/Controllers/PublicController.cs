using System.Threading.Tasks;
using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class PublicController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public PublicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var query = new GetPublicTodoListsQuery();
            var response = await _mediator.Send(query);
            return Result(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var query = new GetPublicTodoListQuery { Id = id };
            var response = await _mediator.Send(query);
            return Result(response);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SavePublicTodoListCommand command)
        {
            var response = await _mediator.Send(command);
            return Result(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] SavePublicTodoListCommand command)
        {
            command.Id = id;
            var response = await _mediator.Send(command);
            return Result(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeletePublicTodoListCommand { Id = id };
            var response = await _mediator.Send(command);
            return Result(response);
        }
    }
}