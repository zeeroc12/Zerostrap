using Zerostrap.Models.Attributes;

namespace Zerostrap.Enums;

public enum BootstrapperStyle
{
    VistaDialog,
    LegacyDialog2008,
    LegacyDialog2011,
    ProgressDialog,
    ClassicFluentDialog,
    ByfronDialog,
    [EnumName(StaticName = "Zerostrap")]
    FluentDialog,
    FluentAeroDialog,
    CustomDialog
}
