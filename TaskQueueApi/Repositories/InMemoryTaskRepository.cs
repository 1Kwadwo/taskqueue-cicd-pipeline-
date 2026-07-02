using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaskQueueApi.Models;

namespace TaskQueueApi.Repositories
{
    public class InMemoryTaskRepository : ITaskRepository
    {
        private readonly ConcurrentDictionary<Guid, TaskItem> _tasks = new();

        public Task<IEnumerable<TaskItem>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<TaskItem>>(_tasks.Values.ToList());
        }

        public Task<TaskItem?> GetByIdAsync(Guid id)
        {
            _tasks.TryGetValue(id, out var task);
            return Task.FromResult(task);
        }

        public Task<TaskItem> CreateAsync(TaskItem task)
        {
            if (task.Id == Guid.Empty)
            {
                task.Id = Guid.NewGuid();
            }
            if (string.IsNullOrWhiteSpace(task.Status))
            {
                task.Status = "pending";
            }
            _tasks[task.Id] = task;
            return Task.FromResult(task);
        }

        public Task<TaskItem?> UpdateStatusAsync(Guid id, string status)
        {
            if (_tasks.TryGetValue(id, out var task))
            {
                task.Status = status;
                return Task.FromResult<TaskItem?>(task);
            }
            return Task.FromResult<TaskItem?>(null);
        }

        public Task<bool> DeleteAsync(Guid id)
        {
            return Task.FromResult(_tasks.TryRemove(id, out _));
        }
    }
}
