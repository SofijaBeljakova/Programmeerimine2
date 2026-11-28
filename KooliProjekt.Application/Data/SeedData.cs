using System.Linq;
using KooliProjekt.Application.Authentication;

namespace KooliProjekt.Application.Data
{
    public static class SeedData
    {
        public static void Generate(ApplicationDbContext context)
        {
            SeedUsers(context);

            if (context.TodoLists.Any())
            {
                return;
            }

            SeedTodoLists(context);
            SeedTodoItems(context);
        }

        private static void SeedUsers(ApplicationDbContext context)
        {
            if (context.Users.Any())
            {
                return;
            }

            context.Users.AddRange(
                new User
                {
                    UserName = "admin",
                    PasswordHash = PasswordHelper.Hash("Admin123!"),
                    IsAdmin = true
                },
                new User
                {
                    UserName = "user",
                    PasswordHash = PasswordHelper.Hash("User123!"),
                    IsAdmin = false
                }
            );

            context.SaveChanges();
        }

        private static void SeedTodoLists(ApplicationDbContext context)
        {
            var firstUserId = context.Users.First().Id;

            for (var i = 1; i <= 35; i++)
            {
                var list = new TodoLists
                {
                    Title = $"List {i}",
                    UserId = firstUserId
                };
                context.TodoLists.Add(list);
            }

            context.SaveChanges();
        }

        private static void SeedTodoItems(ApplicationDbContext context)
        {
            for (var i = 1; i <= 35; i++)
            {
                var item = new TodoItem
                {
                    Title = $"Item {i}",
                    TodoListId = 1
                };
                context.TodoItems.Add(item);
            }

            context.SaveChanges();
        }
    }
}