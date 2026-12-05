using System.Data.Entity.ModelConfiguration;

using GinRummy.Domain.Entities.PlayerModeration.Sanctions;

namespace GinRummy.Persistence.Configurations
{
    internal class PermanentBanConfiguration : EntityTypeConfiguration<PermanentBan>
    {
        public PermanentBanConfiguration()
        {
            ToTable("PermanentBan");
            HasKey(permanentBan => permanentBan.PermanentBanId);
            Property(permanentBan => permanentBan.PermanentBanId).HasColumnName("permanent_ban_id");
            Property(permanentBan => permanentBan.PlayerAccountId).HasColumnName("player_account_id");
            Property(permanentBan => permanentBan.SanctionId).HasColumnName("sanction_id");
            Property(permanentBan => permanentBan.ReasonKey)
                .HasColumnName("reason_key")
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(PermanentBan.ReasonKeyMaxLength);
            Property(permanentBan => permanentBan.MessageKey)
                .HasColumnName("message_key")
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(PermanentBan.MessageKeyMaxLength);
            Property(permanentBan => permanentBan.CreatedAt).HasColumnName("created_at");
        }
    }
}
