using System.Text.Json.Serialization;

namespace ProtoTeam.Core.Models
{
    public class Component
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("room_name")]
        public string RoomName { get; set; }

        [JsonPropertyName("status")]
        public bool Status { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; }
    }
}
