namespace Shoghlly.Application.DTOs.Auth;

public class UserDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? PhotoUrl { get; set; }
    public string PreferredLanguage { get; set; } = "ar";
    public List<string> Roles { get; set; } = new();
}