using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskQueueApi.Models;

namespace TaskQueueApi.Repositories
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskItem>> GetAllAsync();
        Task<TaskItem?> GetByIdAsync(Guid id);
        Task<TaskItem> CreateAsync(TaskItem task);
        Task<TaskItem?> UpdateStatusAsync(Guid id, string status);
        Task<bool> DeleteAsync(Guid id);
    }
}
