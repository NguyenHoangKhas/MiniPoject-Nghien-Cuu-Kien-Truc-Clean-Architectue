using MediatR;
using MyProject.Application.Common.Models;

namespace MyProject.Application.DodoMenus.Queries.GetMenusWithPagination
{
    public class GetMenusWithPaginationQuery : IRequest<PaginatedList<MenuBriefDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
