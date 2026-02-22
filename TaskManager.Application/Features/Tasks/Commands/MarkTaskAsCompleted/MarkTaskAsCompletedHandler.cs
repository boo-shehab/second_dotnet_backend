using MediatR;
using TaskManager.Domain.Tasks.Repositories;
using TaskManager.Domain.Tasks.Entities;
using TaskManager.Application.Common;

namespace TaskManager.Application.Features.Tasks.Commands
{
    public class MarkTaskAsCompletedHandler : IRequestHandler<MarkTaskAsCompletedCommand, Result>
    {
        private readonly ITaskItemRepository _repository;

        // 1. (Dependency Injection)
        public MarkTaskAsCompletedHandler(ITaskItemRepository repository)
        {
            _repository = repository;
        }


        // 2. the main function that MediatR will call and execute
        public async Task<Result> Handle(MarkTaskAsCompletedCommand request, CancellationToken cancellationToken)
    {
        var task = await _repository.GetByIdAsync(request.TaskId);
        
        if (task == null)
        {
            // if the task with the given ID doesn't exist, return a failure result with an error message
            return Result.Failure("Task not found 🔍");
        }

        task.MarkAsCompleted();
        await _repository.UpdateAsync(task);
        
        return Result.Success();
    }
    }
}