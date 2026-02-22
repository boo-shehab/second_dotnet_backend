using TaskManager.Domain.Tasks.Entities;

namespace TaskManager.Domain.Tasks.Repositories
{
    public interface ITaskItemRepository
    {

        // get all tasks
        Task<IEnumerable<TaskItem>> GetAllAsync();

        // get a task by id
        Task<TaskItem> GetByIdAsync(Guid id);
        
        // add a new task
        Task AddAsync(TaskItem task);
        
        // update an existing task
        Task UpdateAsync(TaskItem task);
        
        // delete a task
        Task DeleteAsync(TaskItem task);
    }
}