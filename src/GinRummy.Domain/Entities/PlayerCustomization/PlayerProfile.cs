using System;
using System.Collections.Generic;

namespace GinRummy.Domain.Entities.PlayerCustomization
{
    public class PlayerProfile
    {
        public const int BioMaxLength = 500;
        public const int ProfilePictureMaxLength = 255;

        public PlayerProfile(int playerAccountId)
        {
            ValidatePlayerAccountId(playerAccountId);

            PlayerAccountId = playerAccountId;
            SocialMediaLinks = new List<SocialMedia>();
        }

        private PlayerProfile()
        {
            SocialMediaLinks = new List<SocialMedia>();
        }

        public int PlayerAccountId { get; private set; }
        public string Bio { get; private set; }
        public string ProfilePicture { get; private set; }
        public ICollection<SocialMedia> SocialMediaLinks { get; private set; }

        public void ChangeBio(string bio)
        {
            ValidateBio(bio);

            string newBio = null;
            if (!string.IsNullOrWhiteSpace(bio))
            {
                newBio = bio;
            }

            Bio = newBio;
        }

        public void ChangeProfilePicture(string profilePicture)
        {
            ValidateProfilePicture(profilePicture);

            ProfilePicture = profilePicture.Trim();
        }

        public void RemoveProfilePicture()
        {
            ProfilePicture = null;
        }

        private static void ValidatePlayerAccountId(int playerAccountId)
        {
            if (playerAccountId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(playerAccountId),
                    "The ID of the player account that owns the profile must be positive.");
            }
        }

        private static void ValidateBio(string bio)
        {
            if ((bio != null) && (bio.Length > BioMaxLength))
            {
                throw new ArgumentException("The bio of the player profile is too long.", nameof(bio));
            }
        }

        private static void ValidateProfilePicture(string profilePicture)
        {
            if (string.IsNullOrWhiteSpace(profilePicture))
            {
                throw new ArgumentException("The profile picture path of the player profile is required.", nameof(profilePicture));
            }

            if (profilePicture.Trim().Length > ProfilePictureMaxLength)
            {
                throw new ArgumentException("The profile picture path of the player profile is too long.", nameof(profilePicture));
            }
        }
    }
}