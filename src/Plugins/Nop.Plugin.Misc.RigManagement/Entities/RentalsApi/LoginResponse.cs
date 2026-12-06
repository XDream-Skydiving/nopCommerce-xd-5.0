using Nop.Core.Domain.Customers;
using System.Collections.Generic;

namespace Nop.Plugin.Misc.RigManagement.Entities.Authentication
{
    public class LoginResponse
    {
        public bool Success { get; set; }
        public string Notification { get; set; }
        public string NotificationLevel { get; set; }
        public bool IsPacker { get; set; }
    }
}