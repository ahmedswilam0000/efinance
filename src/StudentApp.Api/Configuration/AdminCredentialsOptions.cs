namespace StudentApp.Api.Configuration;

// Demo-only single admin account used to issue JWTs; there is no Users table in the domain model.
public class AdminCredentialsOptions
{
    public const string SectionName = "AdminCredentials";

    public string Username { get; set; } = string.Empty;

    // SHA-256 hash (hex) of the admin password, so the plaintext password is never stored in config.
    public string PasswordHash { get; set; } = string.Empty;
}
