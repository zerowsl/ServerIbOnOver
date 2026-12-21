using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServerOver.Models.Cards.Message;

namespace ServerOver.Persistence.Configurations.Cards.Message;

public class ComandMessageDataConfigurations : IEntityTypeConfiguration<ComandMessageData>
{
    public void Configure(EntityTypeBuilder<ComandMessageData> builder)
    {
        builder.HasKey(x => x.Id);
        var i = 0;
        builder.Property(x => x.Id).HasColumnOrder(++i);
        builder.Property(x => x.MessageSettingId).HasColumnOrder(++i);
        builder.Property(x => x.Type).HasColumnOrder(++i);
        builder.Property(x => x.StartMessageId).HasColumnOrder(++i);
        builder.Property(x => x.StartMessageText).HasColumnOrder(++i);
        builder.Property(x => x.UpMessageId).HasColumnOrder(++i);
        builder.Property(x => x.UpMessageText).HasColumnOrder(++i);
        builder.Property(x => x.DownMessageId).HasColumnOrder(++i);
        builder.Property(x => x.DownMessageText).HasColumnOrder(++i);
        builder.Property(x => x.LeftMessageId).HasColumnOrder(++i);
		builder.Property(x => x.LeftMessageText).HasColumnOrder(++i);
        builder.Property(x => x.RightMessageId).HasColumnOrder(++i);
        builder.Property(x => x.RightMessageText).HasColumnOrder(++i);
        builder.Property(x => x.EndMessageId).HasColumnOrder(++i);
        builder.Property(x => x.EndMessageText).HasColumnOrder(++i);
    }
}