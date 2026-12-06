using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.RigManagement.Models.Payments
{
    public class WiseEvent
    {
        [JsonPropertyName("data")]
        public DataObject Data { get; set; }

        [JsonPropertyName("subscription_id")]
        public string SubscriptionId { get; set; }

        [JsonPropertyName("event_type")]
        public string EventType { get; set; }

        [JsonPropertyName("schema_version")]
        public string SchemaVersion { get; set; }

        [JsonPropertyName("sent_at")]
        public DateTime SentAt { get; set; }

        public class DataObject
        {
            [JsonPropertyName("resource")]
            public ResourceObject Resource { get; set; }

            [JsonPropertyName("current_state")]
            public string CurrentState { get; set; }

            [JsonPropertyName("previous_state")]
            public string PreviousState { get; set; }

            [JsonPropertyName("occurred_at")]
            public DateTime OccurredAt { get; set; }
        }

        public class ResourceObject
        {
            [JsonPropertyName("type")]
            public string Type { get; set; }

            [JsonPropertyName("id")]
            public int Id { get; set; }

            [JsonPropertyName("profile_id")]
            public int ProfileId { get; set; }

            [JsonPropertyName("account_id")]
            public int AccountId { get; set; }
        }
    }
}
