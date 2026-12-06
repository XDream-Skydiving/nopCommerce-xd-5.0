namespace Nop.Plugin.Misc.RigManagement.Entities.Authentication
{
    public class RegisterRequest
    {
        public string ApiKey { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }
        public string Password { get; set; }
    }
}