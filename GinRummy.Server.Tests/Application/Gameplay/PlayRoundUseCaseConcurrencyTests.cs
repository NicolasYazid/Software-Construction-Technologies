using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading;

using GinRummy.Application.UseCases.DirectDuel;
using GinRummy.Application.UseCases.Gameplay;
using GinRummy.Domain.Entities.Gameplay.Cards;
using GinRummy.Domain.Entities.Gameplay.Rounds;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Application.Gameplay
{
    [TestFixture]
    public class PlayRoundUseCaseConcurrencyTests
    {
        private const int DealerId = 1;
        private const int NonDealerId = 2;
        private const int DealerPublicTag = 1001;
        private const int NonDealerPublicTag = 1002;
        private const int RepetitionCount = 2000;
        private const int ThreadCount = 8;
        private const int ExpectedAcceptedMoves = 1;

        private static readonly string[] s_checkNames =
        {
            "(a) exactly 1 move accepted and 7 rejected",
            "(b) the hand of the current player has one more card",
            "(c) the stock has one card less",
            "(d) the round waits for the discard",
            "(e) the turn stays with the same player",
            "(f) no exception in the threads"
        };

        [Test]
        public void Test_DrawFromStock_SimultaneousRequestsOfTheSameTurn_AcceptsOnlyOne()
        {
            int[] brokenRepetitionCounts = new int[s_checkNames.Length];
            ConcurrentBag<Exception> exceptions = new ConcurrentBag<Exception>();
            Stopwatch stopwatch = Stopwatch.StartNew();

            for (int repetition = 0; repetition < RepetitionCount; repetition++)
            {
                IList<bool> metChecks = PlayRepetition(exceptions);
                for (int index = 0; index < metChecks.Count; index++)
                {
                    brokenRepetitionCounts[index] += metChecks[index] ? 0 : 1;
                }
            }

            stopwatch.Stop();
            WriteReport(brokenRepetitionCounts, stopwatch.ElapsedMilliseconds, exceptions);
            List<string> brokenChecks = s_checkNames.Where((checkName, index) => brokenRepetitionCounts[index] > 0).ToList();
            CollectionAssert.IsEmpty(brokenChecks, "Broken checks: " + string.Join("; ", brokenChecks));
        }

        private static IList<bool> PlayRepetition(ConcurrentBag<Exception> exceptions)
        {
            MatchRegistry matchRegistry = BuildRegistryWithMatch();
            PlayRoundUseCase useCase = new PlayRoundUseCase(matchRegistry, new FakeRoundAnnouncer(), new FakeMatchRecorder());
            useCase.PassFirstCard(NonDealerId);
            useCase.PassFirstCard(DealerId);
            Round round = matchRegistry.Find(DealerId).Round;
            int currentPlayerId = round.CurrentPlayerId;
            int handCountBefore = round.GetHand(currentPlayerId).Count;
            int stockCountBefore = round.StockCount;
            int exceptionCountBefore = exceptions.Count;

            bool[] moveResults = DrawSimultaneously(useCase, currentPlayerId, exceptions);

            int acceptedCount = moveResults.Count(isAccepted => isAccepted);

            return new List<bool>
            {
                (acceptedCount == ExpectedAcceptedMoves) && (moveResults.Length - acceptedCount == ThreadCount - ExpectedAcceptedMoves),
                round.GetHand(currentPlayerId).Count == handCountBefore + 1,
                round.StockCount == stockCountBefore - 1,
                round.RoundState == RoundState.Discard,
                round.CurrentPlayerId == currentPlayerId,
                exceptions.Count == exceptionCountBefore
            };
        }

        private static bool[] DrawSimultaneously(PlayRoundUseCase useCase, int playerId, ConcurrentBag<Exception> exceptions)
        {
            bool[] moveResults = new bool[ThreadCount];
            Thread[] threads = new Thread[ThreadCount];
            using (Barrier barrier = new Barrier(ThreadCount))
            {
                for (int index = 0; index < ThreadCount; index++)
                {
                    int threadIndex = index;
                    threads[index] = new Thread(() =>
                    {
                        try
                        {
                            barrier.SignalAndWait();
                            moveResults[threadIndex] = useCase.DrawFromStock(playerId);
                        }
                        catch (Exception exception)
                        {
                            exceptions.Add(exception);
                        }
                    });
                    threads[index].Start();
                }

                foreach (Thread thread in threads)
                {
                    thread.Join();
                }
            }

            return moveResults;
        }

        private static MatchRegistry BuildRegistryWithMatch()
        {
            MatchRegistry matchRegistry = new MatchRegistry(StandardDeck.CreateOrdered);
            matchRegistry.Start(
                new DuelPlayer(DealerId, "Dealer", DealerPublicTag),
                new DuelPlayer(NonDealerId, "Non-dealer", NonDealerPublicTag));

            return matchRegistry;
        }

        private static void WriteReport(int[] brokenRepetitionCounts, long elapsedMilliseconds, ConcurrentBag<Exception> exceptions)
        {
            TestContext.WriteLine("Repetitions: " + RepetitionCount);
            TestContext.WriteLine("Threads per repetition: " + ThreadCount);
            for (int index = 0; index < s_checkNames.Length; index++)
            {
                TestContext.WriteLine("Repetitions breaking " + s_checkNames[index] + ": " + brokenRepetitionCounts[index]);
            }

            foreach (Exception exception in exceptions.Take(1))
            {
                TestContext.WriteLine("First exception: " + exception);
            }

            TestContext.WriteLine("Total time (ms): " + elapsedMilliseconds);
            WriteMachineConditions();
        }

        private static void WriteMachineConditions()
        {
            Assembly testAssembly = typeof(PlayRoundUseCaseConcurrencyTests).Assembly;
            TestContext.WriteLine("Environment.ProcessorCount: " + Environment.ProcessorCount);
            TestContext.WriteLine("Environment.OSVersion: " + Environment.OSVersion);
            TestContext.WriteLine("Environment.Version: " + Environment.Version);
            TestContext.WriteLine("Configuration: " + testAssembly.GetCustomAttribute<AssemblyConfigurationAttribute>()?.Configuration);
        }
    }
}
