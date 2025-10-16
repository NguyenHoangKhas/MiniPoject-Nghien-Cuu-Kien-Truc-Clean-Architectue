using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyProject.Domain.Entities;

namespace MyProject.Application.Data.Configurations
{
    public class MenuConfiguration : IEntityTypeConfiguration<Menu>
    {
        public void Configure(EntityTypeBuilder<Menu> builder)
        {
            // Tên bảng trong database
            builder.ToTable("Menus");

            // Khóa chính
            builder.HasKey(m => m.Id);

            // Thuộc tính Title
            builder.Property(m => m.Title)
                .IsRequired()
                .HasMaxLength(100);

            // Thuộc tính Description
            builder.Property(m => m.Description)
                .HasMaxLength(500);

            // Quan hệ 1 - Nhiều: Menu có nhiều News
            builder.HasMany(m => m.News)
                .WithOne(n => n.Menu)           // navigation property trong News
                .HasForeignKey(n => n.MenuId)   // khóa ngoại trong News
                .OnDelete(DeleteBehavior.Cascade); // nếu xóa Menu thì xóa luôn News
        }
    }
}
