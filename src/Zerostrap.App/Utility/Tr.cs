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
        { "Runs Roblox in Windows efficiency mode. This lowers its priority and power use, which helps battery life and background play but reduces performance in game", "Qué hace: pone a Roblox en el modo de eficiencia de Windows, que baja su prioridad y su gasto de energía. Úsalo si: juegas en segundo plano o quieres cuidar la batería. Cuidado: reduce el rendimiento dentro del juego; para jugar normal, déjalo apagado." },
        { "Choose how much CPU share Roblox gets compared to your other apps. High and Above Normal stay applied while Roblox is unfocused, background efficiency settings only lower Normal and below. Realtime is intentionally unavailable.", "Qué hace: decide cuánta CPU recibe Roblox frente a tus otras apps. Úsalo si: Roblox va a tirones por otros programas abiertos; High o Above Normal ayudan. Cuidado: no la subas si no hace falta, porque tus otras apps pueden ir más lentas. Realtime no está disponible a propósito, ya que puede bloquear tu PC." },
        { "Choose a safe Windows scheduling priority for Roblox. High and Above Normal stay applied while Roblox is unfocused, background efficiency settings only lower Normal and below. Realtime is intentionally unavailable.", "Qué hace: decide cuánta CPU recibe Roblox frente a tus otras apps. Úsalo si: Roblox va a tirones por otros programas abiertos; High o Above Normal ayudan. Cuidado: no la subas si no hace falta, porque tus otras apps pueden ir más lentas. Realtime no está disponible a propósito, ya que puede bloquear tu PC." },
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
        { "Automatic (Windows decides)", "Automático (Windows decide)" },
        { "Integrated graphics (saves power)", "Gráficos integrados (ahorra energía)" },
        { "Dedicated graphics (more power)", "Tarjeta dedicada (más potencia)" },
        { "Graphics card for Roblox", "Tarjeta gráfica para Roblox" },
        { "What it does: tells Windows which graphics chip Roblox should use. Use it if: your laptop has two (integrated and dedicated) and Roblox picks the wrong one. Careful: if your PC has only one, nothing changes. It is applied every time Roblox starts.", "Qué hace: le dice a Windows qué tarjeta gráfica debe usar Roblox. Úsalo si: tu laptop tiene dos (integrada y dedicada) y Roblox usa la equivocada. Cuidado: si tu PC tiene una sola, no cambia nada. Se aplica cada vez que se abre Roblox." },
        { "Ultra-light mode", "Modo ultraligero" },
        { "Ultra-light mode turns off optional extras that run while you play (Discord status, activity tracking, overlays and game join notifications) so Zerostrap and Roblox use as little as possible. You can turn each one back on later in Integrations.", "El modo ultraligero apaga los extras opcionales que trabajan mientras juegas (estado de Discord, seguimiento de actividad, overlays y avisos al entrar a un juego) para que Zerostrap y Roblox consuman lo mínimo. Puedes volver a encender cada uno cuando quieras en Integraciones." },
        { "Turn on ultra-light mode?\n\nThese extras will be turned off:\n•  Discord Rich Presence\n•  Activity tracking (game history, server location, Smart Join)\n•  Overlays: crosshair, keystrokes, music island and server details\n•  Game join notifications\n•  Windows efficiency mode for Roblox\n\nYour mods, FastFlags and graphics settings stay as they are.", "¿Activar el modo ultraligero?\n\nSe apagarán estos extras:\n•  Discord Rich Presence\n•  Seguimiento de actividad (historial de juegos, ubicación del servidor y Smart Join)\n•  Overlays: mira, teclas, isla de música y detalles del servidor\n•  Avisos al entrar a un juego\n•  Modo de eficiencia de Windows para Roblox\n\nTus mods, FastFlags y ajustes gráficos se quedan como están." },
        { "Ultra-light mode is on. Close and reopen the settings window to see every switch updated.", "Modo ultraligero activado. Cierra y vuelve a abrir la ventana de ajustes para ver todos los interruptores actualizados." },
        { "Hi! I'm Zero. If you're unsure about a setting, read its description before you move it. I'm here to help!", "¡Hola! Soy Zero. Si dudas de un ajuste, lee su descripción antes de moverlo. ¡Aquí estoy para ayudarte!" },
        { "Gives Roblox a larger CPU share while it is in the foreground. A custom Roblox Priority choice takes precedence.", "Le da a Roblox una parte mayor de la CPU mientras está en primer plano. Si eliges una prioridad personalizada para Roblox, esa manda." },
        { "Uses safe Above Normal scheduling while Roblox is in the foreground. A custom Roblox Priority choice takes precedence.", "Usa la prioridad segura Above Normal mientras Roblox está en primer plano. Si eliges una prioridad personalizada para Roblox, esa manda." },
        { "Lowers Roblox's CPU share while another app is active, then restores it when you return.", "Baja la parte de CPU de Roblox mientras otra aplicación está activa y la restaura cuando vuelves." },
        { "Lowers Roblox's Windows scheduling priority while another app is active, then restores it when you return.", "Baja la prioridad de Roblox en Windows mientras otra aplicación está activa y la restaura cuando vuelves." },
        { "CPU information unavailable. Automatic uses every available processor.", "No se pudo leer la información de la CPU. Automático usa todos los procesadores disponibles." },
        { "{0}, {1} physical cores, {2} logical processors. Automatic uses every available processor.", "{0}, {1} núcleos físicos, {2} procesadores lógicos. Automático usa todos los procesadores disponibles." },
        { "Frame {0} of {1}", "Fotograma {0} de {1}" },
        { "Roblox default", "Predeterminado de Roblox" },
        { "Hidden", "Oculto" },
        { "Squares", "Cuadrados" },
        { "Flat", "Plano" },
        { "Adjusted ripples", "Ondas ajustadas" },
        { "Smooth", "Suave" },
        { "Frozen", "Congelada" },
        { "Glitchy", "Con fallos" },
        { "Custom animation", "Animación personalizada" },
        { "Automatic", "Automático" },
        { "Classic", "Clásico" },
        { "Comfort", "Comodidad" },
        { "Everything", "Todo" },
        { "Intense", "Intenso" },
        { "Large", "Grande" },
        { "Small", "Pequeño" },
        { "Deuteranopia (red/green)", "Deuteranopía (rojo/verde)" },
        { "Protanopia (red/green)", "Protanopía (rojo/verde)" },
        { "Tritanopia (blue/yellow)", "Tritanopía (azul/amarillo)" },
        { "Lowest", "Muy baja" },
        { "Low", "Baja" },
        { "Medium", "Media" },
        { "High", "Alta" },
        { "Never", "Nunca" },
        { "Rounded", "Redondeado" },
        { "Slightly rounded", "Ligeramente redondeado" },
        { "Square", "Cuadrado" },
        { "Compact", "Compacto" },
        { "Custom", "Personalizado" },
        { "Default Cursor", "Cursor predeterminado" },
        { "Dot Cursor", "Cursor de punto" },
        { "Clean Cursor", "Cursor limpio" },
        { "Medium Glint", "Brillo medio" },
        { "Low Glint", "Brillo bajo" },
        { "High Glint", "Brillo alto" },
        { "After Launch", "Después de iniciar" },
        { "After 1 Day", "Después de 1 día" },
        { "After 1 Week", "Después de 1 semana" },
        { "After 2 Weeks", "Después de 2 semanas" },
        { "After 3 Weeks", "Después de 3 semanas" },
        { "After 1 Month", "Después de 1 mes" },
        { "After 2 Months", "Después de 2 meses" },
        { "After 3 Months", "Después de 3 meses" },
        { "Early 2015", "Inicios de 2015" },
        { "Late 2015", "Finales de 2015" },
        { "1 Bar", "1 barra" },
        { "No Movement", "Sin movimiento" },
        { "Minimal Movement", "Movimiento mínimo" },
        { "Medium Movement", "Movimiento medio" },
        { "High Movement", "Movimiento alto" },
        { "Ultra Movement", "Movimiento ultra" },
        { "Default Movement", "Movimiento predeterminado" },
        { "Particles, studs and shading", "Partículas, studs y sombreado" },
        { "How particles, studs and flat surfaces look", "Cómo se ven las partículas, los studs y las superficies planas" },
        { "Water", "Agua" },
        { "Waves and water animation", "Ondas y animación del agua" },
        { "Terrain", "Terreno" },
        { "Ground textures", "Texturas del suelo" },
        { "2 Bars", "2 barras" },
        { "3 Bars", "3 barras" },
        { "4 Bars", "4 barras" },
        { "5 Bars", "5 barras" },
        { "6 Bars", "6 barras" },
        { "7 Bars", "7 barras" },
        { "8 Bars", "8 barras" },
        { "9 Bars", "9 barras" },
        { "10 Bars", "10 barras" },
        { "Level 1", "Nivel 1" },
        { "Level 2", "Nivel 2" },
        { "Level 3", "Nivel 3" },
        { "Level 4", "Nivel 4" },
        { "Level 5", "Nivel 5" },
        { "Level 6", "Nivel 6" },
        { "Level 7", "Nivel 7" },
        { "Level 8", "Nivel 8" },
        { "Level 9", "Nivel 9" },
        { "Level 10", "Nivel 10" },
        { "Level 11", "Nivel 11" },
        { "Level 12", "Nivel 12" },
        { "Level 13", "Nivel 13" },
        { "Level 14", "Nivel 14" },
        { "Level 15", "Nivel 15" },
        { "Level 16", "Nivel 16" },
        { "Level 17", "Nivel 17" },
        { "Level 18", "Nivel 18" },
        { "Level 19", "Nivel 19" },
        { "Level 20", "Nivel 20" },
        { "Level 21", "Nivel 21" },
        { "Continuous guide", "Guía continua" },
        { "Shows a short explanation every time you change a setting that affects the game: what it does and what it causes. It is only text and uses almost nothing.", "Muestra una explicación corta cada vez que cambias un ajuste que afecta al juego: qué hace y qué provoca. Es solo texto y casi no consume nada." },
        { "Low-end PC mode", "Modo PC modesta" },
        { "Turn on the low-end PC profile?\n\nIt sets:\n•  Roblox graphics quality to the minimum and a 30 FPS limit\n•  Low textures and no edge smoothing\n•  Turns off extras: Discord, activity tracking, overlays and join notices\n•  Zerostrap's window without transparency effects\n\nYour mods and your other FastFlags are not touched. You can change anything later in Settings.", "¿Activar el perfil para PCs modestas?\n\nEsto hace:\n•  Calidad gráfica de Roblox al mínimo y límite de 30 FPS\n•  Texturas bajas y sin suavizado de bordes\n•  Apaga extras: Discord, seguimiento de actividad, overlays y avisos al entrar a un juego\n•  Deja la ventana de Zerostrap sin efectos de transparencia\n\nNo toca tus mods ni tus demás FastFlags. Puedes cambiar cualquier cosa después en Ajustes." },
        { "I detected a modest PC ({0} cores and {1:0.0} GB of RAM). Turn on the low-end PC profile?\n\nIt sets:\n•  Roblox graphics quality to the minimum and a 30 FPS limit\n•  Low textures and no edge smoothing\n•  Turns off extras: Discord, activity tracking, overlays and join notices\n•  Zerostrap's window without transparency effects\n\nYour mods and your other FastFlags are not touched. You can change anything later in Settings.", "Detecté que tu PC es modesta ({0} núcleos y {1:0.0} GB de RAM). ¿Quieres activar el perfil para PCs modestas?\n\nEsto hace:\n•  Calidad gráfica de Roblox al mínimo y límite de 30 FPS\n•  Texturas bajas y sin suavizado de bordes\n•  Apaga extras: Discord, seguimiento de actividad, overlays y avisos al entrar a un juego\n•  Deja la ventana de Zerostrap sin efectos de transparencia\n\nNo toca tus mods ni tus demás FastFlags. Puedes cambiar cualquier cosa después en Ajustes." },
        { "Low-end PC profile is on. Open Roblox from Zerostrap so the new graphics settings get applied. If you still lag, also try the option to launch Roblox without Zerostrap (Settings > Game) to free more memory.", "Perfil para PC modesta activado. Abre Roblox desde Zerostrap para que se apliquen los gráficos nuevos. Si aún notas lag, prueba también la opción de abrir Roblox sin Zerostrap (Ajustes → Juego) para liberar más memoria." },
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
