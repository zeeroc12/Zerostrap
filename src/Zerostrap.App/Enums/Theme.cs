using Zerostrap.Models.Attributes;

namespace Zerostrap.Enums;

public enum Theme
{
    [EnumName(FromTranslation = "Common.SystemDefault")]
    Default,
    Dark,
    Light,
    Zerostrap,
    UltraGray,
    Berry,
    Blue,
    Cyan,
    Green,
    Orange,
    Pink,
    Purple,
    Red,
    Yellow,
    Custom
}
