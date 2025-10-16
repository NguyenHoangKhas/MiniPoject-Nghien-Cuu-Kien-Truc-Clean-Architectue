using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.Common.Mappings;
using MyProject.Application.Common.Models;


namespace MyProject.Application.DodoMenus.Queries.GetMenusWithPagination
{
    public class GetMenusWithPaginationQueryHandler
        : IRequestHandler<GetMenusWithPaginationQuery, PaginatedList<MenuBriefDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetMenusWithPaginationQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PaginatedList<MenuBriefDto>> Handle(GetMenusWithPaginationQuery request, CancellationToken cancellationToken)
        {
            return await _context.Menus
                .OrderBy(m => m.Id)
                .ProjectTo<MenuBriefDto>(_mapper.ConfigurationProvider)
                .PaginatedListAsync(request.PageNumber, request.PageSize);
        }
    }
}
