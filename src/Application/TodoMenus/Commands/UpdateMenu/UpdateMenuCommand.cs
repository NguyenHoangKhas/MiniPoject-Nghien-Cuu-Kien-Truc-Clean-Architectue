using MediatR;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.Common.Exceptions;
using MyProject.Domain.Entities;
using MyProject.Domain.Events;

namespace MyProject.Application.TodoMenus.Commands.UpdateMenu;

public record UpdateMenuCommand(Guid Id, string Title, string Description) : IRequest;

public class UpdateMenuCommandHandler : IRequestHandler<UpdateMenuCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateMenuCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateMenuCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Menus.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity is null)
            throw new NotFoundException(nameof(Menu), request.Id.ToString());

        // ✅ Cập nhật dữ liệu
        entity.Title = request.Title;
        entity.Description = request.Description;

        // ✅ Thêm domain event
        entity.AddDomainEvent(new MenuUpdatedEvent(entity));

        await _context.SaveChangesAsync(cancellationToken);
    }
}
