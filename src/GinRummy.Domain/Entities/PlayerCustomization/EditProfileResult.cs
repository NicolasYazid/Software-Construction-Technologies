namespace GinRummy.Domain.Entities.PlayerCustomization
{
    public enum EditProfileResult
    {
        Done,
        RequiredField,
        DisallowedCharacters,
        FieldTooLong,
        InvalidImage,
        InvalidUrl,
        UnsupportedLocale
    }
}
