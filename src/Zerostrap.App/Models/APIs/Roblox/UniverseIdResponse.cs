using System.Text.Json.Serialization;

namespace Zerostrap.Models.APIs.Roblox;

public class UniverseIdResponse
{
    [JsonPropertyName("universeId")]
    public long UniverseId { get; set; }
}
