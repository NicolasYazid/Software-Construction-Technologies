using System;

using GinRummy.Domain.Entities.Authentication;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Domain.Authentication
{
    [TestFixture]
    public class LogInSummaryTests
    {
        private const string SanctionReasonName = "Spam";
        private static readonly DateTime s_sanctionExpiresAt = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

        [Test]
        public void Test_ForRejected_InvalidCredentials_KeepsTheResult()
        {
            LogInSummary logInSummary = LogInSummary.ForRejected(CheckCredentialsResult.InvalidCredentials);

            Assert.AreEqual(CheckCredentialsResult.InvalidCredentials, logInSummary.CheckCredentialsResult);
        }

        [Test]
        public void Test_ForRejected_InvalidCredentials_DoesNotRequireTwoFactor()
        {
            LogInSummary logInSummary = LogInSummary.ForRejected(CheckCredentialsResult.InvalidCredentials);

            Assert.IsFalse(logInSummary.IsTwoFactorRequired);
        }

        [Test]
        public void Test_ForBanned_ReasonAndEnd_ReturnsAccountBanned()
        {
            LogInSummary logInSummary = LogInSummary.ForBanned(SanctionReasonName, s_sanctionExpiresAt);

            Assert.AreEqual(LogInResult.AccountBanned, logInSummary.LogInResult);
        }

        [Test]
        public void Test_ForBanned_ReasonAndEnd_KeepsTheReason()
        {
            LogInSummary logInSummary = LogInSummary.ForBanned(SanctionReasonName, s_sanctionExpiresAt);

            Assert.AreEqual(SanctionReasonName, logInSummary.SanctionReasonName);
        }

        [Test]
        public void Test_ForBanned_ReasonAndEnd_KeepsTheEnd()
        {
            LogInSummary logInSummary = LogInSummary.ForBanned(SanctionReasonName, s_sanctionExpiresAt);

            Assert.AreEqual(s_sanctionExpiresAt, logInSummary.SanctionExpiresAt);
        }

        [Test]
        public void Test_ForPendingTwoFactor_NullAccount_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => LogInSummary.ForPendingTwoFactor(null));
        }
    }
}
