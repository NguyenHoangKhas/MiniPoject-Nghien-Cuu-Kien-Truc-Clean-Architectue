using AutoMapper;
using MyProject.Domain.Entities;

namespace MyProject.Application.Common.Models
{
    public class MenuDto
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;

        // Nếu bạn muốn, có thể thêm danh sách News tóm tắt (tuỳ nhu cầu)
        public List<string>? NewsTitles { get; init; }

        private class Mapping : Profile
        {
            public Mapping()
            {
                // Map từ Domain entity sang DTO
                CreateMap<Menu, MenuDto>()
                    .ForMember(dest => dest.NewsTitles,
                               opt => opt.MapFrom(src => src.News.Select(n => n.Title)));
            }
        }
    }
}
