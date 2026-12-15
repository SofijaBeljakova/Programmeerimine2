using System;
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
            var userIds = context.Users.OrderBy(u => u.Id).Select(u => u.Id).Take(2).ToList();

            for (var i = 1; i <= 35; i++)
            {
                var list = new TodoLists
                {
                    Title = $"List {i}",
                    // Lists alternate between the two users
                    UserId = userIds[i % userIds.Count],
                    // Created on different days so CreatedFrom / CreatedTo can be tested
                    Created = DateTime.Now.AddDays(-i)
                };
                context.TodoLists.Add(list);
            }

            context.SaveChanges();
        }

        private static void SeedTodoItems(ApplicationDbContext context)
        {
            var listIds = context.TodoLists.OrderBy(l => l.Id).Select(l => l.Id).Take(10).ToList();

            for (var i = 1; i <= 35; i++)
            {
                var item = new TodoItem
                {
                    Title = $"Item {i}",
                    // Items go to the first 10 lists only, so the rest of the lists stay empty
                    TodoListId = listIds[(i - 1) % listIds.Count],
                    // Every third item is not completed, so some lists are completed and some are not
                    IsCompleted = i % 3 != 0
                };
                context.TodoItems.Add(item);
            }

            context.SaveChanges();
        }
    }
}
