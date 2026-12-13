using System;
using System.IO;
using Microsoft.Win32;

namespace Zerostrap.Utility;

/// <summary>
/// Usa el ajuste normal de Windows "Preferencia de gráficos" para decidir qué tarjeta usa Roblox.
/// 0 = Windows decide, 1 = gráficos integrados (ahorra energía), 2 = tarjeta dedicada (más potencia).
/// Solo escribe en la configuración de Windows del usuario actual; no toca Roblox.
/// </summary>
internal static class GpuPreferenceService
{
    private const string KeyPath = @"Software\Microsoft\DirectX\UserGpuPreferences";

    public static void Apply(string? executablePath, int preference)
    {
        if (!OperatingSystem.IsWindows() || string.IsNullOrWhiteSpace(executablePath))
            return;

        try
        {
            string exe = Path.GetFullPath(executablePath);
            using RegistryKey? key = Registry.CurrentUser.CreateSubKey(KeyPath, writable: true);
            if (key is null)
                return;

            // Limpia entradas de versiones anteriores de Roblox dentro de la misma carpeta de versiones.
            string? versionsDir = Path.GetDirectoryName(Path.GetDirectoryName(exe));
            if (!string.IsNullOrEmpty(versionsDir))
            {
                foreach (string name in key.GetValueNames())
                {
                    if (!string.Equals(name, exe, StringComparison.OrdinalIgnoreCase)
                        && name.StartsWith(versionsDir + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                        && name.EndsWith("RobloxPlayerBeta.exe", StringComparison.OrdinalIgnoreCase))
                    {
                        key.DeleteValue(name, throwOnMissingValue: false);
                    }
                }
            }

            if (preference is 1 or 2)
                key.SetValue(exe, "GpuPreference=" + preference + ";", RegistryValueKind.String);
            else
                key.DeleteValue(exe, throwOnMissingValue: false);
        }
        catch (Exception ex)
        {
            App.Logger.WriteException("GpuPreferenceService::Apply", ex);
        }
    }
}
