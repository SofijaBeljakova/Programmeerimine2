using System;

namespace KooliProjekt.Application.Data
{
    public class TodoLists
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int UserId { get; set; }
        public DateTime Created { get; set; }
    }
}
