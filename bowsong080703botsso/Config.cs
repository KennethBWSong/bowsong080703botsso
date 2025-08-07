using Microsoft.AspNetCore.Authentication;

namespace bowsong080703botsso
{
    public class TeamsFxOptions
    {
        public AuthenticationOptions Authentication { get; set; }
    }

    public class ConfigOptions
    {
        public TeamsFxOptions TeamsFx { get; set; }
    }
}
