using MediatR;

namespace MyProject.Application.DodoMenus.Commands.CreateMenu;

// Trả về Guid thay vì int
public record CreateMenuCommand(string Title, string Description) : IRequest<Guid>;
