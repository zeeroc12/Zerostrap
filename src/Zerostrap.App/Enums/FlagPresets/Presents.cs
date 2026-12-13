using Zerostrap.Models.Attributes;

namespace Zerostrap.Enums.FlagPresets;

public enum Presents
{
    [EnumName(FromTranslation = "Common.Automatic")]
    Default,
    [EnumName(StaticName = "Stoofs FFlags")]
    Stoofs
}
