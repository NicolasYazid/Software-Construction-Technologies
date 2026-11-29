namespace GinRummy.Domain.Entities.PlayerCustomization
{
    public enum ProfileEditStatus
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
