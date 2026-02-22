using MediatR;
using TaskManager.Application.Common; 
using TaskManager.Domain.Tasks.Entities;
namespace TaskManager.Application.Features.Tasks.Commands;
// this is the "request" that the Handler will look for, it should take a json body with the Title of the new task
public record AddNewTaskCommand(string Title) : IRequest<Result<TaskItem>>;
