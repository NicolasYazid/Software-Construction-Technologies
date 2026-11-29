using System.Linq;

namespace GinRummy.Domain.Shared
{
    public static class TypedFieldValidator
    {
        public static bool AreTyped(params string[] fieldValues)
        {
            return fieldValues.All(fieldValue => !string.IsNullOrEmpty(fieldValue)) ? true : false;
        }

        public static bool HaveForbiddenCharacters(params string[] fieldValues)
        {
            return fieldValues.Any(fieldValue => ForbiddenCharacterCommon.ContainsForbiddenCharacters(fieldValue)) ? true : false;
        }

        public static bool IsLongerThan(string fieldValue, int maxLength)
        {
            return (fieldValue != null) && (fieldValue.Length > maxLength) ? true : false;
        }
    }
}
