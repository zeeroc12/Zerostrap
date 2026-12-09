using Zerostrap.Models.Attributes;

namespace Zerostrap.Enums.FlagPresets;

public enum LightingMode
{
    Default,
    Voxel,
    ShadowMap,
    Future,
    [EnumName(StaticName = "Unified (Phase 4)")]
    Unified
}
