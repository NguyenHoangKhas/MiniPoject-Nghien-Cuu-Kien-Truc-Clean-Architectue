using MediatR;
using MyProject.Application.Common.Interfaces;
using MyProject.Domain.Events;
using Ardalis.GuardClauses;

namespace MyProject.Application.DodoMenus.Commands.DeleteMenu
{
    // Command định nghĩa yêu cầu xoá Menu theo Id
    public record DeleteMenuCommand(Guid Id) : IRequest;

    // Handler xử lý logic xoá Menu
    public class DeleteMenuCommandHandler : IRequestHandler<DeleteMenuCommand>
    {
        private readonly IApplicationDbContext _context;

        public DeleteMenuCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Handle(DeleteMenuCommand request, CancellationToken cancellationToken)
        {
            // Tìm Menu cần xoá
            var entity = await _context.Menus
                .FindAsync(new object[] { request.Id }, cancellationToken);

            Guard.Against.NotFound(request.Id, entity);

            // Xoá entity
            _context.Menus.Remove(entity);

            // Thêm Domain Event
            entity.AddDomainEvent(new MenusDeleteEvent(request.Id));

            // Lưu thay đổi
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
