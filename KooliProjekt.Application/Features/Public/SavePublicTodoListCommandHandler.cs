using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class SavePublicTodoListCommandHandler : IRequestHandler<SavePublicTodoListCommand, OperationResult<KooliProjekt.Application.Data.TodoLists>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public SavePublicTodoListCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<KooliProjekt.Application.Data.TodoLists>> Handle(SavePublicTodoListCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<KooliProjekt.Application.Data.TodoLists>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User is not authenticated.");
            }

            KooliProjekt.Application.Data.TodoLists list;

            if (request.Id == 0)
            {
                list = new KooliProjekt.Application.Data.TodoLists
                {
                    Title = request.Title,
                    UserId = userId.Value,
                    Created = System.DateTime.Now
                };

                await _dbContext.TodoLists.AddAsync(list, cancellationToken);
            }
            else
            {
                list = await _dbContext.TodoLists
                    .FirstOrDefaultAsync(x => x.Id == request.Id && x.UserId == userId.Value, cancellationToken);

                if (list == null)
                {
                    return result.AddError($"TodoList with id {request.Id} was not found.");
                }

                list.Title = request.Title;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            result.Value = list;

            return result;
        }
    }
}