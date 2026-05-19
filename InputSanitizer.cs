// InputSanitizer.cs
using System.Text.RegularExpressions;
using System.Web;

public static class InputSanitizer
{
    public static string SanitizeUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username is required.");
        var sanitized = Regex.Replace(username, @"[^a-zA-Z0-9_.-]", "");
        if (sanitized.Length < 3 || sanitized.Length > 50)
            throw new ArgumentException("Username must be between 3 and 50 characters.");
        return sanitized;
    }

    public static string SanitizeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.");
        var addr = new System.Net.Mail.MailAddress(email); // throws if invalid
        return HttpUtility.HtmlEncode(addr.Address);
    }

    public static string ValidateAndSanitizeLoginInput(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Input required.");
        if (Regex.IsMatch(input, @"[<>""';&]"))
            throw new ArgumentException("Invalid characters.");
        return input.Trim();
    }
}