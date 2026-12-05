using System.Data.Entity.ModelConfiguration;

using GinRummy.Domain.Entities.PlayerModeration.Sanctions;

namespace GinRummy.Persistence.Configurations
{
    internal class SanctionConfiguration : EntityTypeConfiguration<Sanction>
    {
        public SanctionConfiguration()
        {
            ToTable("Sanction");
            HasKey(sanction => sanction.SanctionId);
            Property(sanction => sanction.SanctionId).HasColumnName("sanction_id");
            Property(sanction => sanction.PlayerAccountId).HasColumnName("player_account_id");
            Property(sanction => sanction.WarningId).HasColumnName("warning_id");
            Property(sanction => sanction.ReasonKey)
                .HasColumnName("reason_key")
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(Sanction.ReasonKeyMaxLength);
            Property(sanction => sanction.MessageKey)
                .HasColumnName("message_key")
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(Sanction.MessageKeyMaxLength);
            Property(sanction => sanction.CreatedAt).HasColumnName("created_at");
            Property(sanction => sanction.StartsAt).HasColumnName("starts_at");
            Property(sanction => sanction.EndsAt).HasColumnName("ends_at");
        }
    }
}
