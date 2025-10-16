// Domain/Entities/Menu.cs
namespace MyProject.Domain.Entities
{
    public class Menu: BaseEntity
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;

        // Navigation property: Menu có nhiều News
        public ICollection<News> News { get; set; } = new List<News>();
    }
}

// Domain/Entities/News.cs
