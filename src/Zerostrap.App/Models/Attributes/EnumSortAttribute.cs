using System;

namespace Zerostrap.Models.Attributes;

[AttributeUsage(AttributeTargets.Field)]
internal sealed class EnumSortAttribute : Attribute
{
    public int Order { get; set; }
}
