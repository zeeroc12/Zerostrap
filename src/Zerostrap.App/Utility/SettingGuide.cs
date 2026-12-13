using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace Zerostrap.Utility;

/// <summary>
/// Guía continua: cuando el usuario cambia un ajuste que afecta al juego, muestra qué hace y qué provoca.
/// Es solo texto, se muestra con un pequeño retraso y no corre nada mientras se juega.
/// </summary>
internal static class SettingGuide
{
    private sealed class Entry
    {
        public string TitleEs = "";
        public string TitleEn = "";
        public string OnEs = "";
        public string OnEn = "";
        public string? OffEs;
        public string? OffEn;
        public bool Careful;
    }

    private static readonly Dictionary<string, Entry> Entries = new(StringComparer.Ordinal);
    private static long _lastInteraction;
    private static System.Windows.Threading.DispatcherTimer? _timer;
    private static object? _pendingViewModel;
    private static string? _pendingProperty;

    public static event Action<string, string, bool>? GuideReady;

    private static void B(string property, string titleEs, string titleEn, string onEs, string onEn, string offEs, string offEn, bool careful)
    {
        Entries[property] = new Entry { TitleEs = titleEs, TitleEn = titleEn, OnEs = onEs, OnEn = onEn, OffEs = offEs, OffEn = offEn, Careful = careful };
    }

    private static void V(string property, string titleEs, string titleEn, string es, string en)
    {
        Entries[property] = new Entry { TitleEs = titleEs, TitleEn = titleEn, OnEs = es, OnEn = en };
    }

    static SettingGuide()
    {
        B("TasxOptimization", "Optimización TASX", "TASX optimization", "Roblox va a máxima velocidad mientras está en primer plano y se limita cuando cambias de ventana: menos consumo en segundo plano.", "Roblox runs at full speed while in the foreground and is limited when you switch windows: less background usage.", "Roblox mantiene el mismo ritmo aunque estés en otra ventana y puede gastar más recursos en segundo plano.", "Roblox keeps the same pace even when you are in another window and may use more resources in the background.", false);
        B("ReduceMemoryOutOfFocus", "Liberar memoria en segundo plano", "Free memory in the background", "Si Roblox queda un rato en segundo plano, libera la memoria que no usa. No cambia tus FPS mientras juegas.", "If Roblox stays in the background for a while, it frees the memory it is not using. It does not change your FPS while you play.", "Roblox conserva toda su memoria aunque esté en segundo plano.", "Roblox keeps all its memory even when it is in the background.", false);
        B("FakeBorderlessFullscreen", "Pantalla completa sin bordes (simulada)", "Borderless fullscreen (simulated)", "Simula la pantalla completa con una ventana sin bordes. Cambiar de ventana es más cómodo, pero puede costar algo de rendimiento.", "Simulates fullscreen with a borderless window. Switching windows is easier, but it can cost some performance.", "Vuelves a la pantalla completa normal.", "You go back to normal fullscreen.", true);
        B("FakeExclusiveFullscreen", "Pantalla completa exclusiva (simulada)", "Exclusive fullscreen (simulated)", "Simula la pantalla completa exclusiva. Es cómodo, pero puede costar algo de rendimiento en PCs modestas.", "Simulates exclusive fullscreen. It is convenient, but it can cost some performance on modest PCs.", "Vuelves a la pantalla completa normal.", "You go back to normal fullscreen.", true);
        B("HideFullscreenTitleBar", "Ocultar la barra de título", "Hide the title bar", "Oculta la barra de título de Roblox en pantalla completa. No afecta al rendimiento.", "Hides Roblox's title bar in fullscreen. It does not affect performance.", "La barra de título puede aparecer al llevar el ratón arriba. No afecta al rendimiento.", "The title bar can appear when you move the mouse to the top. It does not affect performance.", false);
        B("WebCustomBackgroundEnabled", "Fondo web personalizado", "Custom web background", "Dibuja un fondo web detrás de la interfaz: gasta más memoria y gráficos. En una PC modesta conviene dejarlo apagado.", "Draws a web background behind the interface: it uses more memory and graphics. On a modest PC it is best left off.", "Sin fondo web: la interfaz es más ligera.", "No web background: the interface is lighter.", true);
        B("WebCustomBackgroundBlur", "Desenfoque del fondo web", "Web background blur", "El desenfoque del fondo web cuesta bastante GPU. En gráficos integrados puede hacer lenta la ventana.", "The web background blur costs a lot of GPU. On integrated graphics it can make the window slow.", "Sin desenfoque: más ligero.", "No blur: lighter.", true);
        B("RenameClientToEurotrucks2", "Compatibilidad con shaders", "Shader support", "Cambia el nombre del ejecutable de Roblox para que los shaders de la tarjeta gráfica funcionen. Los shaders cuestan MUCHO rendimiento y necesitan una tarjeta compatible: en una PC modesta no lo actives.", "Renames the Roblox executable so graphics card shaders work. Shaders cost a LOT of performance and need a compatible card: do not turn it on for a modest PC.", "Roblox mantiene su nombre normal.", "Roblox keeps its normal name.", true);
        B("MultiAccount", "Varias cuentas", "Multiple accounts", "Si abres varias instancias de Roblox a la vez, cada una gasta memoria y CPU. Con 4 GB de RAM no es recomendable.", "If you open several Roblox instances at once, each one uses memory and CPU. With 4 GB of RAM it is not recommended.", "Una sola instancia de Roblox a la vez: es lo más ligero.", "One Roblox instance at a time: it is the lightest.", true);
        B("RobloxEfficiencyMode", "Modo de eficiencia", "Efficiency mode", "Pone a Roblox en el modo de eficiencia de Windows: baja su prioridad y su gasto de energía. Ayuda a la batería, pero reduce el rendimiento dentro del juego.", "Puts Roblox in Windows efficiency mode: it lowers its priority and power use. It helps the battery but reduces in-game performance.", "Roblox corre con prioridad normal. Es lo mejor para jugar.", "Roblox runs at normal priority. It is the best for playing.", true);
        B("RobloxMemoryLimitEnabled", "Límite de memoria de Roblox", "Roblox memory limit", "Limita la RAM que puede usar Roblox. Si el límite es muy bajo, Roblox puede dar tirones o cerrarse. Deja siempre al menos 1.5 GB libres para Windows.", "Limits the RAM Roblox can use. If the limit is too low, Roblox can stutter or close. Always leave at least 1.5 GB free for Windows.", "Roblox usa la memoria que necesite, sin tope.", "Roblox uses the memory it needs, with no cap.", true);
        B("CompressRobloxInstalls", "Comprimir Roblox", "Compress Roblox", "Guarda Roblox comprimido (unos 40% menos de disco). Al abrirlo se descomprime y gasta CPU y tiempo: en un Celeron tardará más.", "Stores Roblox compressed (about 40% less disk). It is unpacked when you open it and uses CPU and time: on a Celeron it will take longer.", "Roblox queda sin comprimir: abre más rápido y gasta más disco.", "Roblox stays uncompressed: it opens faster and uses more disk.", true);
        B("NotifyGameJoins", "Avisos al entrar a un juego", "Game join notices", "Muestra un aviso cada vez que entras a un juego. Gasta un poco de memoria extra.", "Shows a notice every time you join a game. It uses a little extra memory.", "Sin avisos al entrar a un juego: un poco más ligero.", "No notices when joining a game: slightly lighter.", true);
        B("LaunchWithoutZerostrap", "Abrir Roblox sin Zerostrap", "Launch Roblox without Zerostrap", "Roblox se abre sin Zerostrap en memoria: es lo que más RAM libera en PCs de 4 GB. Se apagan overlays, Discord, historial y otras funciones.", "Roblox opens without Zerostrap in memory: it frees the most RAM on 4 GB PCs. Overlays, Discord, history and other features stop working.", "Zerostrap se queda abierto mientras abre Roblox y activa sus funciones, a cambio de memoria.", "Zerostrap stays open while Roblox runs and keeps its features, at the cost of memory.", false);
        B("UpdateRoblox", "Actualizaciones de Roblox", "Roblox updates", "Roblox se actualiza con normalidad.", "Roblox updates normally.", "Roblox no se actualizará. Con versiones viejas puede dejar de abrir; úsalo solo en casos especiales.", "Roblox will not update. Old versions may stop opening; use this only in special cases.", false);
        B("AllowPreReleaseUpdates", "Versiones de prueba", "Test builds", "Recibes versiones de prueba de Roblox: están menos probadas y pueden fallar.", "You get Roblox test builds: they are less tested and can break.", "Solo versiones estables.", "Stable versions only.", true);
        B("FRMQualityOverrideEnabled", "Forzar calidad gráfica", "Force graphics quality", "Fuerza el nivel de calidad gráfica de Roblox ignorando lo que pida cada juego. Nivel bajo = más FPS; algunos juegos pueden verse mal.", "Forces Roblox's graphics quality level, ignoring what each game asks for. Low level = more FPS; some games may look bad.", "Cada juego decide su propia calidad.", "Each game decides its own quality.", false);
        B("LowPolyMeshes", "Modelos de pocos polígonos", "Low-poly meshes", "Usa modelos con menos polígonos: más FPS, menos detalle.", "Uses models with fewer polygons: more FPS, less detail.", "Modelos con su detalle normal.", "Models with their normal detail.", false);
        B("MeshQualityEnabled", "Detalle de modelos", "Model detail", "Controla el detalle de los modelos: bajarlo da más FPS y subirlo los cuesta.", "Controls model detail: lowering it gives more FPS and raising it costs them.", "Cada juego decide el detalle de sus modelos.", "Each game decides its model detail.", false);
        B("FixDisplayScaling", "Calidad con escalado de pantalla", "Quality with display scaling", "Evita que Roblox baje la calidad por el escalado de pantalla de Windows. Se ve más nítido, pero cuesta FPS en PCs modestas.", "Stops Roblox from lowering quality because of Windows display scaling. It looks sharper but costs FPS on modest PCs.", "Roblox puede bajar la calidad si usas escalado de pantalla: más FPS, menos nitidez.", "Roblox may lower quality if you use display scaling: more FPS, less sharpness.", true);
        B("EnableGraySky", "Cielo gris", "Gray sky", "Cielo gris sin texturas: ahorra un poco de memoria de video.", "Gray sky with no textures: saves a little video memory.", "Cielo normal.", "Normal sky.", false);
        B("ShadersEnabled", "Shaders", "Shaders", "Activa shaders (efectos extra de luz y sombra). Se ven mejor pero cuestan MUCHO rendimiento: en una PC modesta no lo actives.", "Turns on shaders (extra light and shadow effects). They look better but cost a LOT of performance: do not turn them on for a modest PC.", "Sin shaders: lo mejor para el rendimiento.", "No shaders: best for performance.", true);
        B("TextureTerrainEnabled", "Texturas del suelo", "Ground textures", "Cambia las texturas del suelo de Roblox: puede ahorrar memoria de video, pero cambia cómo se ve el terreno en todos los juegos.", "Changes Roblox's ground textures: it can save video memory but changes how terrain looks in every game.", "Texturas de suelo originales.", "Original ground textures.", false);
        B("VignetteEnabled", "Viñeta", "Vignette", "Viñeta: bordes oscuros en la pantalla. Es solo un efecto visual; apagarlo ahorra un poco de GPU.", "Vignette: dark screen edges. It is only a visual effect; turning it off saves a little GPU.", "Sin viñeta: un poco más ligero.", "No vignette: slightly lighter.", true);
        B("ReducedMotion", "Movimiento reducido", "Reduced motion", "Reduce las animaciones de la interfaz de Roblox: más ligero y cómodo.", "Reduces Roblox interface animations: lighter and more comfortable.", "Animaciones normales.", "Normal animations.", false);
        B("Fullscreen", "Pantalla completa de Roblox", "Roblox fullscreen", "Roblox usa pantalla completa, que suele rendir un poco mejor que en ventana.", "Roblox uses fullscreen, which usually performs a little better than windowed.", "Roblox en ventana: más cómodo, puede rendir algo menos.", "Roblox windowed: more convenient, may perform slightly worse.", false);
        B("BlockTelemetry", "Bloquear telemetría", "Block telemetry", "Bloquea la telemetría de Roblox (necesita administrador una vez). Ahorra algo de red; si luego tienes problemas de conexión, apágalo.", "Blocks Roblox telemetry (needs admin once). It saves a bit of network; if you get connection problems afterwards, turn it off.", "La telemetría vuelve a funcionar con normalidad.", "Telemetry works normally again.", false);
        B("RobloxSystemTray", "Ícono en la bandeja", "Tray icon", "Ícono en la bandeja mientras juegas: un poco de memoria extra.", "Tray icon while you play: a little extra memory.", "Sin ícono en la bandeja: más ligero.", "No tray icon: lighter.", true);
        B("UncapFPS", "Quitar el tope de FPS", "Uncap FPS", "Quita el tope de FPS. En una PC modesta puede calentar el equipo y dar FPS inestables: mejor limita a lo que tu PC sostiene.", "Removes the FPS cap. On a modest PC it can heat the machine and give unstable FPS: better limit it to what your PC can hold.", "El tope de FPS sigue activo: movimiento más estable.", "The FPS cap stays on: steadier movement.", true);
        B("ActivityTrackingEnabled", "Seguimiento de actividad", "Activity tracking", "Zerostrap vigila el registro del juego para mostrar historial, ubicación del servidor y Smart Join. Es un proceso extra mientras juegas.", "Zerostrap watches the game log to show history, server location and Smart Join. It is an extra process while you play.", "Sin seguimiento de actividad: se pierden historial y Smart Join, pero consume menos.", "No activity tracking: history and Smart Join are lost, but it uses less.", true);
        B("DiscordActivityEnabled", "Estado de Discord", "Discord status", "Muestra tu juego en Discord con un proceso extra y llamadas de red. Con 4 GB de RAM, apagarlo ahorra recursos.", "Shows your game on Discord with an extra process and network calls. With 4 GB of RAM, turning it off saves resources.", "Sin estado de Discord: más ligero.", "No Discord status: lighter.", true);
        B("ShowServerDetailsEnabled", "Detalles del servidor", "Server details", "Consulta datos del servidor mientras juegas, con uso extra de red.", "Queries server data while you play, with extra network use.", "Sin consultas extra del servidor: más ligero.", "No extra server queries: lighter.", true);
        B("ServerLocationGame", "Ubicación del servidor", "Server location", "Consulta la ubicación del servidor del juego: usa red extra.", "Looks up the game server's location: it uses extra network.", "Sin consulta de ubicación: más ligero.", "No location lookup: lighter.", true);
        B("DuckRobloxAudio", "Bajar el audio de Roblox", "Duck Roblox audio", "Baja el audio de Roblox cuando otra app suena: procesa el audio y usa un poco de CPU extra.", "Lowers Roblox's audio when another app plays sound: it processes audio and uses a little extra CPU.", "Audio de Roblox sin cambios: más ligero.", "Roblox audio unchanged: lighter.", true);
        B("SnapTapEnabled", "Snap Tap", "Snap Tap", "Snap Tap lee tus teclas en segundo plano: usa CPU extra.", "Snap Tap reads your keys in the background: it uses extra CPU.", "Sin lectura de teclas extra: más ligero.", "No extra key reading: lighter.", true);
        B("SettingsGuideEnabled", "Guía continua", "Continuous guide", "La guía continua está activa: verás una explicación cada vez que cambies un ajuste importante.", "The continuous guide is on: you will see an explanation every time you change an important setting.", "La guía continua está apagada.", "The continuous guide is off.", false);
        V("RobloxMemoryLimitMb", "Límite de memoria de Roblox", "Roblox memory limit", "Define cuánta RAM puede usar Roblox. Muy bajo = tirones o cierres; muy alto = el sistema se queda sin memoria. Con 4 GB en total, deja siempre al menos 1.5 GB libres para Windows.", "Sets how much RAM Roblox can use. Too low = stutter or crashes; too high = the system runs out of memory. With 4 GB in total, always leave at least 1.5 GB free for Windows.");
        V("SelectedPriority", "Prioridad de Roblox", "Roblox priority", "Decide cuánta CPU recibe Roblox frente a tus otras apps. High o Above Normal ayudan a Roblox pero pueden ralentizar lo demás; en una CPU de 2 núcleos no uses High si tienes más cosas abiertas.", "Decides how much CPU Roblox gets compared to your other apps. High or Above Normal help Roblox but can slow everything else; on a 2-core CPU do not use High if you have other things open.");
        V("SelectedCpuPriority", "Límite de CPU de Roblox", "Roblox CPU limit", "Elige cuántos procesadores puede usar Roblox. Automatic usa todos. En una CPU de 2 núcleos no limites nada: Roblox necesita los dos.", "Chooses how many processors Roblox can use. Automatic uses all of them. On a 2-core CPU do not limit anything: Roblox needs both.");
        V("SelectedGpuPreferenceIndex", "Tarjeta gráfica para Roblox", "Graphics card for Roblox", "Le dice a Windows qué chip gráfico usa Roblox. Sirve en laptops con dos (integrado y dedicado); si tu PC tiene uno solo, no cambia nada.", "Tells Windows which graphics chip Roblox uses. It helps on laptops with two (integrated and dedicated); if your PC has only one, nothing changes.");
        V("UpdateDeliveryEarly", "Actualizaciones anticipadas", "Early updates", "Recibes cada actualización de Roblox lo antes posible: más novedades, pero antes de que corrijan sus primeros errores.", "You get each Roblox update as soon as possible: more new features, but before their first bugs are fixed.");
        V("UpdateDeliveryLate", "Actualizaciones tardías", "Late updates", "Esperas un día después de cada actualización para que corrijan los primeros errores. Es lo más seguro.", "You wait a day after each update so the first bugs get fixed. It is the safest.");
        V("UpdateDeliveryNormal", "Actualizaciones normales", "Normal updates", "Recibes cada actualización de Roblox en tu siguiente inicio tras publicarse.", "You get each Roblox update on your next launch after it is published.");
        V("MaxConcurrentDownloads", "Descargas simultáneas", "Simultaneous downloads", "Más descargas a la vez terminan antes con internet rápido, pero usan más CPU y memoria. En una PC modesta deja valores bajos.", "More simultaneous downloads finish sooner on fast internet but use more CPU and memory. On a modest PC keep low values.");
        V("DownloadBufferKb", "Memoria para descargas", "Download buffer", "Un búfer grande acelera descargas rápidas pero usa más memoria. En una PC con 4 GB deja el valor bajo.", "A larger buffer speeds up fast downloads but uses more memory. On a 4 GB PC keep it low.");
        V("HWAccelEnabled", "Aceleración por hardware de Zerostrap", "Zerostrap hardware acceleration", "Elige si Zerostrap dibuja su ventana con la GPU. En gráficos integrados comparte RAM con el sistema; si la ventana va lenta o se traba, prueba apagarlo. Se aplica al reiniciar Zerostrap.", "Chooses whether Zerostrap draws its window with the GPU. On integrated graphics it shares RAM with the system; if the window is slow or freezes, try turning it off. Applies after restarting Zerostrap.");
        V("HWAccelDisabled", "Aceleración por hardware de Zerostrap", "Zerostrap hardware acceleration", "Elige si Zerostrap dibuja su ventana con la GPU. En gráficos integrados comparte RAM con el sistema; si la ventana va lenta o se traba, prueba apagarlo. Se aplica al reiniciar Zerostrap.", "Chooses whether Zerostrap draws its window with the GPU. On integrated graphics it shares RAM with the system; if the window is slow or freezes, try turning it off. Applies after restarting Zerostrap.");
        V("SelectedBackdrop", "Efecto de fondo de Zerostrap", "Zerostrap background effect", "Ninguno es lo más ligero. Aero, Acrílico y Mica usan GPU y, en PCs modestas, pueden hacer que la ventana tarde en abrir o se congele.", "None is the lightest. Aero, Acrylic and Mica use the GPU and, on modest PCs, can make the window slow to open or freeze.");
        V("RobloxFullscreenMode", "Modo de pantalla completa", "Fullscreen mode", "Cambia cómo ocupa la pantalla Roblox. Las opciones simuladas son más cómodas para cambiar de ventana pero pueden costar algo de rendimiento.", "Changes how Roblox fills the screen. Simulated options are more convenient for switching windows but can cost some performance.");
        V("RobloxBackdropType", "Fondo de la ventana de Roblox", "Roblox window background", "Cambia el efecto de fondo de la ventana de Roblox. Los efectos de transparencia usan más gráficos: en una PC modesta deja Ninguno.", "Changes Roblox's window background effect. Transparency effects use more graphics: on a modest PC leave None.");
        V("FRMQualityOverride", "Calidad forzada", "Forced quality", "Número bajo = menos calidad y más FPS; alto = más calidad y menos FPS. Puede verse mal en algunos juegos.", "Low number = less quality and more FPS; high = more quality and fewer FPS. It can look bad in some games.");
        V("MeshQuality", "Detalle de modelos", "Model detail", "Bajarlo da más FPS y menos detalle; subirlo cuesta rendimiento.", "Lowering it gives more FPS and less detail; raising it costs performance.");
        V("SelectedMSAALevel", "Suavizado de bordes (MSAA)", "Edge smoothing (MSAA)", "1x es lo más ligero. Subir a 2x o 4x cuesta muchos FPS, sobre todo en gráficos integrados. En una PC modesta deja 1x.", "1x is the lightest. Going to 2x or 4x costs a lot of FPS, especially on integrated graphics. On a modest PC keep 1x.");
        V("SelectedTextureQuality", "Calidad de texturas", "Texture quality", "Más baja = menos memoria de video (clave con 4 GB compartidos) y más FPS. Más alta se ve mejor pero usa más memoria.", "Lower = less video memory (key with 4 GB shared) and more FPS. Higher looks better but uses more memory.");
        V("SelectedRenderingMode", "Modo de renderizado", "Rendering mode", "Direct3D 11 es el más compatible; Vulkan puede dar errores y en gráficos integrados no siempre rinde mejor. Si no tienes problemas, deja el predeterminado.", "Direct3D 11 is the most compatible; Vulkan can cause bugs and on integrated graphics is not always faster. If you have no problems, keep the default.");
        V("MinGrassDistance", "Distancia de la hierba", "Grass distance", "Con mínimo y máximo en 0 la hierba desaparece y ganas FPS; valores altos la dibujan más lejos y cuestan rendimiento.", "With minimum and maximum at 0 grass disappears and you gain FPS; high values draw it farther and cost performance.");
        V("MaxGrassDistance", "Distancia de la hierba", "Grass distance", "Con mínimo y máximo en 0 la hierba desaparece y ganas FPS; valores altos la dibujan más lejos y cuestan rendimiento.", "With minimum and maximum at 0 grass disappears and you gain FPS; high values draw it farther and cost performance.");
        V("SelectedGrassMovementFactor", "Movimiento de la hierba", "Grass movement", "Sin movimiento ahorra algo de CPU; más movimiento es más bonito pero cuesta un poco.", "No movement saves some CPU; more movement looks nicer but costs a little.");
        V("TextureTerrainSize", "Tamaño de textura del suelo", "Ground texture size", "Un valor bajo estira más las texturas: se ven borrosas pero usan menos memoria de video.", "A low value stretches textures more: they look blurry but use less video memory.");
        V("TextureWaterStyle", "Estilo del agua", "Water style", "Agua congelada o con ondas suaves es más ligera que las ondas detalladas, pero cambia cómo se ve el agua en todos los juegos.", "Frozen or smooth water is lighter than detailed ripples, but it changes how water looks in every game.");
        V("FramerateCap", "Límite de FPS", "FPS limit", "Un límite que tu PC pueda sostener (30 en PCs modestas) da un movimiento más estable. Subir el límite no sube tus FPS; solo deja que el motor lo intente y puede calentar el equipo.", "A limit your PC can hold (30 on modest PCs) gives steadier movement. Raising the limit does not raise your FPS; it only lets the engine try and can heat the machine.");
        V("GraphicsQuality", "Calidad gráfica de Roblox", "Roblox graphics quality", "Subirla cuesta FPS y memoria de video. En una PC modesta lo recomendable es de 1 a 3.", "Raising it costs FPS and video memory. On a modest PC 1 to 3 is recommended.");
        V("UITransparency", "Transparencia de la interfaz de Roblox", "Roblox interface transparency", "Cambia qué tan transparente es la interfaz de Roblox. Tiene muy poco efecto en el rendimiento.", "Changes how transparent Roblox's interface is. It has very little effect on performance.");
    }

    /// <summary>Se llama cuando el usuario toca un control de ajustes (clic, tecla o arrastre).</summary>
    public static void MarkInteraction(object? source)
    {
        if (IsSettingControl(source))
            Volatile.Write(ref _lastInteraction, Environment.TickCount64);
    }

    private static bool IsSettingControl(object? source)
    {
        System.Windows.DependencyObject? current = source as System.Windows.DependencyObject;
        int guard = 0;
        while (current != null && guard++ < 64)
        {
            if (current is ToggleButton || current is Slider || current is ComboBox || current is ComboBoxItem || current is System.Windows.Controls.Primitives.TextBoxBase)
                return true;
            current = (current is Visual || current is System.Windows.Media.Media3D.Visual3D)
                ? VisualTreeHelper.GetParent(current)
                : System.Windows.LogicalTreeHelper.GetParent(current);
        }

        return false;
    }

    public static void Notify(object viewModel, string? propertyName)
    {
        try
        {
            if (propertyName is null || !Entries.ContainsKey(propertyName))
                return;
            if (Environment.TickCount64 - Volatile.Read(ref _lastInteraction) > 1500)
                return;
            if (!App.Settings.Prop.SettingsGuideEnabled)
                return;
            System.Windows.Application? application = System.Windows.Application.Current;
            if (application is null)
                return;
            application.Dispatcher.BeginInvoke(new Action(() => Schedule(viewModel, propertyName)));
        }
        catch
        {
            // La guía nunca debe romper un ajuste.
        }
    }

    private static void Schedule(object viewModel, string propertyName)
    {
        _pendingViewModel = viewModel;
        _pendingProperty = propertyName;
        _timer ??= CreateTimer();
        _timer.Stop();
        _timer.Start();
    }

    private static System.Windows.Threading.DispatcherTimer CreateTimer()
    {
        System.Windows.Threading.DispatcherTimer timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(700) };
        timer.Tick += (timerSender, timerArgs) =>
        {
            timer.Stop();
            Raise();
        };
        return timer;
    }

    private static object? ReadValue(object viewModel, string propertyName)
    {
        try
        {
            return viewModel.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance)?.GetValue(viewModel);
        }
        catch
        {
            return null;
        }
    }

    private static void Raise()
    {
        try
        {
            if (_pendingViewModel is null || _pendingProperty is null || !Entries.TryGetValue(_pendingProperty, out Entry? entry))
                return;

            bool spanish = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "es";
            object? value = ReadValue(_pendingViewModel, _pendingProperty);
            string title = (spanish ? "Guía: " : "Guide: ") + (spanish ? entry.TitleEs : entry.TitleEn);
            string message;
            bool careful = false;
            if (entry.OffEs is not null && entry.OffEn is not null && value is bool enabled)
            {
                message = enabled ? (spanish ? entry.OnEs : entry.OnEn) : (spanish ? entry.OffEs : entry.OffEn);
                careful = enabled && entry.Careful;
            }
            else
            {
                message = spanish ? entry.OnEs : entry.OnEn;
            }

            if (careful && LowEndProfile.IsLowEnd)
            {
                message += spanish
                    ? "\n\nOjo con tu PC: es modesta y esto puede bajar tu rendimiento. Si notas lag, apágalo."
                    : "\n\nHeads up: your PC is modest and this can lower performance. If you lag, turn it off.";
            }

            GuideReady?.Invoke(title, message, careful);
        }
        catch
        {
            // Silencioso: es solo ayuda.
        }
    }
}
