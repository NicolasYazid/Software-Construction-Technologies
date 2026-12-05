namespace GinRummy.Domain.Entities.Accounts.Credentials
{
    public enum PasswordRequirement
    {
        MinimumLength,
        MaximumLength,
        ContainsLetter,
        ContainsDigit,
        NoForbiddenCharacters
    }
}
