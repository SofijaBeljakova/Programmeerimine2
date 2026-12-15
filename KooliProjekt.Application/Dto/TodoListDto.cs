using System;

namespace KooliProjekt.Application.Dto
{
    public class TodoListDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int UserId { get; set; }
        public DateTime Created { get; set; }
        public bool IsCompleted { get; set; }
    }
}
