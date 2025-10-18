

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YallaTalk.Models;

public partial class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.HasIndex(m => m.ChatId);

        builder.HasIndex(m => m.SenderId);

        builder.HasIndex(m => new { m.ChatId, m.DateSent, m.TimeSent });

        builder.Property(m => m.Content)
               .IsRequired()
               .HasMaxLength(2000);

        builder.Property(m => m.DateSent)
               .HasColumnType("date")
               .IsRequired();

        builder.Property(m => m.TimeSent)
               .HasColumnType("time")
               .IsRequired();

        builder.HasOne(m => m.Sender)
               .WithMany()
               .HasForeignKey(m => m.SenderId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

