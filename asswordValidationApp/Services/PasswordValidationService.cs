using System.Text.RegularExpressions;
using asswordValidationApp.DTOs;

namespace asswordValidationApp.Services;

public interface IPasswordValidationService
{
    ValidationResultDto ValidatePassword(string password);
}

public class PasswordValidationService : IPasswordValidationService
{
    private readonly HashSet<string> _blacklistedPasswords = new(StringComparer.OrdinalIgnoreCase)
    {
        "12345678", "password", "qwerty123", "admin123"
    };

    public ValidationResultDto ValidatePassword(string password)
    {
        var result = new ValidationResultDto();

        if (string.IsNullOrWhiteSpace(password))
        {
            result.Errors.Add("Пароль не може бути порожнім.");
            result.IsValid = false;
            return result;
        }

        ValidateLength(password, result.Errors);

        ValidateComplexity(password, result.Errors);

        ValidateBlacklist(password, result.Errors);

        result.IsValid = result.Errors.Count == 0;
        return result;
    }

    private void ValidateLength(string password, List<string> errors)
    {
        if (password.Length < 8)
        {
            errors.Add("Шар 1 [Довжина]: Мінімальна довжина пароля — 8 символів.");
        }
    }

    private void ValidateComplexity(string password, List<string> errors)
    {
        if (!password.Any(char.IsUpper))
            errors.Add("Шар 2 [Складність]: Пароль повинен містити хоча б одну велику літеру.");

        if (!password.Any(char.IsLower))
            errors.Add("Шар 2 [Складність]: Пароль повинен містити хоча б одну маленьку літеру.");

        if (!password.Any(char.IsDigit))
            errors.Add("Шар 2 [Складність]: Пароль повинен містити хоча б одну цифру.");

        if (!Regex.IsMatch(password, @"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]"))
            errors.Add("Шар 2 [Складність]: Пароль повинен містити хоча б один спецсимвол.");
    }

    private void ValidateBlacklist(string password, List<string> errors)
    {
        if (_blacklistedPasswords.Contains(password))
        {
            errors.Add("Шар 3 [Безпека]: Цей пароль є у списку ненадійних/простих паролів.");
        }
    }
}