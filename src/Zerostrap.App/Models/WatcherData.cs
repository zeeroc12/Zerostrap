using System.Collections.Generic;

namespace Zerostrap.Models;

internal sealed class WatcherData
{
    public int ProcessId { get; set; }

    public string? LogFile { get; set; }

    public List<int>? AutoclosePids { get; set; }

    public bool JoiningFriend { get; set; }

    public bool ControllerFeedbackSupported { get; set; }
}
