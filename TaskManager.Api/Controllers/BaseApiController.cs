using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection; // check this for GetService method

namespace TaskManager.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")] // this will make the route like api/v1/tasks for the TasksController
    public abstract class BaseApiController : ControllerBase
    {
        private IMediator _mediator;

        // This property will lazily resolve the IMediator instance from the dependency injection container when it's first accessed
        protected IMediator Mediator => _mediator ??= HttpContext.RequestServices.GetService<IMediator>();
    }
}