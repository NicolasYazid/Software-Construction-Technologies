using System;

using GinRummy.Domain.Entities.Accounts.Credentials;
using GinRummy.Domain.Entities.Accounts.LogIn;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Domain.Accounts.LogIn
{
    [TestFixture]
    public class LogInSummaryTests
    {
        private const string BanReasonKey = "Moderation_BanReason";
        private const string BanMessageKey = "Moderation_BanMessage";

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
        public void Test_ForBanned_ReasonAndMessageKeys_ReturnsAccountBanned()
        {
            LogInSummary logInSummary = LogInSummary.ForBanned(BanReasonKey, BanMessageKey);

            Assert.AreEqual(LogInResult.AccountBanned, logInSummary.LogInResult);
        }

        [Test]
        public void Test_ForBanned_ReasonAndMessageKeys_KeepsTheReasonKey()
        {
            LogInSummary logInSummary = LogInSummary.ForBanned(BanReasonKey, BanMessageKey);

            Assert.AreEqual(BanReasonKey, logInSummary.BanReasonKey);
        }

        [Test]
        public void Test_ForBanned_ReasonAndMessageKeys_KeepsTheMessageKey()
        {
            LogInSummary logInSummary = LogInSummary.ForBanned(BanReasonKey, BanMessageKey);

            Assert.AreEqual(BanMessageKey, logInSummary.BanMessageKey);
        }

        [Test]
        public void Test_ForPendingTwoFactor_NullAccount_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => LogInSummary.ForPendingTwoFactor(null));
        }
    }
}
