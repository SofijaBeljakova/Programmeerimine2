using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class GetPublicTodoListQuery : IRequest<OperationResult<KooliProjekt.Application.Data.TodoLists>>
    {
        public int Id { get; set; }
    }
}