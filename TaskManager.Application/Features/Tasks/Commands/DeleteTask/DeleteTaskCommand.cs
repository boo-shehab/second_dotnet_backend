using MediatR;
using TaskManager.Domain.Tasks.Entities;
using TaskManager.Application.Common;

namespace TaskManager.Application.Features.Tasks.Commands;
public record DeleteTaskCommand(Guid TaskId) : IRequest<Result>;