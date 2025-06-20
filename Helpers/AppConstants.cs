using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

public static class AppConstants
{
    public static Dictionary<string, string> Pages { get; private set; } = new();
    public static Dictionary<string, string> SessionKeys { get; private set; } = new();
    public static Dictionary<string, string> Auth { get; private set; } = new();

    public static void LoadAll(IConfiguration configuration)
    {
        Pages = configuration.GetSection("Pages").Get<Dictionary<string, string>>() ?? new Dictionary<string, string>();
        SessionKeys = configuration.GetSection("SessionKeys").Get<Dictionary<string, string>>() ?? new Dictionary<string, string>();
        Auth = configuration.GetSection("Auth").Get<Dictionary<string, string>>() ?? new Dictionary<string, string>();
    }
}
