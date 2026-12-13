using System.Text.Json.Serialization;

namespace ZerostrapClient.WebServer;

internal class AssetLocation
{
	[JsonPropertyName("location")]
	public string? Location { get; set; }
}
