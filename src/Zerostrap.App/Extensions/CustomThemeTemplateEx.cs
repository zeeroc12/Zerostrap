using Zerostrap.Enums;

namespace Zerostrap.Extensions;

internal static class CustomThemeTemplateEx
{
    public static string GetFileName(this CustomThemeTemplate template)
    {
        return $"CustomBootstrapperTemplate_{template}.xml";
    }
}
