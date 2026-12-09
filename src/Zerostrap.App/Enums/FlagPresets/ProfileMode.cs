using Zerostrap.Models.Attributes;

namespace Zerostrap.Enums.FlagPresets;

public enum ProfileMode
{
    [EnumName(FromTranslation = "Common.Automatic")]
    Default,
    [EnumName(StaticName = "Zerostraps Official")]
    Zerostrap,
    [EnumName(StaticName = "Stoofs")]
    Stoof
}
