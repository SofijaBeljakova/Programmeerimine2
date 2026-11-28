using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class GetPublicTodoListQueryHandler : IRequestHandler<GetPublicTodoListQuery, OperationResult<KooliProjekt.Application.Data.TodoLists>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public GetPublicTodoListQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<KooliProjekt.Application.Data.TodoLists>> Handle(GetPublicTodoListQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<KooliProjekt.Application.Data.TodoLists>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User is not authenticated.");
            }

            var list = await _dbContext.TodoLists
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.UserId == userId.Value, cancellationToken);

            if (list == null)
            {
                return result.AddError($"TodoList with id {request.Id} was not found.");
            }

            result.Value = list;
            return result;
        }
    }
}