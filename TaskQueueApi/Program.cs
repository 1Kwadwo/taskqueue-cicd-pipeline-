using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using TaskQueueApi.Models;
using TaskQueueApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Register dependencies
builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();

var app = builder.Build();

// Endpoints

// POST /tasks - Create a task
app.MapPost("/tasks", async (CreateTaskRequest request, ITaskRepository repository) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
    {
        return Results.BadRequest(new { error = "Title is required" });
    }

    var task = new TaskItem
    {
        Id = Guid.NewGuid(),
        Title = request.Title,
        Status = "pending"
    };

    var createdTask = await repository.CreateAsync(task);
    return Results.Created($"/tasks/{createdTask.Id}", createdTask);
});

// GET /tasks - List all tasks
app.MapGet("/tasks", async (ITaskRepository repository) =>
{
    var tasks = await repository.GetAllAsync();
    return Results.Ok(tasks);
});

// GET /tasks/{id} - Get a single task by ID
app.MapGet("/tasks/{id:guid}", async (Guid id, ITaskRepository repository) =>
{
    var task = await repository.GetByIdAsync(id);
    return task is not null ? Results.Ok(task) : Results.NotFound();
});

// PATCH /tasks/{id}/complete - Mark a task as completed
app.MapPatch("/tasks/{id:guid}/complete", async (Guid id, ITaskRepository repository) =>
{
    var updated = await repository.UpdateStatusAsync(id, "completed");
    return updated is not null ? Results.Ok(updated) : Results.NotFound();
});

// DELETE /tasks/{id} - Delete a task
app.MapDelete("/tasks/{id:guid}", async (Guid id, ITaskRepository repository) =>
{
    var deleted = await repository.DeleteAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound();
});

app.Run();

// Request models
public record CreateTaskRequest(string Title);

// Make Program class public for WebApplicationFactory in integration/system tests if needed
public partial class Program { }
