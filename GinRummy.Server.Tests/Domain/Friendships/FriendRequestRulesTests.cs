using System;

using GinRummy.Domain.Entities.Friendships;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Domain.Friendships
{
    [TestFixture]
    public class FriendRequestRulesTests
    {
        private const int SenderId = 1;
        private const int AddresseeId = 2;
        private const int FirstOtherPlayerId = 100;

        private static readonly DateTime s_requestCreatedAt = new DateTime(2026, 11, 12, 10, 0, 0, DateTimeKind.Utc);

        private FakeFriendshipRepository _friendshipRepository;

        [SetUp]
        public void SetUp()
        {
            _friendshipRepository = new FakeFriendshipRepository();
        }

        [Test]
        public void Test_CheckNewRequest_NoRuleBroken_ReturnsSent()
        {
            SendFriendRequestResult sendFriendRequestResult = FriendRequestRules.CheckNewRequest(_friendshipRepository, SenderId,
                AddresseeId);

            Assert.AreEqual(SendFriendRequestResult.Sent, sendFriendRequestResult);
        }

        [Test]
        public void Test_CheckNewRequest_RequestToYourself_ReturnsSelfRequest()
        {
            SendFriendRequestResult sendFriendRequestResult = FriendRequestRules.CheckNewRequest(_friendshipRepository, SenderId, SenderId);

            Assert.AreEqual(SendFriendRequestResult.SelfRequest, sendFriendRequestResult);
        }

        [Test]
        public void Test_CheckNewRequest_PlayersAreFriends_ReturnsAlreadyFriends()
        {
            _friendshipRepository.AddFriendship(new Friendship(SenderId, AddresseeId));

            SendFriendRequestResult sendFriendRequestResult = FriendRequestRules.CheckNewRequest(_friendshipRepository, SenderId,
                AddresseeId);

            Assert.AreEqual(SendFriendRequestResult.AlreadyFriends, sendFriendRequestResult);
        }

        [Test]
        public void Test_CheckNewRequest_SenderAlreadySentRequest_ReturnsRequestAlreadySent()
        {
            _friendshipRepository.AddRequest(new FriendRequest(SenderId, AddresseeId, s_requestCreatedAt));

            SendFriendRequestResult sendFriendRequestResult = FriendRequestRules.CheckNewRequest(_friendshipRepository, SenderId,
                AddresseeId);

            Assert.AreEqual(SendFriendRequestResult.RequestAlreadySent, sendFriendRequestResult);
        }

        [Test]
        public void Test_CheckNewRequest_AddresseeAlreadySentRequest_ReturnsIncomingRequestExists()
        {
            _friendshipRepository.AddRequest(new FriendRequest(AddresseeId, SenderId, s_requestCreatedAt));

            SendFriendRequestResult sendFriendRequestResult = FriendRequestRules.CheckNewRequest(_friendshipRepository, SenderId,
                AddresseeId);

            Assert.AreEqual(SendFriendRequestResult.IncomingRequestExists, sendFriendRequestResult);
        }

        [Test]
        public void Test_CheckNewRequest_SenderHasMaxFriends_ReturnsSenderFriendLimitReached()
        {
            AddFriendsTo(SenderId, FriendRequestRules.MaxFriendsPerPlayer);

            SendFriendRequestResult sendFriendRequestResult = FriendRequestRules.CheckNewRequest(_friendshipRepository, SenderId,
                AddresseeId);

            Assert.AreEqual(SendFriendRequestResult.SenderFriendLimitReached, sendFriendRequestResult);
        }

        [Test]
        public void Test_CheckNewRequest_SenderHasOneFriendLessThanMax_ReturnsSent()
        {
            AddFriendsTo(SenderId, FriendRequestRules.MaxFriendsPerPlayer - 1);

            SendFriendRequestResult sendFriendRequestResult = FriendRequestRules.CheckNewRequest(_friendshipRepository, SenderId,
                AddresseeId);

            Assert.AreEqual(SendFriendRequestResult.Sent, sendFriendRequestResult);
        }

        [Test]
        public void Test_CheckNewRequest_AddresseeHasMaxFriends_ReturnsAddresseeFriendLimitReached()
        {
            AddFriendsTo(AddresseeId, FriendRequestRules.MaxFriendsPerPlayer);

            SendFriendRequestResult sendFriendRequestResult = FriendRequestRules.CheckNewRequest(_friendshipRepository, SenderId,
                AddresseeId);

            Assert.AreEqual(SendFriendRequestResult.AddresseeFriendLimitReached, sendFriendRequestResult);
        }

        [Test]
        public void Test_CheckNewRequest_AddresseeHasMaxPendingRequests_ReturnsAddresseeHasTooManyRequests()
        {
            AddRequestsReceivedBy(AddresseeId, FriendRequestRules.MaxPendingRequestsPerPlayer);

            SendFriendRequestResult sendFriendRequestResult = FriendRequestRules.CheckNewRequest(_friendshipRepository, SenderId,
                AddresseeId);

            Assert.AreEqual(SendFriendRequestResult.AddresseeHasTooManyRequests, sendFriendRequestResult);
        }

        [Test]
        public void Test_CheckNewRequest_AddresseeHasOneRequestLessThanMax_ReturnsSent()
        {
            AddRequestsReceivedBy(AddresseeId, FriendRequestRules.MaxPendingRequestsPerPlayer - 1);

            SendFriendRequestResult sendFriendRequestResult = FriendRequestRules.CheckNewRequest(_friendshipRepository, SenderId,
                AddresseeId);

            Assert.AreEqual(SendFriendRequestResult.Sent, sendFriendRequestResult);
        }

        [Test]
        public void Test_CheckNewRequest_NullRepository_ThrowsArgumentNullException()
        {
            TestDelegate checkWithoutRepository = () => FriendRequestRules.CheckNewRequest(null, SenderId, AddresseeId);

            Assert.Throws<ArgumentNullException>(checkWithoutRepository);
        }

        [Test]
        public void Test_CheckAcceptance_NoLimitReached_ReturnsAccepted()
        {
            RespondFriendRequestResult respondFriendRequestResult = FriendRequestRules.CheckAcceptance(
                _friendshipRepository,
                SenderId,
                AddresseeId);

            Assert.AreEqual(RespondFriendRequestResult.Accepted, respondFriendRequestResult);
        }

        [Test]
        public void Test_CheckAcceptance_RequesterHasMaxFriends_ReturnsRequesterFriendLimitReached()
        {
            AddFriendsTo(SenderId, FriendRequestRules.MaxFriendsPerPlayer);

            RespondFriendRequestResult respondFriendRequestResult = FriendRequestRules.CheckAcceptance(
                _friendshipRepository,
                SenderId,
                AddresseeId);

            Assert.AreEqual(RespondFriendRequestResult.RequesterFriendLimitReached, respondFriendRequestResult);
        }

        [Test]
        public void Test_CheckAcceptance_RequesterHasOneFriendLessThanMax_ReturnsAccepted()
        {
            AddFriendsTo(SenderId, FriendRequestRules.MaxFriendsPerPlayer - 1);

            RespondFriendRequestResult respondFriendRequestResult = FriendRequestRules.CheckAcceptance(
                _friendshipRepository,
                SenderId,
                AddresseeId);

            Assert.AreEqual(RespondFriendRequestResult.Accepted, respondFriendRequestResult);
        }

        [Test]
        public void Test_CheckAcceptance_AddresseeHasMaxFriends_ReturnsAddresseeFriendLimitReached()
        {
            AddFriendsTo(AddresseeId, FriendRequestRules.MaxFriendsPerPlayer);

            RespondFriendRequestResult respondFriendRequestResult = FriendRequestRules.CheckAcceptance(
                _friendshipRepository,
                SenderId,
                AddresseeId);

            Assert.AreEqual(RespondFriendRequestResult.AddresseeFriendLimitReached, respondFriendRequestResult);
        }

        [Test]
        public void Test_CheckAcceptance_AddresseeHasOneFriendLessThanMax_ReturnsAccepted()
        {
            AddFriendsTo(AddresseeId, FriendRequestRules.MaxFriendsPerPlayer - 1);

            RespondFriendRequestResult respondFriendRequestResult = FriendRequestRules.CheckAcceptance(
                _friendshipRepository,
                SenderId,
                AddresseeId);

            Assert.AreEqual(RespondFriendRequestResult.Accepted, respondFriendRequestResult);
        }

        [Test]
        public void Test_CheckAcceptance_BothHaveMaxFriends_ReturnsRequesterFriendLimitReached()
        {
            AddFriendsTo(SenderId, FriendRequestRules.MaxFriendsPerPlayer);
            AddFriendsTo(AddresseeId, FriendRequestRules.MaxFriendsPerPlayer);

            RespondFriendRequestResult respondFriendRequestResult = FriendRequestRules.CheckAcceptance(
                _friendshipRepository,
                SenderId,
                AddresseeId);

            Assert.AreEqual(RespondFriendRequestResult.RequesterFriendLimitReached, respondFriendRequestResult);
        }

        [Test]
        public void Test_CheckAcceptance_PlayersAreFriendsAndBothHaveMaxFriends_ReturnsAccepted()
        {
            _friendshipRepository.AddFriendship(new Friendship(SenderId, AddresseeId));
            AddFriendsTo(SenderId, FriendRequestRules.MaxFriendsPerPlayer - 1);
            AddFriendsTo(AddresseeId, FriendRequestRules.MaxFriendsPerPlayer - 1);

            RespondFriendRequestResult respondFriendRequestResult = FriendRequestRules.CheckAcceptance(
                _friendshipRepository,
                SenderId,
                AddresseeId);

            Assert.AreEqual(RespondFriendRequestResult.Accepted, respondFriendRequestResult);
        }

        [Test]
        public void Test_CheckAcceptance_NullRepository_ThrowsArgumentNullException()
        {
            TestDelegate checkWithoutRepository = () => FriendRequestRules.CheckAcceptance(null, SenderId, AddresseeId);

            Assert.Throws<ArgumentNullException>(checkWithoutRepository);
        }

        private void AddFriendsTo(int playerAccountId, int friendCount)
        {
            for (int i = 0; i < friendCount; i++)
            {
                _friendshipRepository.AddFriendship(new Friendship(playerAccountId, FirstOtherPlayerId + i));
            }
        }

        private void AddRequestsReceivedBy(int addresseePlayerAccountId, int requestCount)
        {
            for (int i = 0; i < requestCount; i++)
            {
                _friendshipRepository.AddRequest(new FriendRequest(FirstOtherPlayerId + i, addresseePlayerAccountId, s_requestCreatedAt));
            }
        }
    }
}
