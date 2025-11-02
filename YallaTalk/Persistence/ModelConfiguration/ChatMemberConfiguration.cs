

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YallaTalk.Models;


public class ChatMemberConfiguration : IEntityTypeConfiguration<ChatMember>
{
    public void Configure(EntityTypeBuilder<ChatMember> builder)
    {

        builder.HasIndex(cm => cm.ChatId);

        builder.HasIndex(cm => cm.UserId);
        
        // Index to quickly lookup members by LastReadMessageId when opening a chat
        builder.HasIndex(cm => cm.LastReadMessageId);
        
        builder.HasIndex(cm => new { cm.ChatId, cm.UserId })
                .IsUnique();

        builder.HasOne(cm => cm.User)
                .WithMany(u => u.ChatMembers)
                .HasForeignKey(cm => cm.UserId)
                .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cm => cm.Chat)
                .WithMany(c => c.ChatMembers)
                .HasForeignKey(cm => cm.ChatId)
                .OnDelete(DeleteBehavior.Cascade);
    }
}


