using System;

using GinRummy.Application.UseCases.DirectDuel;
using GinRummy.Application.UseCases.Gameplay;
using GinRummy.Domain.Entities.DirectDuel;
using GinRummy.Domain.Entities.Gameplay.Cards;
using GinRummy.Server.Tests.Application.Friendships;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Application.DirectDuel
{
    [TestFixture]
    public class ChallengeBoardTests
    {
        private const int ChallengerId = 1;
        private const int ChallengedId = 2;
        private const int ThirdPlayerId = 3;
        private const int FirstPublicTag = 1000;
        private const int GuestSessionId = 7;

        private static readonly DateTime s_startMoment = new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);

        [Test]
        public void Test_Post_ChallengeToOneself_ReturnsCannotChallengeSelf()
        {
            ChallengeBoard board = CreateBoard(new MatchRegistry(StandardDeck.CreateOrdered), new FakeClock(s_startMoment));
            DuelPlayer player = CreatePlayer(ChallengerId);

            ChallengePlayerResult challengePlayerResult = board.Post(CreateChallenge(player, player));

            Assert.AreEqual(ChallengePlayerResult.CannotChallengeSelf, challengePlayerResult);
        }

        [Test]
        public void Test_Post_SecondOpenChallenge_ReturnsAlreadyChallenging()
        {
            ChallengeBoard board = CreateBoard(new MatchRegistry(StandardDeck.CreateOrdered), new FakeClock(s_startMoment));
            board.Post(CreateChallenge(CreatePlayer(ChallengerId), CreatePlayer(ChallengedId)));

            ChallengePlayerResult challengePlayerResult = board.Post(
                CreateChallenge(CreatePlayer(ChallengerId), CreatePlayer(ThirdPlayerId)));

            Assert.AreEqual(ChallengePlayerResult.AlreadyChallenging, challengePlayerResult);
        }

        [Test]
        public void Test_Post_AfterOwnChallengeExpired_ReturnsDone()
        {
            FakeClock clock = new FakeClock(s_startMoment);
            ChallengeBoard board = CreateBoard(new MatchRegistry(StandardDeck.CreateOrdered), clock);
            board.Post(CreateChallenge(CreatePlayer(ChallengerId), CreatePlayer(ChallengedId)));
            clock.MoveForward(TimeSpan.FromMinutes(PendingChallenge.LifetimeMinutes));

            ChallengePlayerResult challengePlayerResult = board.Post(
                new PendingChallenge(CreatePlayer(ChallengerId), CreatePlayer(ThirdPlayerId), clock.UtcNow));

            Assert.AreEqual(ChallengePlayerResult.Done, challengePlayerResult);
        }

        [Test]
        public void Test_Post_ChallengedPlayerInRound_ReturnsOpponentBusy()
        {
            MatchRegistry matchRegistry = new MatchRegistry(StandardDeck.CreateOrdered);
            matchRegistry.Start(CreatePlayer(ChallengedId), CreatePlayer(ThirdPlayerId));
            ChallengeBoard board = CreateBoard(matchRegistry, new FakeClock(s_startMoment));

            ChallengePlayerResult challengePlayerResult = board.Post(
                CreateChallenge(CreatePlayer(ChallengerId), CreatePlayer(ChallengedId)));

            Assert.AreEqual(ChallengePlayerResult.OpponentBusy, challengePlayerResult);
        }

        [Test]
        public void Test_Post_CrossedChallenge_ReturnsConcurrentChallenge()
        {
            ChallengeBoard board = CreateBoard(new MatchRegistry(StandardDeck.CreateOrdered), new FakeClock(s_startMoment));
            board.Post(CreateChallenge(CreatePlayer(ChallengerId), CreatePlayer(ChallengedId)));

            ChallengePlayerResult challengePlayerResult = board.Post(
                CreateChallenge(CreatePlayer(ChallengedId), CreatePlayer(ChallengerId)));

            Assert.AreEqual(ChallengePlayerResult.ConcurrentChallenge, challengePlayerResult);
        }

        [Test]
        public void Test_Accept_PostedChallenge_StartsTheRound()
        {
            MatchRegistry matchRegistry = new MatchRegistry(StandardDeck.CreateOrdered);
            ChallengeBoard board = CreateBoard(matchRegistry, new FakeClock(s_startMoment));
            DuelPlayer challenger = CreatePlayer(ChallengerId);
            board.Post(CreateChallenge(challenger, CreatePlayer(ChallengedId)));

            board.Accept(ChallengedId, challenger.PublicTag, null, out ActiveMatch startedMatch);

            Assert.IsTrue(matchRegistry.IsPlaying(ChallengerId));
        }

        [Test]
        public void Test_Accept_ChallengeOfGuest_StartsTheRoundForTheGuest()
        {
            MatchRegistry matchRegistry = new MatchRegistry(StandardDeck.CreateOrdered);
            ChallengeBoard board = CreateBoard(matchRegistry, new FakeClock(s_startMoment));
            DuelPlayer guest = DuelPlayer.ForGuest(GuestSessionId, "Guest");
            board.Post(CreateChallenge(guest, CreatePlayer(ChallengedId)));

            board.Accept(ChallengedId, null, GuestSessionId, out ActiveMatch startedMatch);

            Assert.IsTrue(matchRegistry.IsPlaying(guest.Id));
        }

        [Test]
        public void Test_Accept_GuestWithTheNumberOfAnAccount_DoesNotTakeTheSeatOfTheAccount()
        {
            MatchRegistry matchRegistry = new MatchRegistry(StandardDeck.CreateOrdered);
            ChallengeBoard board = CreateBoard(matchRegistry, new FakeClock(s_startMoment));
            board.Post(CreateChallenge(DuelPlayer.ForGuest(ChallengerId, "Guest"), CreatePlayer(ChallengedId)));

            board.Accept(ChallengedId, null, ChallengerId, out ActiveMatch startedMatch);

            Assert.IsFalse(matchRegistry.IsPlaying(ChallengerId));
        }

        [Test]
        public void Test_Accept_CancelledChallenge_ReturnsChallengeExpired()
        {
            ChallengeBoard board = CreateBoard(new MatchRegistry(StandardDeck.CreateOrdered), new FakeClock(s_startMoment));
            DuelPlayer challenger = CreatePlayer(ChallengerId);
            board.Post(CreateChallenge(challenger, CreatePlayer(ChallengedId)));
            board.Cancel(ChallengerId);

            ChallengePlayerResult challengePlayerResult = board.Accept(
                ChallengedId,
                challenger.PublicTag,
                null,
                out ActiveMatch startedMatch);

            Assert.AreEqual(ChallengePlayerResult.ChallengeExpired, challengePlayerResult);
        }

        [Test]
        public void Test_Accept_ChallengerInRound_ReturnsOpponentBusy()
        {
            MatchRegistry matchRegistry = new MatchRegistry(StandardDeck.CreateOrdered);
            ChallengeBoard board = CreateBoard(matchRegistry, new FakeClock(s_startMoment));
            DuelPlayer challenger = CreatePlayer(ChallengerId);
            board.Post(CreateChallenge(challenger, CreatePlayer(ChallengedId)));
            matchRegistry.Start(challenger, CreatePlayer(ThirdPlayerId));

            ChallengePlayerResult challengePlayerResult = board.Accept(
                ChallengedId,
                challenger.PublicTag,
                null,
                out ActiveMatch startedMatch);

            Assert.AreEqual(ChallengePlayerResult.OpponentBusy, challengePlayerResult);
        }

        [Test]
        public void Test_Accept_ExpiredChallenge_ReturnsChallengeExpired()
        {
            FakeClock clock = new FakeClock(s_startMoment);
            ChallengeBoard board = CreateBoard(new MatchRegistry(StandardDeck.CreateOrdered), clock);
            DuelPlayer challenger = CreatePlayer(ChallengerId);
            board.Post(CreateChallenge(challenger, CreatePlayer(ChallengedId)));
            clock.MoveForward(TimeSpan.FromMinutes(PendingChallenge.LifetimeMinutes));

            ChallengePlayerResult challengePlayerResult = board.Accept(
                ChallengedId,
                challenger.PublicTag,
                null,
                out ActiveMatch startedMatch);

            Assert.AreEqual(ChallengePlayerResult.ChallengeExpired, challengePlayerResult);
        }

        private static ChallengeBoard CreateBoard(MatchRegistry matchRegistry, FakeClock clock)
        {
            return new ChallengeBoard(matchRegistry, new FakeChallengeRecorder(), clock);
        }

        private static PendingChallenge CreateChallenge(DuelPlayer challenger, DuelPlayer challenged)
        {
            return new PendingChallenge(challenger, challenged, s_startMoment);
        }

        private static DuelPlayer CreatePlayer(int id)
        {
            return new DuelPlayer(id, "Player " + id, FirstPublicTag + id);
        }
    }
}
