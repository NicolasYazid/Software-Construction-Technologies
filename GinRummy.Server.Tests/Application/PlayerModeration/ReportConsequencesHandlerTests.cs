using System;
using System.Linq;

using GinRummy.Application.UseCases.DirectDuel;
using GinRummy.Application.UseCases.Gameplay;
using GinRummy.Application.UseCases.PlayerModeration;
using GinRummy.Domain.Entities.Gameplay.Cards;
using GinRummy.Domain.Entities.PlayerModeration.Reports;
using GinRummy.Domain.Entities.PlayerModeration.Sanctions;
using GinRummy.Domain.Entities.SocialCommunication;
using GinRummy.Server.Tests.Application.Gameplay;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Application.PlayerModeration
{
    [TestFixture]
    public class ReportConsequencesHandlerTests
    {
        private const int ReporterId = 1;
        private const int ReportedId = 2;
        private const int ReporterPublicTag = 1001;
        private const int ReportedPublicTag = 1002;
        private const int ReportId = 3;
        private const string ReportedContent = "Good game";

        private static readonly DateTime s_moment = new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc);

        private FakePlayerModerationAnnouncer _fakePlayerModerationAnnouncer;
        private FakeRoundAnnouncer _fakeRoundAnnouncer;
        private BannedPlayerAccounts _bannedPlayerAccounts;
        private PlayRoundUseCase _playRoundUseCase;
        private ReportConsequencesHandler _reportConsequencesHandler;

        [SetUp]
        public void SetUp()
        {
            _fakePlayerModerationAnnouncer = new FakePlayerModerationAnnouncer();
            _fakeRoundAnnouncer = new FakeRoundAnnouncer();
            _bannedPlayerAccounts = new BannedPlayerAccounts(Enumerable.Empty<int>());
            _playRoundUseCase = new PlayRoundUseCase(BuildRegistryWithMatch(), _fakeRoundAnnouncer, new FakeMatchRecorder());
            _reportConsequencesHandler = new ReportConsequencesHandler(
                _fakePlayerModerationAnnouncer,
                _bannedPlayerAccounts,
                _playRoundUseCase);
        }

        [Test]
        public void Test_Constructor_NullPlayerModerationAnnouncer_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(
                () => new ReportConsequencesHandler(null, _bannedPlayerAccounts, _playRoundUseCase));
        }

        [Test]
        public void Test_Constructor_NullBannedPlayerAccounts_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(
                () => new ReportConsequencesHandler(_fakePlayerModerationAnnouncer, null, _playRoundUseCase));
        }

        [Test]
        public void Test_Constructor_NullPlayRoundUseCase_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(
                () => new ReportConsequencesHandler(_fakePlayerModerationAnnouncer, _bannedPlayerAccounts, null));
        }

        [Test]
        public void Test_HandleWarningRecorded_RecordedReport_AnnouncesTheWarningToTheReportedPlayer()
        {
            _reportConsequencesHandler.HandleWarningRecorded(this, CreateReport());

            CollectionAssert.AreEqual(new[] { ReportedId }, _fakePlayerModerationAnnouncer.WarnedPlayerIds);
        }

        [Test]
        public void Test_HandleWarningRecorded_NullReport_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => _reportConsequencesHandler.HandleWarningRecorded(this, null));
        }

        [Test]
        public void Test_HandleSanctionRecorded_RecordedSanction_AnnouncesTheSanctionToThePlayer()
        {
            _reportConsequencesHandler.HandleSanctionRecorded(this, CreateSanction());

            CollectionAssert.AreEqual(new[] { ReportedId }, _fakePlayerModerationAnnouncer.SanctionedPlayerIds);
        }

        [Test]
        public void Test_HandleSanctionRecorded_NullSanction_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => _reportConsequencesHandler.HandleSanctionRecorded(this, null));
        }

        [Test]
        public void Test_HandlePermanentBanRecorded_RecordedBan_BansThePlayerAccount()
        {
            _reportConsequencesHandler.HandlePermanentBanRecorded(this, CreatePermanentBan());

            Assert.IsTrue(_bannedPlayerAccounts.IsBanned(ReportedId));
        }

        [Test]
        public void Test_HandlePermanentBanRecorded_PlayerInMatch_AnnouncesThatTheOpponentLeft()
        {
            _reportConsequencesHandler.HandlePermanentBanRecorded(this, CreatePermanentBan());

            CollectionAssert.AreEqual(new[] { ReporterId }, _fakeRoundAnnouncer.LeftPlayerIds);
        }

        [Test]
        public void Test_HandlePermanentBanRecorded_RecordedBan_AnnouncesTheBanToThePlayer()
        {
            _reportConsequencesHandler.HandlePermanentBanRecorded(this, CreatePermanentBan());

            CollectionAssert.AreEqual(new[] { ReportedId }, _fakePlayerModerationAnnouncer.BannedPlayerIds);
        }

        [Test]
        public void Test_HandlePermanentBanRecorded_NullPermanentBan_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => _reportConsequencesHandler.HandlePermanentBanRecorded(this, null));
        }

        private static MatchRegistry BuildRegistryWithMatch()
        {
            MatchRegistry matchRegistry = new MatchRegistry(StandardDeck.CreateOrdered);
            matchRegistry.Start(
                new DuelPlayer(ReporterId, "Reporter", ReporterPublicTag),
                new DuelPlayer(ReportedId, "Reported", ReportedPublicTag));

            return matchRegistry;
        }

        private static Report CreateReport()
        {
            ReportedMessage reportedMessage = new ReportedMessage(ReportedContent, s_moment, MessageChannel.Match);

            return new Report(ReporterId, ReportedId, reportedMessage);
        }

        private static Sanction CreateSanction()
        {
            Warning warning = new Warning(ReportedId, ReportId, s_moment);

            return new Sanction(warning, MessageChannel.Match, SanctionSchedule.ScheduleAfter(s_moment, null));
        }

        private static PermanentBan CreatePermanentBan()
        {
            return new PermanentBan(CreateSanction(), s_moment);
        }
    }
}
