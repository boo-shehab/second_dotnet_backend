using MediatR;
using TaskManager.Domain.Tasks.Repositories;
using TaskManager.Application.Common;
using TaskManager.Domain.Tasks.Entities;
using TaskManager.Application.Features.Tasks.Commands;

namespace TaskManager.Application.Features.Tasks.Handlers
{

    public class DeleteTaskHandler : IRequestHandler<DeleteTaskCommand, Result>
    {
        private readonly ITaskItemRepository _repository;

        public DeleteTaskHandler(ITaskItemRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
        {
            var task = await _repository.GetByIdAsync(request.TaskId);
            if (task == null)
            {
                return Result.Failure("Task not found.");
            }

            await _repository.DeleteAsync(task);
            return Result.Success();
        }
    }
}