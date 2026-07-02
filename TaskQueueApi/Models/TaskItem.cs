using System;

namespace TaskQueueApi.Models
{
    public class TaskItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string Title { get; set; }
        public string Status { get; set; } = "pending";
    }
}
