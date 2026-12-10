using System;
using System.Collections.Generic;
using System.Globalization;

namespace Zerostrap.Utility;

/// <summary>
/// Traducciones ligeras para textos que todavía no están en los archivos de idioma.
/// Si el idioma no es español, o no hay traducción, se muestra el texto original en inglés.
/// </summary>
internal static class Tr
{
    private static readonly Dictionary<string, string> Spanish = new(StringComparer.Ordinal)
    {
        { "Gives Roblox the smallest CPU share while another app is active. This helps battery life and background apps but lowers Roblox performance while it is unfocused.", "Le da a Roblox la menor parte de la CPU mientras otra aplicación está activa. Ayuda a la batería y a las apps en segundo plano, pero baja el rendimiento de Roblox cuando no lo tienes en primer plano." },
        { "Runs Roblox in Windows efficiency mode. This lowers its priority and power use, which helps battery life and background play but reduces performance in game", "Ejecuta Roblox en el modo de eficiencia de Windows. Baja su prioridad y su consumo de energía, lo que ayuda a la batería y a jugar en segundo plano, pero reduce el rendimiento dentro del juego." },
        { "Choose how much CPU share Roblox gets compared to your other apps. High and Above Normal stay applied while Roblox is unfocused, background efficiency settings only lower Normal and below. Realtime is intentionally unavailable.", "Elige cuánta parte de la CPU recibe Roblox frente a tus otras apps. Las opciones High y Above Normal se mantienen aunque Roblox no esté en primer plano; los ajustes de eficiencia en segundo plano solo bajan Normal o menos. Realtime no está disponible a propósito." },
        { "Choose a safe Windows scheduling priority for Roblox. High and Above Normal stay applied while Roblox is unfocused, background efficiency settings only lower Normal and below. Realtime is intentionally unavailable.", "Elige una prioridad segura de Windows para Roblox. Las opciones High y Above Normal se mantienen aunque Roblox no esté en primer plano; los ajustes de eficiencia en segundo plano solo bajan Normal o menos. Realtime no está disponible a propósito." },
        { "You have {0} free to allocate.", "Tienes {0} libres para asignar." },
        { "Roblox is not installed yet. Launch it once through Zerostrap, after that it opens without Zerostrap.", "Roblox todavía no está instalado. Ábrelo una vez con Zerostrap; después se abre sin Zerostrap." },
        { "Compression was cancelled, Roblox stays uncompressed.", "Se canceló la compresión; Roblox sigue sin comprimir." },
        { "Unpacking was cancelled, the rest unpacks when you launch Roblox.", "Se canceló la descompresión; lo que falta se descomprime cuando inicies Roblox." },
        { "Nothing to compress right now. Roblox gets compressed after it closes.", "No hay nada que comprimir ahora. Roblox se comprime después de cerrarse." },
        { "Roblox is fully unpacked.", "Roblox está completamente descomprimido." },
        { "Roblox will be reinstalled on the next launch", "Roblox se reinstalará en el próximo inicio" },
        { "Reinstall on next launch cancelled", "Se canceló la reinstalación en el próximo inicio" },
        { "Fetching latest deploy info, please wait...", "Buscando la información más reciente del despliegue, espera un momento..." },
        { "The channel is unavailable or private. Please change the channel or try again later.\nError: ", "El canal no está disponible o es privado. Cambia de canal o inténtalo de nuevo más tarde.\nError: " },
        { "Roblox deployment services could not be reached. Please check your connection and try again.\nError: ", "No se pudo conectar con los servicios de despliegue de Roblox. Revisa tu conexión e inténtalo de nuevo.\nError: " },
        { "Medium (recommended)", "Medio (recomendado)" },
        { "Low (best performance)", "Bajo (máximo rendimiento)" },
        { "High (best quality)", "Alto (más calidad)" },
        { "Keep my FPS limit", "Mantener mi límite de FPS" },
        { "Pick a mode and press Apply. Low gives you the most FPS and the least lag, Medium balances looks and speed (default), High favors quality. Roblox only accepts a short list of official flags, so each mode also sets the in-game graphics quality for you. You can change everything later.", "Elige un modo y dale a Aplicar. Bajo te da más FPS y menos lag, Medio equilibra imagen y velocidad (es el recomendado) y Alto prioriza la calidad. Roblox solo acepta una lista corta de flags oficiales, así que cada modo también ajusta la calidad gráfica del juego. Luego puedes cambiar lo que quieras." },
        { "Choose a recommended profile first.", "Primero elige un perfil recomendado." },
        { "The recommended flags could not be applied: ", "No se pudieron aplicar los ajustes recomendados: " },
        { "{0} mode applied.", "Modo {0} aplicado." },
        { "Roblox graphics quality: level {0}", "Calidad gráfica de Roblox: nivel {0}" },
        { "Textures and anti-aliasing: {0} flags updated", "Texturas y antialiasing: {0} ajustes actualizados" },
        { "FPS limit: {0} FPS", "Límite de FPS: {0} FPS" },
        { "Your other settings were left unchanged. You can change any of this later.", "Tus demás ajustes no se tocaron. Puedes cambiar lo que quieras después." },
        { "Open Roblox once so Zerostrap can adjust the in-game graphics settings.", "Abre Roblox una vez para que Zerostrap pueda ajustar los gráficos del juego." },
        {
            "Roblox will open straight from your browser, without Zerostrap starting first. Launching from Zerostrap still updates Roblox and applies your mods, then Zerostrap closes as soon as Roblox starts.\n\n" +
            "These stop working:\n" +
            "•  Overlays, including the FPS counter, crosshair, classic topbar and homepage background\n" +
            "•  RiShade shaders, anti aliasing, frame generation and fake fullscreen\n" +
            "•  Discord Rich Presence\n" +
            "•  Game history, server location and Smart Join\n" +
            "•  Custom window title, game icon and borderless window\n" +
            "•  Process priority and the other performance boosts\n" +
            "•  Double movement, and Snap Tap while Zerostrap is closed\n" +
            "•  Custom integrations that open or close apps with Roblox\n" +
            "•  Multiple Roblox instances\n" +
            "•  Roblox updates, so launch through Zerostrap now and then to update it\n" +
            "•  Relaunching after a startup crash, and install compression\n" +
            "•  The Zerostrap launch screen\n\n" +
            "Your FastFlags and mods keep working as they were at your last launch through Zerostrap. New changes to them only apply after you launch through Zerostrap again.\n\n" +
            "Turn this on?",
            "Roblox se abrirá directo desde tu navegador, sin que Zerostrap arranque primero. Si lo abres desde Zerostrap, igual actualiza Roblox y aplica tus mods, y luego Zerostrap se cierra en cuanto Roblox inicia.\n\nEstas cosas dejan de funcionar:\n•  Overlays, incluidos el contador de FPS, la mira, la barra superior clásica y el fondo de la página de inicio\n•  Shaders de RiShade, antialiasing, generación de fotogramas y pantalla completa falsa\n•  Discord Rich Presence\n•  Historial de juegos, ubicación del servidor y Smart Join\n•  Título de ventana personalizado, icono del juego y ventana sin bordes\n•  Prioridad del proceso y las demás mejoras de rendimiento\n•  Doble movimiento, y Snap Tap mientras Zerostrap está cerrado\n•  Integraciones personalizadas que abren o cierran apps junto con Roblox\n•  Varias instancias de Roblox\n•  Las actualizaciones de Roblox, así que abre Zerostrap de vez en cuando para actualizarlo\n•  Reintentar tras un fallo al iniciar y la compresión de la instalación\n•  La pantalla de inicio de Zerostrap\n\nTus FastFlags y mods siguen funcionando como estaban en tu último inicio con Zerostrap. Los cambios nuevos solo se aplican cuando vuelvas a iniciar con Zerostrap.\n\n¿Quieres activarlo?"
        },
    };

    public static string T(string english)
    {
        if (CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "es" && Spanish.TryGetValue(english, out string? spanish))
        {
            return spanish;
        }

        return english;
    }
}
