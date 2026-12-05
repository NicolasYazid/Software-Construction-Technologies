using System;
using System.Text.RegularExpressions;

namespace GinRummy.Domain.Shared
{
    public static class ForbiddenCharacterCommon
    {
        private const string ForbiddenCharacterPattern = @"[\p{So}\uD800-\uDFFF\r\n]";
        private const int MatchTimeoutMilliseconds = 100;

        // The text comes from a client, so the search has a time limit and a crafted text cannot keep the server busy.
        private static readonly Regex s_forbiddenCharactersRegex = new Regex(
            ForbiddenCharacterPattern,
            RegexOptions.None,
            TimeSpan.FromMilliseconds(MatchTimeoutMilliseconds));

        public static bool ContainsForbiddenCharacters(string text)
        {
            bool hasForbiddenCharacters = false;

            if (text != null)
            {
                hasForbiddenCharacters = s_forbiddenCharactersRegex.IsMatch(text);
            }

            return hasForbiddenCharacters;
        }
    }
}
