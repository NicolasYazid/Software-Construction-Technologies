using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

using GinRummy.Domain.Entities.PlayerCareer.Statistics;

namespace GinRummy.Persistence.Configurations
{
    internal class PlayerStatisticsConfiguration : EntityTypeConfiguration<PlayerStatistics>
    {
        public PlayerStatisticsConfiguration()
        {
            ToTable("PlayerStats");
            HasKey(playerStatistics => playerStatistics.PlayerAccountId);
            Property(playerStatistics => playerStatistics.PlayerAccountId)
                .HasColumnName("player_account_id")
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(playerStatistics => playerStatistics.Wins).HasColumnName("wins");
            Property(playerStatistics => playerStatistics.Losses).HasColumnName("losses");
            Property(playerStatistics => playerStatistics.Score).HasColumnName("score");
            Property(playerStatistics => playerStatistics.MatchesPlayed)
                .HasColumnName("matches_played")
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Computed);
            Ignore(playerStatistics => playerStatistics.WinRate);
        }
    }
}
