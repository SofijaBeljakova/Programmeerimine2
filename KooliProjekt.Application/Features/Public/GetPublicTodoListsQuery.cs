using System;
using System.Collections.Generic;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class GetPublicTodoListsQuery : IRequest<OperationResult<List<KooliProjekt.Application.Data.TodoLists>>>
    {
        // The user is taken from the token, so there is no UserId filter here
        public string Title { get; set; }

        public DateTime? CreatedFrom { get; set; }
        public DateTime? CreatedTo { get; set; }

        public bool? IsCompleted { get; set; }
        public bool? IsEmpty { get; set; }
    }
}
