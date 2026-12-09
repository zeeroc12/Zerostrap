using System.Collections.Generic;
using System.Text.Json.Serialization;
using Zerostrap.Models.Persistable;

namespace Zerostrap.Utility;

[JsonSerializable(typeof(AppSettings))]
[JsonSerializable(typeof(State))]
[JsonSerializable(typeof(RobloxState))]
[JsonSerializable(typeof(DownloadStats))]
[JsonSerializable(typeof(Dictionary<string, object>))]
[JsonSerializable(typeof(Zerostrap.Models.RobloxWindowIconOverride))]
[JsonSerializable(typeof(List<Zerostrap.Models.RobloxWindowIconOverride>))]
internal sealed partial class PersistedJsonContext : JsonSerializerContext
{
}
