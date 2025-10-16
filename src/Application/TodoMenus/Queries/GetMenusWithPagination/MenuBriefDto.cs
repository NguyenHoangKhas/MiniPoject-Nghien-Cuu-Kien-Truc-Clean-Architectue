using AutoMapper;
using MyProject.Domain.Entities;

namespace MyProject.Application.DodoMenus.Queries.GetMenusWithPagination
{
    public class MenuBriefDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;

        private class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<Menu, MenuBriefDto>();
            }
        }
    }
}
