using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.TodoLists
{
    public class SaveTodoListCommandHandler : IRequestHandler<SaveTodoListCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public SaveTodoListCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(SaveTodoListCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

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
                    UserId = userId.Value,
                    Created = System.DateTime.Now
                };

                await _dbContext.TodoLists.AddAsync(list, cancellationToken);
            }
            else
            {
                list = await _dbContext.TodoLists.FindAsync(new object[] { request.Id }, cancellationToken);
                if (list == null)
                {
                    return result.AddError("TodoList not found.");
                }

                if (list.UserId == 0)
                {
                    list.UserId = userId.Value;
                }
            }

            list.Title = request.Title;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}