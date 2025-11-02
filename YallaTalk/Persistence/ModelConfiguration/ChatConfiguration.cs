using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YallaTalk.Models;

public class ChatConfiguration : IEntityTypeConfiguration<Chat>
{
    public void Configure(EntityTypeBuilder<Chat> builder)
    {
        // Index on LastMessageId for fast chat-list queries
        builder.HasIndex(c => c.LastMessageId);

     // Explicit relation for LastMessage -> Message using LastMessageId FK
     builder.HasOne(c => c.LastMessage)
         .WithMany()
         .HasForeignKey(c => c.LastMessageId)
         .OnDelete(DeleteBehavior.SetNull);

     builder.HasMany(c => c.ChatMembers)
         .WithOne(cm => cm.Chat)
         .HasForeignKey(cm => cm.ChatId)
         .OnDelete(DeleteBehavior.Cascade);

     builder.HasMany(c => c.Messages)
         .WithOne(m => m.Chat)
         .HasForeignKey(m => m.ChatId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}
