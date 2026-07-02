using System;
using System.Linq;
using System.Threading.Tasks;
using TaskQueueApi.Models;
using TaskQueueApi.Repositories;
using Xunit;

namespace TaskQueueApi.Tests
{
    public class TaskRepositoryTests
    {
        private readonly ITaskRepository _repository;

        public TaskRepositoryTests()
        {
            // Since we want each test to have an isolated in-memory repository,
            // we instantiate a new InMemoryTaskRepository for every test run.
            _repository = new InMemoryTaskRepository();
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateTaskWithPendingStatus()
        {
            // Arrange
            var task = new TaskItem { Title = "Test Task" };

            // Act
            var result = await _repository.CreateAsync(task);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Task", result.Title);
            Assert.Equal("pending", result.Status);
            Assert.NotEqual(Guid.Empty, result.Id);
        }

        [Fact]
        public async Task CreateAsync_ShouldGenerateIdIfEmpty()
        {
            // Arrange
            var task = new TaskItem { Id = Guid.Empty, Title = "Another Task" };

            // Act
            var result = await _repository.CreateAsync(task);

            // Assert
            Assert.NotNull(result);
            Assert.NotEqual(Guid.Empty, result.Id);
        }

        [Fact]
        public async Task CreateAsync_ShouldStoreTaskInRepository()
        {
            // Arrange
            var task = new TaskItem { Title = "Stored Task" };

            // Act
            var created = await _repository.CreateAsync(task);
            var retrieved = await _repository.GetByIdAsync(created.Id);

            // Assert
            Assert.NotNull(retrieved);
            Assert.Equal("Stored Task", retrieved!.Title);
            Assert.Equal(created.Id, retrieved.Id);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnTask_WhenTaskExists()
        {
            // Arrange
            var task = new TaskItem { Title = "Existing Task" };
            var created = await _repository.CreateAsync(task);

            // Act
            var result = await _repository.GetByIdAsync(created.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(created.Id, result!.Id);
            Assert.Equal("Existing Task", result.Title);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenTaskDoesNotExist()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();

            // Act
            var result = await _repository.GetByIdAsync(nonExistentId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateStatusAsync_ShouldUpdateStatus_WhenTaskExists()
        {
            // Arrange
            var task = new TaskItem { Title = "Task to Complete" };
            var created = await _repository.CreateAsync(task);

            // Act
            var result = await _repository.UpdateStatusAsync(created.Id, "completed");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("completed", result!.Status);

            // Verify store value is updated
            var stored = await _repository.GetByIdAsync(created.Id);
            Assert.NotNull(stored);
            Assert.Equal("completed", stored!.Status);
        }

        [Fact]
        public async Task UpdateStatusAsync_ShouldReturnNull_WhenTaskDoesNotExist()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();

            // Act
            var result = await _repository.UpdateStatusAsync(nonExistentId, "completed");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnTrueAndRemoveTask_WhenTaskExists()
        {
            // Arrange
            var task = new TaskItem { Title = "Task to Delete" };
            var created = await _repository.CreateAsync(task);

            // Act
            var deleteResult = await _repository.DeleteAsync(created.Id);
            var getResult = await _repository.GetByIdAsync(created.Id);

            // Assert
            Assert.True(deleteResult);
            Assert.Null(getResult);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenTaskDoesNotExist()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();

            // Act
            var deleteResult = await _repository.DeleteAsync(nonExistentId);

            // Assert
            Assert.False(deleteResult);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllTasks()
        {
            // Arrange
            var task1 = new TaskItem { Title = "Task 1" };
            var task2 = new TaskItem { Title = "Task 2" };
            var task3 = new TaskItem { Title = "Task 3" };

            await _repository.CreateAsync(task1);
            await _repository.CreateAsync(task2);
            await _repository.CreateAsync(task3);

            // Act
            var allTasks = await _repository.GetAllAsync();

            // Assert
            Assert.NotNull(allTasks);
            var taskList = allTasks.ToList();
            Assert.Equal(3, taskList.Count);
            Assert.Contains(taskList, t => t.Title == "Task 1");
            Assert.Contains(taskList, t => t.Title == "Task 2");
            Assert.Contains(taskList, t => t.Title == "Task 3");
        }
    }
}
