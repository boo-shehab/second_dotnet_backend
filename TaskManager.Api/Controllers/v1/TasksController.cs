using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Features.Tasks.Commands;
using TaskManager.Application.Common; 
using TaskManager.Application.Features.Tasks.Queries.GetAllTasks;
namespace TaskManager.Api.Controllers.v1
{
    public class TasksController : BaseApiController
    {
        [HttpPut("{id}/complete")]
        public async Task<IActionResult> CompleteTask(Guid id)
        {
            // 1. send the command to the MediatR pipeline
            var result = await Mediator.Send(new MarkTaskAsCompletedCommand(id));

            // 2. check the result and return the appropriate response
            if (result.IsSuccess)
            {
                return Ok(new { message = "the task has been completed successfully!" });
            }

            // if we are here, it means there was an error, we can return a bad request with the error message
            return BadRequest(new { error = result.Error });
        }
    
        [HttpPost]
        public async Task<IActionResult> AddNewTask([FromBody] AddNewTaskCommand command)
        {
            var result = await Mediator.Send(command);
            
            if (result.IsSuccess)
            {
                return Ok(new { message = "the task has been added successfully!", Task = result.Data });
            }

            return BadRequest(new { error = result.Error });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTasks()
        {
            var result = await Mediator.Send(new GetAllTasksQuery());
            
            if (result.IsSuccess)
            {
                return Ok(result.Data); 
            }

            return BadRequest(new { error = result.Error });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(Guid id)
        {
            var result = await Mediator.Send(new DeleteTaskCommand(id));
            
            if (result.IsSuccess)
            {
                return Ok(new { message = "the task has been deleted successfully!" });
            }

            return BadRequest(new { error = result.Error });
        }
    }

}