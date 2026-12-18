using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace SupermarketSystem.Components.Shared;

internal sealed class PasswordChangeModel(PasswordOptions passwordOptions) : IValidatableObject
{
    [Required]
    public string Password { get; set; } = string.Empty;

    [Required]
    [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Password.Length < passwordOptions.RequiredLength)
        {
            yield return new ValidationResult(
                $"Password must be at least {passwordOptions.RequiredLength} characters.",
                [nameof(Password)]);
        }

        if (Password.Distinct().Count() < passwordOptions.RequiredUniqueChars)
        {
            yield return new ValidationResult(
                $"Password must contain at least {passwordOptions.RequiredUniqueChars} unique characters.",
                [nameof(Password)]);
        }

        if (passwordOptions.RequireDigit && !Password.Any(char.IsDigit))
        {
            yield return new ValidationResult("Password must contain a digit.", [nameof(Password)]);
        }

        if (passwordOptions.RequireLowercase && !Password.Any(char.IsLower))
        {
            yield return new ValidationResult("Password must contain a lowercase letter.", [nameof(Password)]);
        }

        if (passwordOptions.RequireUppercase && !Password.Any(char.IsUpper))
        {
            yield return new ValidationResult("Password must contain an uppercase letter.", [nameof(Password)]);
        }

        if (passwordOptions.RequireNonAlphanumeric && !Password.Any(character => !char.IsLetterOrDigit(character)))
        {
            yield return new ValidationResult(
                "Password must contain a non-alphanumeric character.",
                [nameof(Password)]);
        }
    }
}
