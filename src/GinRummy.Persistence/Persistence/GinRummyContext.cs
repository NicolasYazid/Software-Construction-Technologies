using System.Data.Entity;

using GinRummy.Domain.Entities.AccountProtection;
using GinRummy.Domain.Entities.Authentication;
using GinRummy.Domain.Entities.DirectDuel;
using GinRummy.Domain.Entities.Friendships;
using GinRummy.Domain.Entities.Gameplay;
using GinRummy.Domain.Entities.PlayerCareer;
using GinRummy.Domain.Entities.PlayerCustomization;
using GinRummy.Domain.Entities.PlayerModeration;
using GinRummy.Domain.Entities.PlayerPreferences;
using GinRummy.Domain.Entities.SocialCommunication;
using GinRummy.Persistence.Configurations;

namespace GinRummy.Persistence.Persistence
{
    /// <summary>
    /// Entity Framework 6 context for GinRummy_Dev. Maps the Domain's POCO entities
    /// against the tables the SQL scripts already created; EF never creates or
    /// migrates the schema.
    /// </summary>
    public class GinRummyContext : DbContext
    {
        /// <summary>
        /// Disables EF's automatic database initializer, because GinRummy_Dev was
        /// created by the team's own SQL scripts, not by Entity Framework.
        /// </summary>
        static GinRummyContext()
        {
            Database.SetInitializer<GinRummyContext>(null);
        }

        /// <summary>
        /// Opens the context against the connection string of the given name, read
        /// from the calling application's configuration file. Related entities are loaded
        /// only when a query asks for them with Include.
        /// </summary>
        /// <param name="connectionStringName">Name of the entry in App.config.</param>
        public GinRummyContext(string connectionStringName)
            : base(connectionStringName)
        {
            // Navigation properties load only through Include.
            // Lazy loading would run queries after the unit of work disposed the context, and a proxy is a type WCF cannot serialize.
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;
        }

        /// <summary>
        /// Gets the PlayerPreferences set.
        /// </summary>
        public DbSet<PlayerPreferences> PlayerPreferences
        {
            get { return Set<PlayerPreferences>(); }
        }

        /// <summary>
        /// Gets the PlayerAccount set.
        /// </summary>
        public DbSet<PlayerAccount> PlayerAccounts
        {
            get { return Set<PlayerAccount>(); }
        }

        /// <summary>
        /// Gets the PlayerProfile set.
        /// </summary>
        public DbSet<PlayerProfile> PlayerProfiles
        {
            get { return Set<PlayerProfile>(); }
        }

        /// <summary>
        /// Gets the PlayerStats set.
        /// </summary>
        public DbSet<PlayerStats> PlayerStats
        {
            get { return Set<PlayerStats>(); }
        }

        /// <summary>
        /// Gets the SocialMedia set.
        /// </summary>
        public DbSet<SocialMedia> SocialMedias
        {
            get { return Set<SocialMedia>(); }
        }

        /// <summary>
        /// Gets the VerificationCode set.
        /// </summary>
        public DbSet<VerificationCode> VerificationCodes
        {
            get { return Set<VerificationCode>(); }
        }

        /// <summary>
        /// Gets the Email set.
        /// </summary>
        public DbSet<Email> Emails
        {
            get { return Set<Email>(); }
        }

        /// <summary>
        /// Gets the FriendRequest set.
        /// </summary>
        public DbSet<FriendRequest> FriendRequests
        {
            get { return Set<FriendRequest>(); }
        }

        /// <summary>
        /// Gets the Friendship set.
        /// </summary>
        public DbSet<Friendship> Friendships
        {
            get { return Set<Friendship>(); }
        }

        /// <summary>
        /// Gets the Report set.
        /// </summary>
        public DbSet<Report> Reports
        {
            get { return Set<Report>(); }
        }

        /// <summary>
        /// Gets the Warning set.
        /// </summary>
        public DbSet<Warning> Warnings
        {
            get { return Set<Warning>(); }
        }

        public DbSet<Sanction> Sanctions
        {
            get { return Set<Sanction>(); }
        }

        public DbSet<PermanentBan> PermanentBans
        {
            get { return Set<PermanentBan>(); }
        }

        /// <summary>
        /// Gets the Ban set.
        /// </summary>
        public DbSet<Ban> Bans
        {
            get { return Set<Ban>(); }
        }

        /// <summary>
        /// Gets the Message set.
        /// </summary>
        public DbSet<Message> Messages
        {
            get { return Set<Message>(); }
        }

        /// <summary>
        /// Gets the ProhibitedWord set.
        /// </summary>
        public DbSet<ProhibitedWord> ProhibitedWords
        {
            get { return Set<ProhibitedWord>(); }
        }

        /// <summary>
        /// Gets the Locale set.
        /// </summary>
        public DbSet<Locale> Locales
        {
            get { return Set<Locale>(); }
        }

        /// <summary>
        /// Gets the Rank set.
        /// </summary>
        public DbSet<Rank> Ranks
        {
            get { return Set<Rank>(); }
        }

        /// <summary>
        /// Gets the ReasonBan set.
        /// </summary>
        public DbSet<ReasonBan> ReasonBans
        {
            get { return Set<ReasonBan>(); }
        }

        /// <summary>
        /// Gets the GuestSession set.
        /// </summary>
        public DbSet<GuestSession> GuestSessions
        {
            get { return Set<GuestSession>(); }
        }

        /// <summary>
        /// Gets the MatchSession set.
        /// </summary>
        public DbSet<MatchSession> MatchSessions
        {
            get { return Set<MatchSession>(); }
        }

        /// <summary>
        /// Gets the MatchParticipant set.
        /// </summary>
        public DbSet<MatchParticipant> MatchParticipants
        {
            get { return Set<MatchParticipant>(); }
        }

        /// <summary>
        /// Gets the Challenge set.
        /// </summary>
        public DbSet<Challenge> Challenges
        {
            get { return Set<Challenge>(); }
        }

        /// <summary>
        /// Gets the MatchHistory set.
        /// </summary>
        public DbSet<MatchHistory> MatchHistories
        {
            get { return Set<MatchHistory>(); }
        }

        /// <summary>
        /// Registers one configuration per entity. The translation tables (RankLocale,
        /// ReasonBanLocale and ProhibitedWordLocale) have no set of
        /// their own because they are always reached through their parent.
        /// </summary>
        /// <param name="modelBuilder">Builder EF uses to configure the model.</param>
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new BanConfiguration());
            modelBuilder.Configurations.Add(new ChallengeConfiguration());
            modelBuilder.Configurations.Add(new EmailConfiguration());
            modelBuilder.Configurations.Add(new FriendRequestConfiguration());
            modelBuilder.Configurations.Add(new FriendshipConfiguration());
            modelBuilder.Configurations.Add(new MatchHistoryConfiguration());
            modelBuilder.Configurations.Add(new MatchParticipantConfiguration());
            modelBuilder.Configurations.Add(new MatchSessionConfiguration());
            modelBuilder.Configurations.Add(new GuestSessionConfiguration());
            modelBuilder.Configurations.Add(new LocaleConfiguration());
            modelBuilder.Configurations.Add(new PermanentBanConfiguration());
            modelBuilder.Configurations.Add(new MessageConfiguration());
            modelBuilder.Configurations.Add(new PlayerPreferencesConfiguration());
            modelBuilder.Configurations.Add(new PlayerAccountConfiguration());
            modelBuilder.Configurations.Add(new PlayerProfileConfiguration());
            modelBuilder.Configurations.Add(new PlayerStatsConfiguration());
            modelBuilder.Configurations.Add(new ProhibitedWordConfiguration());
            modelBuilder.Configurations.Add(new ProhibitedWordLocaleConfiguration());
            modelBuilder.Configurations.Add(new RankConfiguration());
            modelBuilder.Configurations.Add(new RankLocaleConfiguration());
            modelBuilder.Configurations.Add(new ReasonBanConfiguration());
            modelBuilder.Configurations.Add(new ReasonBanLocaleConfiguration());
            modelBuilder.Configurations.Add(new ReportConfiguration());
            modelBuilder.Configurations.Add(new SanctionConfiguration());
            modelBuilder.Configurations.Add(new SocialMediaConfiguration());
            modelBuilder.Configurations.Add(new VerificationCodeConfiguration());
            modelBuilder.Configurations.Add(new WarningConfiguration());
        }
    }
}
