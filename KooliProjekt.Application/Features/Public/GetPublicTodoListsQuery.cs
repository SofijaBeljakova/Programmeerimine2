using System.Collections.Generic;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class GetPublicTodoListsQuery : IRequest<OperationResult<List<KooliProjekt.Application.Data.TodoLists>>>
    {
    }
}