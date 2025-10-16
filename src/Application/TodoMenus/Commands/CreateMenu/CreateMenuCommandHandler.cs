using MediatR;
using MyProject.Application.Common.Interfaces;
using MyProject.Domain.Entities;

namespace MyProject.Application.DodoMenus.Commands.CreateMenu;

public class CreateMenuCommandHandler : IRequestHandler<CreateMenuCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateMenuCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateMenuCommand request, CancellationToken cancellationToken)
    {
        var entity = new Menu
        {
            Title = request.Title,
            Description = request.Description
        };

        _context.Menus.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id; // Bây giờ là Guid
    }
}
