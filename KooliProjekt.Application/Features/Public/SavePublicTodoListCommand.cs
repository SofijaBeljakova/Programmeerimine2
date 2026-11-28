using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class SavePublicTodoListCommand : IRequest<OperationResult<KooliProjekt.Application.Data.TodoLists>>
    {
        public int Id { get; set; }
        public string Title { get; set; }
    }
}