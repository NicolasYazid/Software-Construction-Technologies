using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

using GinRummy.Application.UseCases.DirectDuel;
using GinRummy.Application.UseCases.Gameplay;
using GinRummy.Domain.Entities.Gameplay.Cards;
using GinRummy.Domain.Entities.Gameplay.Rounds;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Application.Gameplay
{
    [TestFixture]
    public class PlayRoundUseCaseReconnectionTests
    {
        private const int DealerId = 1;
        private const int NonDealerId = 2;
        private const int DealerPublicTag = 1001;
        private const int NonDealerPublicTag = 1002;

        [Test]
        public void Test_Rejoin_CurrentPlayerAfterDisconnection_ResumesTheSameRound()
        {
            FakeRoundAnnouncer announcer = new FakeRoundAnnouncer();
            MatchRegistry matchRegistry = BuildRegistryWithMatch();
            PlayRoundUseCase useCase = new PlayRoundUseCase(matchRegistry, announcer, new FakeMatchRecorder());
            useCase.PassFirstCard(NonDealerId);
            useCase.PassFirstCard(DealerId);
            ActiveMatch activeMatch = matchRegistry.Find(DealerId);
            int currentPlayerId = activeMatch.Round.CurrentPlayerId;
            int opponentId = activeMatch.FindOpponent(currentPlayerId).Id;
            SortedDictionary<string, bool> checks = new SortedDictionary<string, bool>(StringComparer.Ordinal);
            Stopwatch stopwatch = new Stopwatch();

            try
            {
                bool isDrawAccepted = useCase.DrawFromStock(currentPlayerId);
                checks.Add("(0) the draw before the disconnection is accepted", isDrawAccepted);
                List<object> snapshotBefore = TakeSnapshot(activeMatch.Round);
                Card cardToDiscard = activeMatch.Round.GetHand(currentPlayerId).Last();

                stopwatch.Start();
                useCase.WaitForReconnection(currentPlayerId);
                checks.Add("(a) the match is paused", activeMatch.IsPaused);
                checks.Add("(b) the match waits for the current player", activeMatch.IsWaitingForReconnection(currentPlayerId));
                checks.Add("(c) the opponent is told of the disconnection", announcer.DisconnectedNoticePlayerIds.Contains(opponentId));
                checks.Add("(d) the discard is rejected while paused", !useCase.Discard(currentPlayerId, cardToDiscard));
                checks.Add("(e) the paused round equals the first snapshot", snapshotBefore.SequenceEqual(TakeSnapshot(activeMatch.Round)));
                bool hasMatchToShow = useCase.Rejoin(currentPlayerId);
                stopwatch.Stop();

                checks.Add("(f) the player rejoins the match", hasMatchToShow);
                checks.Add("(g) the match is no longer paused", !activeMatch.IsPaused);
                checks.Add("(h) the match no longer waits for the player", !activeMatch.IsWaitingForReconnection(currentPlayerId));
                checks.Add("(i) the opponent is told of the reconnection", announcer.ReconnectedNoticePlayerIds.Contains(opponentId));
                checks.Add("(j) the resumed round equals the first snapshot", snapshotBefore.SequenceEqual(TakeSnapshot(activeMatch.Round)));
                checks.Add("(k) the discard is accepted after rejoining", useCase.Discard(currentPlayerId, cardToDiscard));
            }
            finally
            {
                activeMatch.StopWaitingForReconnections();
            }

            WriteReport(checks, stopwatch.ElapsedMilliseconds);
            List<string> failedChecks = checks.Where(check => !check.Value).Select(check => check.Key).ToList();
            CollectionAssert.IsEmpty(failedChecks, "Failed checks: " + string.Join("; ", failedChecks));
        }

        private static MatchRegistry BuildRegistryWithMatch()
        {
            MatchRegistry matchRegistry = new MatchRegistry(StandardDeck.CreateOrdered);
            matchRegistry.Start(
                new DuelPlayer(DealerId, "Dealer", DealerPublicTag),
                new DuelPlayer(NonDealerId, "Non-dealer", NonDealerPublicTag));

            return matchRegistry;
        }

        // The size of each hand goes before its cards so that a card moved from one hand to the other makes two snapshots differ.
        private static List<object> TakeSnapshot(Round round)
        {
            List<object> snapshot = new List<object> { round.RoundState, round.CurrentPlayerId, round.StockCount, round.TopOfDiscardPile };
            foreach (int playerId in new[] { DealerId, NonDealerId })
            {
                List<Card> handCopy = round.GetHand(playerId).ToList();
                snapshot.Add(handCopy.Count);
                snapshot.AddRange(handCopy);
            }

            return snapshot;
        }

        private static void WriteReport(SortedDictionary<string, bool> checks, long elapsedMilliseconds)
        {
            foreach (KeyValuePair<string, bool> check in checks)
            {
                TestContext.WriteLine(check.Key + ": " + check.Value);
            }

            TestContext.WriteLine("Time between WaitForReconnection and Rejoin (ms): " + elapsedMilliseconds);
            WriteMachineConditions();
        }

        private static void WriteMachineConditions()
        {
            Assembly testAssembly = typeof(PlayRoundUseCaseReconnectionTests).Assembly;
            TestContext.WriteLine("Environment.ProcessorCount: " + Environment.ProcessorCount);
            TestContext.WriteLine("Environment.OSVersion: " + Environment.OSVersion);
            TestContext.WriteLine("Environment.Version: " + Environment.Version);
            TestContext.WriteLine("Configuration: " + testAssembly.GetCustomAttribute<AssemblyConfigurationAttribute>()?.Configuration);
        }
    }
}
