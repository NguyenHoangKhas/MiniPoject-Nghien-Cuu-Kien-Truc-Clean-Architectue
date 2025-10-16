using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyProject.Domain.Entities;

namespace MyProject.Application.Data.Configurations
{
    public class NewsConfiguration : IEntityTypeConfiguration<News>
    {
        public void Configure(EntityTypeBuilder<News> builder)
        {
            // Tên bảng
            builder.ToTable("News");

            // Khóa chính
            builder.HasKey(n => n.Id);

            // Thuộc tính Title
            builder.Property(n => n.Title)
                .IsRequired()
                .HasMaxLength(150);

            // Thuộc tính Content
            builder.Property(n => n.Content)
                .IsRequired();

            // Thuộc tính CreatedAt
            builder.Property(n => n.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()"); // tự động set khi insert

            // Quan hệ 1 - Nhiều: News thuộc về một Menu
            builder.HasOne(n => n.Menu)
                .WithMany(m => m.News)
                .HasForeignKey(n => n.MenuId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
