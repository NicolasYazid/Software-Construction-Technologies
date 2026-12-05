using System.Data.Entity.ModelConfiguration;

using GinRummy.Domain.Entities.Gameplay.MatchSessions;

namespace GinRummy.Persistence.Configurations
{
    /// <summary>
    /// Maps the MatchParticipant entity to the MatchParticipant table of GinRummy_Dev. Entity Framework only reads and
    /// writes the table; the SQL scripts own its structure. The hand is a JSON column that the driver returns
    /// as text, so it maps as a plain string. The score lives in the column that keeps the name puntuation.
    /// </summary>
    internal class MatchParticipantConfiguration : EntityTypeConfiguration<MatchParticipant>
    {
        /// <summary>
        /// Declares the table, the key and the column of every property.
        /// </summary>
        public MatchParticipantConfiguration()
        {
            ToTable("MatchParticipant");
            HasKey(participant => participant.MatchParticipantId);
            Property(participant => participant.MatchParticipantId).HasColumnName("match_participant_id");
            Property(participant => participant.MatchSessionId).HasColumnName("match_session_id");
            Property(participant => participant.PlayerAccountId).HasColumnName("player_account_id");
            Property(participant => participant.GuestSessionId).HasColumnName("guest_session_id");
            Property(participant => participant.CardsInHand).HasColumnName("cards_in_hand");
            Property(participant => participant.Score).HasColumnName("puntuation");
            Ignore(participant => participant.IsGuest);
            HasOptional(participant => participant.PlayerAccount).WithMany().HasForeignKey(participant => participant.PlayerAccountId)
                .WillCascadeOnDelete(false);
            HasOptional(participant => participant.GuestSession).WithMany().HasForeignKey(participant => participant.GuestSessionId)
                .WillCascadeOnDelete(false);
        }
    }
}
