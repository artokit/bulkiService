using BulkiService.Domain.Users.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BulkiService.Infrastructure.DataAccess.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(u => u.Id);
        
        builder.Property(u => u.Id)
            .HasDefaultValueSql("gen_random_uuid()")
            .HasColumnName("id");
        
        builder.Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("name");
        
        builder.Property(u => u.Surname)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("surname");
        
        builder.Property(u => u.Patronymic)
            .HasMaxLength(100)
            .HasColumnName("patronymic");
        
        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(255)
            .HasColumnName("email");
        
        builder.Property(u => u.HashedPassword)
            .IsRequired()
            .HasMaxLength(255)
            .HasColumnName("hashed_password");
        
        builder.HasIndex(u => u.Email)
            .IsUnique();
    }
}