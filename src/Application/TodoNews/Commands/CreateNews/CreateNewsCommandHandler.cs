using MediatR;
using MyProject.Application.Common.Interfaces;
using MyProject.Domain.Entities;

namespace MyProject.Application.TodoNews.Commands.CreateNews;

public class CreateNewsCommandHandler : IRequestHandler<CreateNewsCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateNewsCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateNewsCommand request, CancellationToken cancellationToken)
    {
        var entity = new News
        {
            Title = request.Title,
            Content = request.Content,
            MenuId = request.MenuId,
            CreatedAt = DateTime.UtcNow
        };

        _context.News.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
