namespace KooliProjekt.Application.Data
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int TodoListId { get; set; }
        public bool IsCompleted { get; set; }
    }
}
