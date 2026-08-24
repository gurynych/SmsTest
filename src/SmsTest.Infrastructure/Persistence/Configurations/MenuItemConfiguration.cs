using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmsTest.Domain.Menu;

namespace SmsTest.Infrastructure.Persistence.Configurations
{
    public sealed class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
    {
        public void Configure(EntityTypeBuilder<MenuItem> builder)
        {
            builder.ToTable("menu_items");

            builder.HasKey(m => m.Id);

            builder.Property(m => m.Id)
                .HasColumnName("id")
                .HasMaxLength(64)
                .ValueGeneratedNever();

            builder.Property(m => m.Article)
                .HasColumnName("article")
                .HasMaxLength(64)
                .IsRequired();

            builder.Property(m => m.Name)
                .HasColumnName("name")
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(m => m.Price)
                .HasColumnName("price")
                .HasColumnType("numeric(18,2)");

            builder.Property(m => m.IsWeighted)
                .HasColumnName("is_weighted");

            builder.Property(m => m.FullPath)
                .HasColumnName("full_path")
                .HasMaxLength(500);

            builder.Property(m => m.Barcodes)
                .HasColumnName("barcodes");
        }
    }
}
