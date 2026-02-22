using MediatR;
using TaskManager.Domain.Tasks.Repositories;
using TaskManager.Application.Common;
using TaskManager.Domain.Tasks.Entities;


namespace TaskManager.Application.Features.Tasks.Commands
{
    public class AddNewTaskHandler : IRequestHandler<AddNewTaskCommand, Result<TaskItem>>
    {
        private readonly ITaskItemRepository _repository;

        // 1. (Dependency Injection)
        public AddNewTaskHandler(ITaskItemRepository repository)
        {
            _repository = repository;
        }

        // 2. the main function that MediatR will call and execute
        public async Task<Result<TaskItem>> Handle(AddNewTaskCommand request, CancellationToken cancellationToken)
        {
            var newTask = new Domain.Tasks.Entities.TaskItem(request.Title);
            await _repository.AddAsync(newTask);
            
            // return a success result with the new task data
            return Result<TaskItem>.Success(newTask);
        }
    }
}