using System.Data.Entity.ModelConfiguration;

using GinRummy.Domain.Entities.Gameplay.MatchHistories;

namespace GinRummy.Persistence.Configurations
{
    /// <summary>
    /// Maps the MatchHistory entity to the MatchHistory table of GinRummy_Dev. Entity Framework only reads and
    /// writes the table; the SQL scripts own its structure. The result of the match lives in the column
    /// match_result, where 1 means that the player won.
    /// </summary>
    internal class MatchHistoryConfiguration : EntityTypeConfiguration<MatchHistory>
    {
        /// <summary>
        /// Declares the table, the key and the column of every property.
        /// </summary>
        public MatchHistoryConfiguration()
        {
            ToTable("MatchHistory");
            HasKey(history => history.MatchId);
            Property(history => history.MatchId).HasColumnName("match_id");
            Property(history => history.PlayerAccountId).HasColumnName("player_account_id");
            Property(history => history.OpponentId).HasColumnName("opponent_id");
            Property(history => history.HasWon).HasColumnName("match_result");
            Property(history => history.ScoreEarned).HasColumnName("score_earned");
            Property(history => history.PlayedAt).HasColumnName("played_at");
            HasRequired(history => history.PlayerAccount).WithMany().HasForeignKey(history => history.PlayerAccountId)
                .WillCascadeOnDelete(false);
            HasRequired(history => history.Opponent).WithMany().HasForeignKey(history => history.OpponentId)
                .WillCascadeOnDelete(false);
        }
    }
}
