using MediatR;
using TaskManager.Domain.Tasks.Repositories;
using TaskManager.Domain.Tasks.Entities;
using TaskManager.Application.Common;

namespace TaskManager.Application.Features.Tasks.Queries.GetAllTasks
{

public class GetAllTasksHandler : IRequestHandler<GetAllTasksQuery, Result<IEnumerable<TaskItem>>>
{
    private readonly ITaskItemRepository _repository;

    public GetAllTasksHandler(ITaskItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<IEnumerable<TaskItem>>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
    {

        
        var tasks = await _repository.GetAllAsync();
        
        return Result<IEnumerable<TaskItem>>.Success(tasks);
    }
}
}