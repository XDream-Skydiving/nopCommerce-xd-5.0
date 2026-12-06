namespace Nop.Plugin.Misc.RigManagement.Entities.Authentication
{
    public class LoginRequest
    {
        public string ApiKey { get; set; }
        public string EmailAddress { get; set; }
        public string Password { get; set; }
    }
}