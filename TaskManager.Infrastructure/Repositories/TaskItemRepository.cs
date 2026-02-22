using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Tasks.Entities;
using TaskManager.Domain.Tasks.Repositories;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Repositories
{
    public class TaskItemRepository : ITaskItemRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskItemRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // get all tasks
        public async Task<IEnumerable<TaskItem>> GetAllAsync()
        {
            // this will retrieve all tasks from the database using Entity Framework's ToListAsync method, which executes the query and returns the results as a list
            return await _context.Tasks.ToListAsync();
        }

        // get a task by id
        public async Task<TaskItem?> GetByIdAsync(Guid id)
        {
            return await _context.Tasks.FindAsync(id);
        }

        // update an existing task
        public async Task UpdateAsync(TaskItem task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync(); // save changes to the database after updating the task
        }

        // add a new task
        public async Task AddAsync(TaskItem task)
        {
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();
        }

        // delete a task
        public async Task DeleteAsync(TaskItem task)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }
        
    }
}