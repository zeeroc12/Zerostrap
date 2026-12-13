using System.Windows;
using Zerostrap.Platform;

namespace Zerostrap.UI;

public static class PlatformFeatureVisibility
{
    public static Visibility Overlay { get; } = Resolve(FeatureId.Overlay);

    public static Visibility GlobalInput { get; } = Resolve(FeatureId.GlobalInput);

    public static Visibility AudioSession { get; } = Resolve(FeatureId.AudioSession);

    public static Visibility Tray { get; } = Resolve(FeatureId.Tray);

    public static Visibility ResourceOptimization { get; } = Resolve(FeatureId.ResourceOptimization);

    public static Visibility TasxOptimization { get; } = Zerostrap.Utility.Platform.IsMacOS ? Visibility.Visible : ResourceOptimization;

    public static Visibility FrameGeneration { get; } = Resolve(FeatureId.FrameGeneration);

    public static Visibility VirtualController { get; } = Resolve(FeatureId.VirtualController);

    public static Visibility WindowsIntegration { get; } = Zerostrap.Utility.Platform.IsWindows ? Visibility.Visible : Visibility.Collapsed;

    public static Visibility NetworkMtu { get; } = Zerostrap.Utility.Platform.IsWindows ? Visibility.Visible : Visibility.Collapsed;

    public static Visibility DesktopBackdrop { get; } =
        Zerostrap.Utility.Platform.IsWindows || Zerostrap.Utility.Platform.IsMacOS ? Visibility.Visible : Visibility.Collapsed;

    public static Visibility LinuxIntegration { get; } = Zerostrap.Utility.Platform.UsesLinuxHost ? Visibility.Visible : Visibility.Collapsed;

    public static Visibility NotLinux { get; } = Zerostrap.Utility.Platform.UsesLinuxHost ? Visibility.Collapsed : Visibility.Visible;

    public static Visibility NotMacOS { get; } = Zerostrap.Utility.Platform.IsMacOS ? Visibility.Collapsed : Visibility.Visible;

    public static Visibility MacOSIntegration { get; } = Zerostrap.Utility.Platform.IsMacOS ? Visibility.Visible : Visibility.Collapsed;

    public static Visibility VoidEdit { get; } =
        Zerostrap.Integrations.VoidEditLauncher.IsAvailable ? Visibility.Visible : Visibility.Collapsed;

    public static Visibility PortableImages { get; } =
        Zerostrap.Utility.Platform.UsesPortableUi ? Visibility.Visible : Visibility.Collapsed;

    public static bool IsSupported(FeatureId feature)
    {
        return Resolve(feature) == Visibility.Visible;
    }

    private static Visibility Resolve(FeatureId feature)
    {
        if (Zerostrap.Utility.Platform.IsWindows)
        {
            return Visibility.Visible;
        }

        try
        {
            IPlatformHost? host = Zerostrap.Utility.Platform.RuntimeHost;
            return Zerostrap.Core.PlatformFeatureGate.IsHidden(host?.Capabilities, feature) ? Visibility.Collapsed : Visibility.Visible;
        }
        catch
        {
            return Visibility.Collapsed;
        }
    }
}
