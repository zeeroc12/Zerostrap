using System;
using System.Drawing;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Zerostrap.Enums;
using Zerostrap.Resources;
using Zerostrap.UI;

namespace Zerostrap.Extensions;

public static class IconEx
{
    public static Icon GetSized(this Icon icon, int width, int height)
    {
        if (!Zerostrap.Utility.Platform.IsWindows)
        {
            return icon;
        }
        return new Icon(icon, new Size(width, height));
    }

    public static ImageSource GetBootstrapperWindowIcon()
    {
        return GetIconSource(App.Settings.Prop.ActiveBootstrapperIcon);
    }

    internal static BitmapSource? LoadPortableIcon(BootstrapperIcon icon, int decodeWidth, string? customLocation = null)
    {
        if (icon == BootstrapperIcon.IconCustom)
        {
            string custom = customLocation ?? App.Settings.Prop.BootstrapperIconCustomLocation;
            if (!string.IsNullOrEmpty(custom) && File.Exists(custom))
            {
                try
                {
                    BitmapSource? loaded = UsesFrameDecoder(custom)
                        ? Zerostrap.Utility.AnimatedIcon.LoadFirstFrame(custom, decodeWidth)
                        : Zerostrap.Utility.SafeImaging.FromBytes(File.ReadAllBytes(custom), decodeWidth);
                    if (loaded != null)
                    {
                        return loaded;
                    }
                }
                catch (Exception ex)
                {
                    App.Logger?.WriteLine("IconEx::LoadPortableIcon", "Could not read the custom icon: " + ex.Message);
                }
            }
            icon = BootstrapperIcon.IconZerostrap;
        }

        if (icon == BootstrapperIcon.IconZerostrap)
        {
            BitmapSource? branded = Zerostrap.Utility.Branding.LoadIcon(decodeWidth);
            if (branded != null)
            {
                return branded;
            }
        }

        string assembly = typeof(IconEx).Assembly.GetName().Name ?? "Zerostrap";
        foreach (string candidate in new[]
        {
            "pack://application:,,,/Resources/" + icon + ".ico",
            "pack://application:,,,/" + assembly + ";component/Resources/" + icon + ".ico"
        })
        {
            BitmapSource? source = Zerostrap.Utility.SafeImaging.FromUri(new Uri(candidate, UriKind.Absolute), decodeWidth);
            if (source != null)
            {
                return source;
            }
        }

        return null;
    }

    private static bool UsesFrameDecoder(string path) =>
        Zerostrap.Utility.AnimatedIcon.IsAnimatable(path) || Path.GetExtension(path).Equals(".cur", StringComparison.OrdinalIgnoreCase);

    public static ImageSource GetIconSource(BootstrapperIcon icon, string? customLocation = null)
    {
        if (!Zerostrap.Utility.Platform.IsWindows)
        {
            BitmapSource? portable = LoadPortableIcon(icon, 128, customLocation);
            if (portable != null)
            {
                return portable;
            }
        }

        if (icon == BootstrapperIcon.IconCustom)
        {
            string custom = customLocation ?? App.Settings.Prop.BootstrapperIconCustomLocation;
            if (!string.IsNullOrEmpty(custom) && File.Exists(custom) && UsesFrameDecoder(custom))
            {
                BitmapSource? frame = Zerostrap.Utility.AnimatedIcon.LoadFirstFrame(custom, 128);
                if (frame != null)
                {
                    return frame;
                }
            }
            else if (!string.IsNullOrEmpty(custom) && File.Exists(custom))
            {
                ImageSource? loaded = DecodeIcon(() => File.OpenRead(custom));
                if (loaded != null)
                {
                    return loaded;
                }
                BitmapSource? fallback = Zerostrap.Utility.SafeImaging.FromFile(custom, 128);
                if (fallback != null)
                {
                    return fallback;
                }
            }
            icon = BootstrapperIcon.IconZerostrap;
        }

        if (Zerostrap.Utility.Platform.IsWindows)
        {
            try
            {
                return icon.GetIcon().GetImageSource();
            }
            catch (Exception ex)
            {
                App.Logger?.WriteLine("IconEx::GetIconSource", "System.Drawing fallback failed: " + ex.Message);
            }
        }

        Uri packUri = new("pack://application:,,,/Zerostrap.png", UriKind.Absolute);
        if (!Zerostrap.Utility.Platform.IsWindows)
        {
            ImageSource? decoded = DecodeIcon(() => System.Windows.Application.GetResourceStream(packUri)?.Stream);
            if (decoded != null)
            {
                return decoded;
            }
        }

        return Zerostrap.Utility.SafeImaging.FromUri(packUri)!;
    }

    private static ImageSource? DecodeIcon(Func<Stream?> open)
    {
        try
        {
            using Stream? stream = open();
            if (stream == null)
            {
                return null;
            }
            using MemoryStream buffer = new MemoryStream();
            stream.CopyTo(buffer);
            buffer.Position = 0L;
            ImageSource source = GetLargestFrame(buffer);
            source.Freeze();
            return source;
        }
        catch
        {
            return null;
        }
    }

    public static ImageSource GetImageSource(this Icon icon, bool handleException = true)
    {
        using MemoryStream memoryStream = new MemoryStream();
        icon.Save(memoryStream);
        memoryStream.Position = 0L;
        if (handleException)
        {
            try
            {
                return GetLargestFrame(memoryStream);
            }
            catch (Exception ex)
            {
                App.Logger.WriteException("IconEx::GetImageSource", ex);
                Frontend.ShowMessageBox(string.Format(Strings.Dialog_IconLoadFailed, ex.Message));
                return BootstrapperIcon.IconZerostrap.GetIcon().GetImageSource(handleException: false);
            }
        }
        return GetLargestFrame(memoryStream);
    }

    private static BitmapFrame GetLargestFrame(MemoryStream stream)
    {
        BitmapDecoder decoder = BitmapDecoder.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
        BitmapFrame best = decoder.Frames[0];
        foreach (BitmapFrame frame in decoder.Frames)
        {
            if (frame.PixelWidth > best.PixelWidth)
            {
                best = frame;
            }
        }
        return best;
    }
}
