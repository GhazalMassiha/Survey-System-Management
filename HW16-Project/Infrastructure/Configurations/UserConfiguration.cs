using HW16_Project.Domain.Entities;
using HW16_Project.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HW16_Project.Infrastructure.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Username)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.HasIndex(u => u.Username).IsUnique();

            builder.Property(u => u.Password)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(u => u.Role)
                   .HasConversion<string>()
                   .IsRequired();

            builder.Property(u => u.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()")
                   .ValueGeneratedOnAdd()
                   .Metadata.SetBeforeSaveBehavior(PropertySaveBehavior.Ignore);

            builder.HasMany(u => u.Votes)
                   .WithOne(v => v.User)
                   .HasForeignKey(v => v.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                  new User
                  {
                      Id = 1,
                      Username = "Admin1",
                      Password = "1234", 
                      Role = RoleEnum.Admin
                  },
                  new User
                  {
                      Id = 2,
                      Username = "User1",
                      Password = "1234",
                      Role = RoleEnum.User
                  }
            );

        }
    }
}
