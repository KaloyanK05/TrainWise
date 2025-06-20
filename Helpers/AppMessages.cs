using Microsoft.Extensions.Configuration;

public static class AppMessages
{
    public const string UserIdClaimType = "UserId";

    public static Dictionary<string, string> Messages { get; private set; }
    public static Dictionary<string, string> Logs { get; private set; }

    public static void LoadErrorMessages(IConfiguration configuration)
    {
        Messages = configuration.GetSection("Messages").Get<Dictionary<string, string>>();
        Logs = configuration.GetSection("Logs").Get<Dictionary<string, string>>();
    }
}
