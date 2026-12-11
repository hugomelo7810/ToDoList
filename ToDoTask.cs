using System;

namespace ToDoList
{
     public class TodoTask
    {
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public DateTime WhenFinish { get; set; }
        public DateTime WhenCreated { get; set; }
    }
}
