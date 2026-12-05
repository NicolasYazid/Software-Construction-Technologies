using System.Data.Entity.ModelConfiguration;

using GinRummy.Domain.Entities.Gameplay.MatchSessions;

namespace GinRummy.Persistence.Configurations
{
    /// <summary>
    /// Maps the MatchSession entity to the MatchSession table of GinRummy_Dev. Entity Framework only reads and
    /// writes the table; the SQL scripts own its structure. The deck and the discard pile are JSON columns
    /// that the driver returns as text, so they map as plain strings.
    /// </summary>
    internal class MatchSessionConfiguration : EntityTypeConfiguration<MatchSession>
    {
        /// <summary>
        /// Declares the table, the key and the column of every property.
        /// </summary>
        public MatchSessionConfiguration()
        {
            ToTable("MatchSession");
            HasKey(matchSession => matchSession.MatchSessionId);
            Property(matchSession => matchSession.MatchSessionId).HasColumnName("match_session_id");
            Property(matchSession => matchSession.MatchStateName)
                .HasColumnName("match_state")
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(MatchSession.MatchStateNameMaxLength);
            Property(matchSession => matchSession.DeckState).HasColumnName("deck_state");
            Property(matchSession => matchSession.DiscardPileState).HasColumnName("discard_pile_state");
            Property(matchSession => matchSession.CurrentTurn).HasColumnName("current_turn");
            Property(matchSession => matchSession.StartedAt).HasColumnName("started_at");
            Property(matchSession => matchSession.EndedAt).HasColumnName("ended_at");
            Ignore(matchSession => matchSession.MatchState);

            // The turn stays a plain number because the table points to MatchParticipant and the participants point back to the match.
            // Mapping both directions would make the inserts circular.
            HasMany(matchSession => matchSession.Participants)
                .WithRequired()
                .HasForeignKey(participant => participant.MatchSessionId)
                .WillCascadeOnDelete(false);
        }
    }
}
