using System.Data.Entity.ModelConfiguration;

using GinRummy.Domain.Entities.Friendships;

namespace GinRummy.Persistence.Configurations
{
    /// <summary>
    /// Maps the Friendship entity to the Friendship table of GinRummy_Dev. Entity Framework only reads and
    /// writes the table; the SQL scripts own its structure.
    /// </summary>
    internal class FriendshipConfiguration : EntityTypeConfiguration<Friendship>
    {
        /// <summary>
        /// Declares the table, the key and the column of every property.
        /// </summary>
        public FriendshipConfiguration()
        {
            ToTable("FriendShip");
            HasKey(friendship => friendship.FriendshipId);
            Property(friendship => friendship.FriendshipId).HasColumnName("friend_ship_id");
            Property(friendship => friendship.LowerPlayerAccountId).HasColumnName("player_a_id");
            Property(friendship => friendship.HigherPlayerAccountId).HasColumnName("player_b_id");
            HasRequired(friendship => friendship.LowerPlayerAccount)
                .WithMany()
                .HasForeignKey(friendship => friendship.LowerPlayerAccountId)
                .WillCascadeOnDelete(false);
            HasRequired(friendship => friendship.HigherPlayerAccount)
                .WithMany()
                .HasForeignKey(friendship => friendship.HigherPlayerAccountId)
                .WillCascadeOnDelete(false);
        }
    }
}
