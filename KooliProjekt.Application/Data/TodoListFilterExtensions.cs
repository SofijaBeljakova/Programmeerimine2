using System;
using System.Linq;

namespace KooliProjekt.Application.Data
{
    public static class TodoListFilterExtensions
    {
        // A list is "completed" when it has no uncompleted items (an empty list counts as completed).
        // A list is "empty" when it has no items at all.
        public static IQueryable<TodoLists> ApplyFilters(
            this IQueryable<TodoLists> query,
            ApplicationDbContext dbContext,
            string title,
            DateTime? createdFrom,
            DateTime? createdTo,
            bool? isCompleted,
            bool? isEmpty)
        {
            if (!string.IsNullOrWhiteSpace(title))
            {
                var cleanedTitle = title.Trim();
                query = query.Where(list => list.Title.Contains(cleanedTitle));
            }

            if (createdFrom.HasValue)
            {
                var from = createdFrom.Value;
                query = query.Where(list => list.Created >= from);
            }

            if (createdTo.HasValue)
            {
                // CreatedTo is inclusive: everything up to the end of that day
                var toExclusive = createdTo.Value.Date.AddDays(1);
                query = query.Where(list => list.Created < toExclusive);
            }

            if (isCompleted.HasValue)
            {
                if (isCompleted.Value)
                {
                    query = query.Where(list => !dbContext.TodoItems.Any(item => item.TodoListId == list.Id && !item.IsCompleted));
                }
                else
                {
                    query = query.Where(list => dbContext.TodoItems.Any(item => item.TodoListId == list.Id && !item.IsCompleted));
                }
            }

            if (isEmpty.HasValue)
            {
                if (isEmpty.Value)
                {
                    query = query.Where(list => !dbContext.TodoItems.Any(item => item.TodoListId == list.Id));
                }
                else
                {
                    query = query.Where(list => dbContext.TodoItems.Any(item => item.TodoListId == list.Id));
                }
            }

            return query;
        }

        // Filter combinations that can never match anything, so there is no point in querying the database
        public static bool CanNeverMatch(
            DateTime? createdFrom,
            DateTime? createdTo,
            bool? isCompleted,
            bool? isEmpty)
        {
            // Nothing can be created in the future
            if (createdFrom >= DateTime.Now)
            {
                return true;
            }

            // Inverted date range
            if (createdFrom.HasValue && createdTo.HasValue && createdFrom.Value.Date > createdTo.Value.Date)
            {
                return true;
            }

            // An empty list has no uncompleted items, so it is always "completed"
            if (isEmpty == true && isCompleted == false)
            {
                return true;
            }

            return false;
        }
    }
}
