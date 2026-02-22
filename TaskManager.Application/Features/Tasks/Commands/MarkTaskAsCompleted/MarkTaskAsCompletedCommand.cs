using MediatR;
namespace TaskManager.Application.Features.Tasks.Commands;
using TaskManager.Application.Common; 
// this is the "request" that the Handler will look for
public record MarkTaskAsCompletedCommand(Guid TaskId) : IRequest<Result>;