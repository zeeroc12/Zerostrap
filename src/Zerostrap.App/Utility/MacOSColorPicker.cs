using System.Threading.Tasks;
using System.Windows.Media;
using RinColor;

namespace Zerostrap.Utility;

internal sealed class MacOSColorPicker : IRinScreenColorPicker
{
    public bool IsAvailable => Zerostrap.Platform.MacOS.MacOSColorSampler.IsAvailable;

    public async Task<Color?> PickAsync()
    {
        (byte R, byte G, byte B)? picked = await Zerostrap.Platform.MacOS.MacOSColorSampler.PickAsync();
        return picked is { } rgb ? Color.FromRgb(rgb.R, rgb.G, rgb.B) : null;
    }
}
