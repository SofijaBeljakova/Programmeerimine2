using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MediatR;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.Features.TodoLists
{
    public class ListTodoListsQueryHandler : IRequestHandler<ListTodoListsQuery, OperationResult<PagedResult<TodoListDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListTodoListsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<TodoListDto>>> Handle(ListTodoListsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<TodoListDto>>();
            result.Value = PagedResult<TodoListDto>.Empty(request.PageSize);

            // Conditions that guarantee 0 results: return an empty page without touching the database
            if (request.UserId <= 0)
            {
                return result;
            }

            if (TodoListFilterExtensions.CanNeverMatch(request.CreatedFrom, request.CreatedTo, request.IsCompleted, request.IsEmpty))
            {
                return result;
            }

            var query = _dbContext.TodoLists.AsQueryable();

            if (request.UserId.HasValue)
            {
                query = query.Where(list => list.UserId == request.UserId.Value);
            }

            query = query.ApplyFilters(
                _dbContext,
                request.Title,
                request.CreatedFrom,
                request.CreatedTo,
                request.IsCompleted,
                request.IsEmpty);

            result.Value = await query
                .OrderByDescending(list => list.Id)
                .AsNoTracking()
                .Select(list => new TodoListDto
                {
                    Id = list.Id,
                    Title = list.Title,
                    UserId = list.UserId,
                    Created = list.Created,
                    IsCompleted = !_dbContext.TodoItems.Any(item => item.TodoListId == list.Id && !item.IsCompleted)
                })
                .GetPagedAsync(request.PageNumber, request.PageSize);

            return result;
        }
    }
}
