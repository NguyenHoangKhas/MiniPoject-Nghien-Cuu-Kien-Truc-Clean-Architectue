using MediatR;

namespace MyProject.Application.TodoNews.Commands.CreateNews;

public record CreateNewsCommand(string Title, string Content, Guid MenuId) : IRequest<Guid>;
