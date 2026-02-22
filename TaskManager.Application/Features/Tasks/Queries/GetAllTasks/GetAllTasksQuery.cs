
namespace TaskManager.Application.Features.Tasks.Queries.GetAllTasks
{
    using MediatR;
    using TaskManager.Application.Common; 
    using TaskManager.Domain.Tasks.Entities; 

    // this is the "request" that the Handler will look for, it doesn't need to take any parameters since we just want to get all tasks
    public record GetAllTasksQuery() : IRequest<Result<IEnumerable<TaskItem>>>;
}