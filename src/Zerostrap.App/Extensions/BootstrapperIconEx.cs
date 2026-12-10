using System;
using System.Collections.Generic;
using System.Drawing;
using Zerostrap.Enums;
using Zerostrap.Properties;

namespace Zerostrap.Extensions;

internal static class BootstrapperIconEx
{
    public static IReadOnlyCollection<BootstrapperIcon> Selections { get; } = new BootstrapperIcon[14]
    {
        BootstrapperIcon.IconZerostrap,
        BootstrapperIcon.IconZeroRojo,
        BootstrapperIcon.IconZeroCian,
        BootstrapperIcon.IconZeroVerde,
        BootstrapperIcon.IconZeroRosa,
        BootstrapperIcon.IconZeroBlanco,
        BootstrapperIcon.Icon2022,
        BootstrapperIcon.Icon2019,
        BootstrapperIcon.Icon2017,
        BootstrapperIcon.IconLate2015,
        BootstrapperIcon.IconEarly2015,
        BootstrapperIcon.Icon2011,
        BootstrapperIcon.Icon2008,
        BootstrapperIcon.IconCustom
    };

    public static Icon GetIcon(this BootstrapperIcon icon)
    {
        switch (icon)
        {
            case BootstrapperIcon.IconCustom:
                {
                    Icon? icon2 = null;
                    string bootstrapperIconCustomLocation = App.Settings.Prop.BootstrapperIconCustomLocation;
                    if (string.IsNullOrEmpty(bootstrapperIconCustomLocation))
                    {
                        App.Logger.WriteLine("BootstrapperIconEx::GetIcon", "Warning: custom icon is not set.");
                    }
                    else
                    {
                        try
                        {
                            icon2 = new Icon(bootstrapperIconCustomLocation);
                        }
                        catch (Exception ex)
                        {
                            App.Logger.WriteLine("BootstrapperIconEx::GetIcon", "Failed to load custom icon!");
                            App.Logger.WriteException("BootstrapperIconEx::GetIcon", ex);
                        }
                    }
                    return icon2 ?? Zerostrap.Properties.Resources.IconZerostrap;
                }
            case BootstrapperIcon.IconZerostrap:
                return Zerostrap.Utility.Branding.CreateDrawingIcon() ?? Zerostrap.Properties.Resources.IconZerostrap;
            case BootstrapperIcon.IconZeroRojo:
                return Zerostrap.Properties.Resources.IconZeroRojo;
            case BootstrapperIcon.IconZeroCian:
                return Zerostrap.Properties.Resources.IconZeroCian;
            case BootstrapperIcon.IconZeroVerde:
                return Zerostrap.Properties.Resources.IconZeroVerde;
            case BootstrapperIcon.IconZeroRosa:
                return Zerostrap.Properties.Resources.IconZeroRosa;
            case BootstrapperIcon.IconZeroBlanco:
                return Zerostrap.Properties.Resources.IconZeroBlanco;
            case BootstrapperIcon.Icon2008:
                return Zerostrap.Properties.Resources.Icon2008;
            case BootstrapperIcon.Icon2011:
                return Zerostrap.Properties.Resources.Icon2011;
            case BootstrapperIcon.IconEarly2015:
                return Zerostrap.Properties.Resources.IconEarly2015;
            case BootstrapperIcon.IconLate2015:
                return Zerostrap.Properties.Resources.IconLate2015;
            case BootstrapperIcon.Icon2017:
                return Zerostrap.Properties.Resources.Icon2017;
            case BootstrapperIcon.Icon2019:
                return Zerostrap.Properties.Resources.Icon2019;
            case BootstrapperIcon.Icon2022:
                return Zerostrap.Properties.Resources.Icon2022;
            default:
                return Zerostrap.Properties.Resources.IconZerostrap;
        }
    }
}
