using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class GetPublicTodoListsQueryHandler : IRequestHandler<GetPublicTodoListsQuery, OperationResult<List<KooliProjekt.Application.Data.TodoLists>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public GetPublicTodoListsQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<List<KooliProjekt.Application.Data.TodoLists>>> Handle(GetPublicTodoListsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<List<KooliProjekt.Application.Data.TodoLists>>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User is not authenticated.");
            }

            result.Value = new List<KooliProjekt.Application.Data.TodoLists>();

            // Conditions that guarantee 0 results: return an empty list without touching the database
            if (TodoListFilterExtensions.CanNeverMatch(request.CreatedFrom, request.CreatedTo, request.IsCompleted, request.IsEmpty))
            {
                return result;
            }

            result.Value = await _dbContext.TodoLists
                .Where(x => x.UserId == userId.Value)
                .ApplyFilters(
                    _dbContext,
                    request.Title,
                    request.CreatedFrom,
                    request.CreatedTo,
                    request.IsCompleted,
                    request.IsEmpty)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return result;
        }
    }
}
