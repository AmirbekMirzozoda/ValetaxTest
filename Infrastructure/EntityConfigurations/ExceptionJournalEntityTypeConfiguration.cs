using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfigurations;

public class ExceptionJournalEntityTypeConfiguration : IEntityTypeConfiguration<ExceptionJournal>
{
    public void Configure(EntityTypeBuilder<ExceptionJournal> builder)
    {
        builder.ToTable("exception_journals", "public");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        
        builder.Property(x => x.EventId).HasColumnName("event_id").ValueGeneratedOnAdd();
        builder.Property(x => x.Type).HasColumnName("type").IsRequired();
        builder.Property(x => x.Message).HasColumnName("message");
        builder.Property(x => x.StackTrace).HasColumnName("stack_trace");
        builder.Property(x => x.RequestPath).HasColumnName("request_path");
        builder.Property(x => x.QueryParams).HasColumnName("query_params");
        builder.Property(x => x.BodyParams).HasColumnName("body_params");
        builder.Property(x => x.ResponseStatus).HasColumnName("response_status");

        builder.Property(x => x.CreatedAt).HasColumnName("created_at")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
    }
}