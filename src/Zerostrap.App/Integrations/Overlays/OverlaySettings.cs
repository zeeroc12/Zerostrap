using Zerostrap.Integrations.AntiAliasing;
using Zerostrap.Integrations.FrameGeneration;
using Zerostrap.Integrations.MotionBlur;
using Zerostrap.Integrations.RiShade;

namespace Zerostrap.Integrations.Overlays
{
    public static class OverlaySettings
    {
        public static bool GameEffectsEnabled =>
            AntiAliasingSettings.MethodIndex > 0
            || MotionBlurSettings.StrengthIndex > 0
            || FrameGenSettings.ModeIndex > 0
            || (Zerostrap.Utility.Platform.IsWindows && App.Settings.Prop.RiShadeEnabled);

        public static bool RiShadeClientActive =>
            Zerostrap.Utility.Platform.IsWindows && OverlayHub.RobloxProcessRunning && App.Settings.Prop.RiShadeEnabled;

        public static bool HomepageBackgroundEnabled
        {
            get
            {
                if (!App.Settings.Prop.HomepageBackgroundOverlayEnabled)
                    return false;
                if (!Zerostrap.Utility.Platform.UsesLinuxHost || HomepageBackgroundMode != "Media")
                    return true;
                string path = App.Settings.Prop.HomepageBackgroundOverlayMediaPath ?? string.Empty;
                return IsHomepageVideo(path) || Zerostrap.Utility.LinuxHomepageShader.IsHighResolutionImage(path);
            }
        }

        public static readonly string[] HomepageVideoExtensions =
        [
            ".mp4",
            ".m4v",
            ".webm",
            ".avi",
            ".mov",
            ".wmv",
            ".mpeg",
            ".mpg",
            ".mkv",
        ];

        public static bool IsHomepageVideo(string? path)
        {
            return System.Linq.Enumerable.Contains(
                HomepageVideoExtensions,
                System.IO.Path.GetExtension(path ?? string.Empty),
                System.StringComparer.OrdinalIgnoreCase
            );
        }

        public static string HomepageBackgroundMode
        {
            get
            {
                string mode = App.Settings.Prop.HomepageBackgroundOverlayMode ?? "Auto";
                if (mode is "Solid" or "Gradient" or "Media")
                    return mode;
                if (!string.IsNullOrWhiteSpace(App.Settings.Prop.HomepageBackgroundOverlayMediaPath))
                    return "Media";
                return App.Settings.Prop.HomepageBackgroundOverlayGradientEnabled ? "Gradient" : "Solid";
            }
        }

        public static bool AnyEnabled => RiShadeClientActive || (OverlayHub.InGame ? GameEffectsEnabled : HomepageBackgroundEnabled);

        public static bool RequiresLinuxX11Session =>
            Zerostrap.Utility.Platform.UsesLinuxHost
            && (
                App.Settings.Prop.FakeExclusiveFullscreen
                || App.Settings.Prop.FakeBorderlessFullscreen
                || App.Settings.Prop.SoberAutoFullscreen
                || App.Settings.Prop.SnapTapEnabled
                || App.Settings.Prop.DuckRobloxAudioOnUnfocus
                || App.Settings.Prop.SessionDockEnabled
                || App.Settings.Prop.ClipperEnabled
                || (App.Settings.Prop.VoidNotify && App.Settings.Prop.NotificationWindowShow && App.Settings.Prop.NotifyGameJoins)
                || HomepageBackgroundEnabled
                || App.Settings.Prop.SoberPreferXWayland
            );

        public static bool LinuxSessionIsWayland =>
            Zerostrap.Utility.Platform.UsesLinuxHost
            && (
                !string.IsNullOrWhiteSpace(System.Environment.GetEnvironmentVariable("WAYLAND_DISPLAY"))
                || string.Equals(
                    System.Environment.GetEnvironmentVariable("XDG_SESSION_TYPE"),
                    "wayland",
                    System.StringComparison.OrdinalIgnoreCase
                )
            );

        public static bool SoberHasX11Window =>
            Zerostrap.Utility.Platform.UsesLinuxHost
            && (
                !LinuxSessionIsWayland
                || (RequiresLinuxX11Session && !string.IsNullOrWhiteSpace(System.Environment.GetEnvironmentVariable("DISPLAY")))
            );

        public static string DescribeLinuxSoberSession(bool forcedX11)
        {
            if (forcedX11)
                return App.Settings.Prop.SoberPreferXWayland
                    ? "Run Roblox through XWayland is on, starting Sober on X11 so custom cursors and the Roblox window title and icon work"
                    : "Window helpers or overlays are on, starting Sober on X11 so Zerostrap can display overlays and receive the dock shortcut";
            if (LinuxSessionIsWayland && (LinuxRobloxWindow.IsEnabled || LinuxCustomCursorNeedsX11))
                return "Starting Sober natively on Wayland so the camera keeps the mouse locked, the custom cursor and Roblox window title need Run Roblox through XWayland";
            return "Starting Sober in its default display mode";
        }

        public static bool LinuxCustomCursorNeedsX11 =>
            Zerostrap.Utility.Platform.UsesLinuxHost
            && App.Settings.Prop.CursorType != Zerostrap.Enums.CursorType.Default
            && App.Settings.Prop.ModApplyTarget is Zerostrap.Enums.ModApplyTarget.Both or Zerostrap.Enums.ModApplyTarget.Player;
    }
}
