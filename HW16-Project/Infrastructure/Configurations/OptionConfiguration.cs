using HW16_Project.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HW16_Project.Infrastructure.Configurations
{
    public class OptionConfiguration : IEntityTypeConfiguration<Option>
    {
        public void Configure(EntityTypeBuilder<Option> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.Text)
                 .IsRequired()
                 .HasMaxLength(200);

            builder.Property(o => o.CreatedAt)
                .HasDefaultValueSql("GetUtcDate()")
                .ValueGeneratedOnAdd()
                .Metadata.SetBeforeSaveBehavior(PropertySaveBehavior.Ignore);

            builder.HasOne(o => o.Question)
                .WithMany(q => q.Options)
                .HasForeignKey(o => o.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(o => o.Votes)
                .WithOne(v => v.Option)
                .HasForeignKey(v => v.OptionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData
                (
                    new Option
                    {
                        Id = 1,
                        QuestionId = 1,
                        Text = "Very Satisfied",
                    },
                    new Option
                    {
                        Id = 2,
                        QuestionId = 1,
                        Text = "Satisfied",
                    },
                    new Option
                    {
                        Id = 3,
                        QuestionId = 1,
                        Text = "Neutral",
                    },
                    new Option
                    {
                        Id = 4,
                        QuestionId = 1,
                        Text = "Dissatisfied",
                    }
                );
        }
    }
}
