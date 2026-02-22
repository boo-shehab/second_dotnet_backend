using TaskManager.Domain.Common;

namespace TaskManager.Domain.Tasks.Entities
{
    // TaskItem is an aggregate root in our domain, which means it is the main entity that represents a task and can have its own lifecycle and invariants. It inherits from AggregateRoot to get the Id property and any common behavior we might want to add later.
    public class TaskItem : AggregateRoot 
    {
        public string Title { get; private set; }
        public bool IsCompleted { get; private set; }

        // (Constructor)
        public TaskItem(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("لا يمكن إنشاء مهمة بدون عنوان!");

            Id = Guid.NewGuid(); // generate a new unique Id for this task
            Title = title;
            IsCompleted = false; 
        }

        // method to update the title of the task, with some basic validation
        public void UpdateTitle(string newTitle)
        {
            if (string.IsNullOrWhiteSpace(newTitle))
                throw new ArgumentException("العنوان الجديد لا يمكن أن يكون فارغاً!");
            
            Title = newTitle;
        }

        public void MarkAsCompleted()
        {
            IsCompleted = true;
        }
    }
}