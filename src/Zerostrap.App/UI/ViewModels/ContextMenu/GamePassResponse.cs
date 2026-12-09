using System.Collections.Generic;

namespace Zerostrap.UI.ViewModels.ContextMenu;

internal sealed class GamePassResponse
{
    public List<GamePassData> GamePasses { get; set; } = new List<GamePassData>();
}
