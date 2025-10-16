namespace MyProject.Domain.Entities
{
    public class News: BaseEntity   
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign key
        public Guid MenuId { get; set; }
        public Menu Menu { get; set; } = null!; // Navigation property
    }
}
