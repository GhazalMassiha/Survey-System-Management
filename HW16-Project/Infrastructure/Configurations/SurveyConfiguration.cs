using HW16_Project.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HW16_Project.Infrastructure.Configurations
{
    public class SurveyConfiguration : IEntityTypeConfiguration<Survey>
    {
        public void Configure(EntityTypeBuilder<Survey> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(s => s.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()")
                   .ValueGeneratedOnAdd()
                   .Metadata.SetBeforeSaveBehavior(PropertySaveBehavior.Ignore);

            builder.HasMany(s => s.Questions)
                   .WithOne(q => q.Survey)
                   .HasForeignKey(q => q.SurveyId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                  new Survey
                  {
                      Id = 1,
                      Title = "Customer Satisfaction Survey",
                  }
                  );

        }
    }
}
