using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Navigation;
using System.Windows.Threading;
using Zerostrap.UI.ViewModels.Settings;
using Wpf.Ui.Controls;
using Wpf.Ui.Mvvm.Contracts;

namespace Zerostrap.UI.Elements.Settings.Pages;

public partial class FastFlagsPage : UiPage
{
    [GeneratedRegex("^[\\+\\-]?[0-9]*$")]
    private static partial Regex SignedIntegerInputPattern { get; }

    public class NvidiaFFlag : INotifyPropertyChanged, IDataErrorInfo
    {
        private string _name = string.Empty;

        private string _value = string.Empty;

        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                OnPropertyChanged("Name");
            }
        }

        public string Value
        {
            get { return _value; }
            set
            {
                _value = value;
                OnPropertyChanged("Value");
            }
        }

        public string Error => string.Empty;

        public string this[string columnName]
        {
            get
            {
                if (columnName == "Name" && string.IsNullOrWhiteSpace(Name))
                {
                    return "Flag name is required";
                }
                if (columnName == "Value" && string.IsNullOrWhiteSpace(Value))
                {
                    return "Value is required";
                }
                return string.Empty;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string prop)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }

    public class FFlagItem
    {
        public string Name { get; set; } = null!;

        public string Value { get; set; } = null!;
    }

    private bool _initialLoad;

    private FastFlagsViewModel _viewModel = null!;
    private bool _loadingFlags;

    private DispatcherTimer? _waterPreviewTimer;

    [GeneratedRegex("^[0-9]+$")]
    private static partial Regex _intRegex { get; }

    private static readonly HttpClient _httpClient = Zerostrap.Utility.VpnHttpClient.Create(TimeSpan.FromSeconds(25L));

    public ObservableCollection<FFlagItem> FFlags { get; } = new ObservableCollection<FFlagItem>();

    public ObservableCollection<NvidiaFFlag> CustomFFlags { get; } = new ObservableCollection<NvidiaFFlag>();

    private void ValidateInt(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !_intRegex.IsMatch(e.Text);
    }

    public FastFlagsPage()
    {
        SetupViewModel();
        InitializeComponent();
        LocalizeProfileControls();
        base.Loaded += LoadFlagsOnLoaded;
        base.Loaded += StartWaterPreview;
        base.Loaded += RestartNvidiaWarning;
        base.Unloaded += FastFlagsPage_Unloaded;
        Wpf.Ui.Controls.Breadcrumb.AddBackRequestedHandler(this, OnBreadcrumbBack);
    }

    internal bool IsAdvancedTabSelected => ReferenceEquals(FlagTabs.SelectedItem, AdvancedFlagsTab);

    private void OnBreadcrumbBack(object sender, RoutedEventArgs e)
    {
        if (ReferenceEquals(FlagTabs.SelectedItem, NvidiaTab) &&
            NvidiaFrame.Content is NvidiaFFlagEditorPage)
        {
            if (NvidiaFrame.NavigationService?.CanGoBack == true)
                NvidiaFrame.NavigationService.GoBack();
            else
                NvidiaFrame.Navigate(new NvidiaFastFlagsPage());

            return;
        }

        if (ReferenceEquals(FlagTabs.SelectedItem, AdvancedFlagsTab))
            FlagTabs.SelectedIndex = 0;
    }

    private void NvidiaFrame_Navigated(object sender, NavigationEventArgs e)
    {
        UpdateBreadcrumb();
    }

    private void UpdateBreadcrumb()
    {
        if (ReferenceEquals(FlagTabs.SelectedItem, NvidiaTab) &&
            NvidiaFrame.Content is NvidiaFFlagEditorPage)
        {
            Wpf.Ui.Controls.Breadcrumb.SetRootTitle(
                this,
                Zerostrap.Resources.Strings.Menu_FastFlags_Title);
            Zerostrap.UI.BreadcrumbHeader.SetLocalized(
                this,
                nameof(Zerostrap.Resources.Strings.Ui_Pages_NVIDIAFFlagEditor));
        }
        else
        {
            Wpf.Ui.Controls.Breadcrumb.SetRootTitle(this, null);

            if (ReferenceEquals(FlagTabs.SelectedItem, AdvancedFlagsTab))
                Zerostrap.UI.BreadcrumbHeader.SetLocalized(
                    this,
                    nameof(Zerostrap.Resources.Strings.Ui_FastFlags_AdvancedFFlags));
            else
                Zerostrap.UI.BreadcrumbHeader.Clear(this);
        }

        if (Window.GetWindow(this) is Zerostrap.UI.Elements.Settings.MainWindow mainWindow)
            mainWindow.RefreshGlobalSearchBoxVisibility();
    }

    private void RestartNvidiaWarning(object sender, RoutedEventArgs e)
    {
        if (ReferenceEquals(FlagTabs.SelectedItem, NvidiaTab) && NvidiaWarning.Visibility == Visibility.Visible)
            ShowNvidiaWarning();
    }

    private void FastFlagsPage_Unloaded(object sender, RoutedEventArgs e)
    {
        _loadingFlags = false;
        StopWaterPreview();
        StopNvidiaWarning();
    }

    private const int NvidiaWarningSeconds = 10;
    private DispatcherTimer? _nvidiaWarningTimer;
    private readonly Stopwatch _nvidiaWarningClock = new();
    private TabItem? _previousTab;

    private void FlagTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(e.OriginalSource, FlagTabs))
            return;
        UpdateBreadcrumb();
        if (ReferenceEquals(FlagTabs.SelectedItem, NvidiaTab))
            ShowNvidiaWarning();
        else
        {
            StopNvidiaWarning();
            _previousTab = FlagTabs.SelectedItem as TabItem;
        }
    }

    private void ShowNvidiaWarning()
    {
        StopNvidiaWarning();
        if (App.State.Prop.NvidiaFlagsWarningAccepted)
        {
            NvidiaWarning.Visibility = Visibility.Collapsed;
            NvidiaFrame.Visibility = Visibility.Visible;
            return;
        }
        NvidiaFrame.Visibility = Visibility.Collapsed;
        NvidiaWarning.Visibility = Visibility.Visible;
        NvidiaWarningContinue.IsEnabled = false;
        _nvidiaWarningClock.Restart();
        _nvidiaWarningTimer = new DispatcherTimer(DispatcherPriority.Normal);
        _nvidiaWarningTimer.Tick += NvidiaWarningTimer_Tick;
        UpdateNvidiaWarning();
    }

    private void NvidiaWarningTimer_Tick(object? sender, EventArgs e)
    {
        UpdateNvidiaWarning();
    }

    private void UpdateNvidiaWarning()
    {
        if (_nvidiaWarningTimer is null)
            return;
        _nvidiaWarningTimer.Stop();
        double remaining = NvidiaWarningSeconds * 1000d - _nvidiaWarningClock.Elapsed.TotalMilliseconds;
        string label = Zerostrap.Resources.Strings.Menu_FastFlagEditor_Warning_Continue;
        if (remaining <= 0)
        {
            NvidiaWarningContinue.Content = label;
            NvidiaWarningContinue.IsEnabled = true;
            StopNvidiaWarning();
            return;
        }
        NvidiaWarningContinue.Content = $"({(int)Math.Ceiling(remaining / 1000d)}) {label}";
        _nvidiaWarningTimer.Interval = TimeSpan.FromMilliseconds(Math.Max(1, remaining % 1000d));
        _nvidiaWarningTimer.Start();
    }

    private void StopNvidiaWarning()
    {
        _nvidiaWarningClock.Stop();
        if (_nvidiaWarningTimer is null)
            return;
        _nvidiaWarningTimer.Stop();
        _nvidiaWarningTimer.Tick -= NvidiaWarningTimer_Tick;
        _nvidiaWarningTimer = null;
    }

    private void NvidiaWarningContinue_Click(object sender, RoutedEventArgs e)
    {
        if (!NvidiaWarningContinue.IsEnabled)
            return;
        StopNvidiaWarning();
        App.State.Prop.NvidiaFlagsWarningAccepted = true;
        App.State.Save();
        NvidiaWarning.Visibility = Visibility.Collapsed;
        NvidiaFrame.Visibility = Visibility.Visible;
    }

    private void NvidiaWarningBack_Click(object sender, RoutedEventArgs e)
    {
        StopNvidiaWarning();
        TabItem? target = _previousTab is { IsEnabled: true, Visibility: Visibility.Visible } ? _previousTab : null;
        target ??= FlagTabs
            .Items.OfType<TabItem>()
            .FirstOrDefault(tab => !ReferenceEquals(tab, NvidiaTab) && tab.IsEnabled && tab.Visibility == Visibility.Visible);
        if (target is not null)
            FlagTabs.SelectedItem = target;
    }

    private void StartWaterPreview(object sender, RoutedEventArgs e)
    {
        StopWaterPreview();
        _viewModel.RefreshWaterPreview();
        _waterPreviewTimer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(80) };
        _waterPreviewTimer.Tick += WaterPreviewTimer_Tick;
        _waterPreviewTimer.Start();
    }

    private void StopWaterPreview()
    {
        if (_waterPreviewTimer is null)
            return;
        _waterPreviewTimer.Stop();
        _waterPreviewTimer.Tick -= WaterPreviewTimer_Tick;
        _waterPreviewTimer = null;
    }

    private void WaterPreviewTimer_Tick(object? sender, EventArgs e)
    {
        if (WaterPreviewImage.IsVisible)
            _viewModel.AdvanceWaterPreview();
    }

    private async void LoadFlagsOnLoaded(object sender, RoutedEventArgs e)
    {
        if (_loadingFlags || FFlags.Count > 0)
            return;

        _loadingFlags = true;
        try
        {
            await LoadFFlagsAsync();
        }
        catch (Exception ex)
        {
            App.Logger.WriteException("FastFlagsPage::LoadFlagsOnLoaded", ex);
        }
        finally
        {
            _loadingFlags = false;
        }
    }

    private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        Utilities.OpenWebLink(e.Uri.AbsoluteUri);
        e.Handled = true;
    }

    private async Task LoadFFlagsAsync()
    {
        if (FFlags.Count > 0)
        {
            return;
        }

        IReadOnlyDictionary<string, string> dict = await RobloxFastFlagAllowlist.RefreshAsync();

        FFlags.Clear();
        foreach (KeyValuePair<string, string> item in dict.OrderBy(pair => pair.Value).ThenBy(pair => pair.Key))
        {
            FFlags.Add(new FFlagItem { Name = item.Key, Value = item.Value });
        }
        DataGrid.ItemsSource = FFlags;
    }

    private void NvidiaFrame_PreviewMouseWheel(object sender, System.Windows.Input.MouseWheelEventArgs e)
    {
        if (e.Handled)
        {
            return;
        }
        DependencyObject? node = e.OriginalSource as DependencyObject;
        while (node != null && node != sender)
        {
            if (node is ScrollViewer scrollViewer && scrollViewer.ScrollableHeight > 0.0)
            {
                return;
            }
            node = (
                (node is System.Windows.Media.Visual || node is System.Windows.Media.Media3D.Visual3D)
                    ? System.Windows.Media.VisualTreeHelper.GetParent(node)
                    : LogicalTreeHelper.GetParent(node)
            );
        }
        e.Handled = true;
        System.Windows.Input.MouseWheelEventArgs args = new System.Windows.Input.MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
        {
            RoutedEvent = UIElement.MouseWheelEvent,
            Source = sender,
        };
        if (sender is UIElement element)
        {
            element.RaiseEvent(args);
        }
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        if (!_initialLoad)
        {
            _initialLoad = true;
        }
        else
        {
            SetupViewModel();
        }
    }

    private void SetupViewModel()
    {
        if (_viewModel != null)
        {
            _viewModel.OpenFlagEditorEvent -= OpenFlagEditor;
            _viewModel.RequestPageReloadEvent -= RequestPageReload;
        }

        _viewModel = new FastFlagsViewModel();
        _viewModel.OpenFlagEditorEvent += OpenFlagEditor;
        _viewModel.RequestPageReloadEvent += RequestPageReload;
        base.DataContext = _viewModel;
        if (IsLoaded)
            _viewModel.RefreshWaterPreview();
    }

    private void RequestPageReload(object? sender, EventArgs e)
    {
        SetupViewModel();
    }

    private void OpenFlagEditor(object? sender, EventArgs e)
    {
        if (Window.GetWindow((DependencyObject)(object)this) is INavigationWindow navigationWindow)
        {
            navigationWindow.Navigate(typeof(FastFlagEditorPage));
        }
    }

    private void ValidateUInt32(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !uint.TryParse(e.Text, out var _);
    }

    private static void TranslateComboBoxItems(DependencyObject parent)
    {
        foreach (object child in LogicalTreeHelper.GetChildren(parent))
        {
            if (child is ComboBoxItem item && item.Content is string text)
            {
                item.Content = Zerostrap.Utility.Tr.T(text);
            }
            if (child is DependencyObject dependencyChild)
            {
                TranslateComboBoxItems(dependencyChild);
            }
        }
    }

    private void RefreshBindings()
    {
        try
        {
            if (DataContext is FastFlagsViewModel viewModel)
                viewModel.OnPropertyChanged(string.Empty);
        }
        catch (Exception ex)
        {
            App.Logger.WriteException("FastFlagsPage::RefreshBindings", ex);
        }
    }

    private void LocalizeProfileControls()
    {
        ProfileBalancedItem.Content = Zerostrap.Utility.Tr.T("Medium (recommended)");
        ProfilePerformanceItem.Content = Zerostrap.Utility.Tr.T("Low (best performance)");
        ProfileQualityItem.Content = Zerostrap.Utility.Tr.T("High (best quality)");
        FpsKeepItem.Content = Zerostrap.Utility.Tr.T("Keep my FPS limit");
        UltraLightButton.Content = Zerostrap.Utility.Tr.T("Ultra-light mode");
        LowEndButton.Content = Zerostrap.Utility.Tr.T("Low-end PC mode");
        ObjectsGroupTitle.Text = Zerostrap.Utility.Tr.T("Particles, studs and shading");
        ObjectsGroupSub.Text = Zerostrap.Utility.Tr.T("How particles, studs and flat surfaces look");
        WaterGroupTitle.Text = Zerostrap.Utility.Tr.T("Water");
        WaterGroupSub.Text = Zerostrap.Utility.Tr.T("Waves and water animation");
        TerrainGroupTitle.Text = Zerostrap.Utility.Tr.T("Terrain");
        TerrainGroupSub.Text = Zerostrap.Utility.Tr.T("Ground textures");
        TranslateComboBoxItems(this);
        UltraLightHelpText.Text = Zerostrap.Utility.Tr.T(
            "Ultra-light mode turns off optional extras that run while you play (Discord status, activity tracking, overlays and game join notifications) so Zerostrap and Roblox use as little as possible. You can turn each one back on later in Integrations."
        );
        ProfileHelpText.Text = Zerostrap.Utility.Tr.T(
            "Pick a mode and press Apply. Low gives you the most FPS and the least lag, Medium balances looks and speed (default), High favors quality. Roblox only accepts a short list of official flags, so each mode also sets the in-game graphics quality for you. You can change everything later."
        );
    }

    private void LowEndButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBoxResult answer = Frontend.ShowMessageBox(
            Zerostrap.Utility.LowEndProfile.ConfirmText(),
            MessageBoxImage.Question,
            MessageBoxButton.YesNo,
            MessageBoxResult.No
        );
        if (answer != MessageBoxResult.Yes)
            return;

        try
        {
            Zerostrap.Utility.LowEndProfile.Apply();
            RefreshBindings();
            Frontend.ShowMessageBox(Zerostrap.Utility.LowEndProfile.DoneText(), MessageBoxImage.Asterisk);
        }
        catch (Exception ex)
        {
            App.Logger.WriteException("FastFlagsPage::LowEnd", ex);
            Frontend.ShowMessageBox(Zerostrap.Utility.Tr.T("The recommended flags could not be applied: ") + ex.Message, MessageBoxImage.Hand);
        }
    }

    private void UltraLightButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBoxResult answer = Frontend.ShowMessageBox(
            Zerostrap.Utility.Tr.T(
                "Turn on ultra-light mode?\n\nThese extras will be turned off:\n•  Discord Rich Presence\n•  Activity tracking (game history, server location, Smart Join)\n•  Overlays: crosshair, keystrokes, music island and server details\n•  Game join notifications\n•  Windows efficiency mode for Roblox\n\nYour mods, FastFlags and graphics settings stay as they are."
            ),
            MessageBoxImage.Question,
            MessageBoxButton.YesNo,
            MessageBoxResult.No
        );
        if (answer != MessageBoxResult.Yes)
            return;

        try
        {
            App.Settings.Prop.UseDiscordRichPresence = false;
            App.Settings.Prop.EnableActivityTracking = false;
            App.Settings.Prop.ShowServerDetails = false;
            App.Settings.Prop.ServerDetailsInOverlay = false;
            App.Settings.Prop.FrameGenOverlayShow = false;
            App.Settings.Prop.Crosshair = false;
            App.Settings.Prop.KeystrokesOverlayEnabled = false;
            App.Settings.Prop.MusicIslandOverlay = false;
            App.Settings.Prop.OverlayBrowserKeepRunning = false;
            App.Settings.Prop.NotifyGameJoins = false;
            App.Settings.Prop.RobloxEfficiencyMode = false;
            App.Settings.Save();
            App.Logger.WriteLine("FastFlagsPage::UltraLight", "Ultra-light mode applied and saved");
            RefreshBindings();
            Frontend.ShowMessageBox(
                Zerostrap.Utility.Tr.T("Ultra-light mode is on. Close and reopen the settings window to see every switch updated."),
                MessageBoxImage.Asterisk
            );
        }
        catch (Exception ex)
        {
            App.Logger.WriteException("FastFlagsPage::UltraLight", ex);
            Frontend.ShowMessageBox(Zerostrap.Utility.Tr.T("The recommended flags could not be applied: ") + ex.Message, MessageBoxImage.Hand);
        }
    }

    private void CheckSystemButton_Click(object sender, RoutedEventArgs e)
    {
        CheckSystemButton.IsEnabled = false;
        try
        {
            ApplyRecommendedFlags();
        }
        catch (Exception ex)
        {
            App.Logger.WriteException("FastFlagsPage::ApplyRecommended", ex);
            Frontend.ShowMessageBox(Zerostrap.Utility.Tr.T("The recommended flags could not be applied: ") + ex.Message, MessageBoxImage.Hand);
        }
        finally
        {
            CheckSystemButton.IsEnabled = true;
        }
    }

    private void ApplyRecommendedFlags()
    {
        string profile = (RecommendedProfileBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "Balanced";
        Dictionary<string, Dictionary<string, string>> profiles = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal)
        {
            ["Performance"] = new Dictionary<string, string>
            {
                ["DFFlagTextureQualityOverrideEnabled"] = "True",
                ["DFIntTextureQualityOverride"] = "0",
                ["FIntDebugForceMSAASamples"] = "1",
            },
            ["Balanced"] = new Dictionary<string, string>
            {
                ["DFFlagTextureQualityOverrideEnabled"] = "True",
                ["DFIntTextureQualityOverride"] = "2",
                ["FIntDebugForceMSAASamples"] = "2",
            },
            ["Quality"] = new Dictionary<string, string>
            {
                ["DFFlagTextureQualityOverrideEnabled"] = "True",
                ["DFIntTextureQualityOverride"] = "3",
                ["FIntDebugForceMSAASamples"] = "4",
            },
        };
        Dictionary<string, int> qualityLevels = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["Performance"] = 1,
            ["Balanced"] = 5,
            ["Quality"] = 9,
        };

        if (!profiles.TryGetValue(profile, out Dictionary<string, string>? flags) || !qualityLevels.TryGetValue(profile, out int qualityLevel))
        {
            Frontend.ShowMessageBox(Zerostrap.Utility.Tr.T("Choose a recommended profile first."), MessageBoxImage.Warning);
            return;
        }

        // Roblox solo acepta los FastFlags de su lista oficial; los demás se omiten sin dar error.
        int appliedFlags = 0;
        foreach (KeyValuePair<string, string> flag in flags)
        {
            if (!RobloxFastFlagAllowlist.IsAllowed(flag.Key))
                continue;
            App.FastFlags.SetValue(flag.Key, flag.Value);
            appliedFlags++;
        }
        App.FastFlags.Save();

        // Ajustes propios del juego (los mismos que se editan en la página Global).
        bool gameSettingsChanged = App.GlobalSettings.SetInt("SavedQualityLevel", qualityLevel);
        string fpsTag = (FpsCapBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "keep";
        int fpsCap = 0;
        if (fpsTag != "keep" && int.TryParse(fpsTag, out fpsCap) && fpsCap > 0)
        {
            gameSettingsChanged |= App.GlobalSettings.SetInt("FramerateCap", fpsCap);
        }
        if (gameSettingsChanged)
        {
            App.GlobalSettings.Save();
        }

        int verifiedFlags = 0;
        foreach (KeyValuePair<string, string> flag in flags)
        {
            if (RobloxFastFlagAllowlist.IsAllowed(flag.Key) && string.Equals(App.FastFlags.GetValue(flag.Key), flag.Value, StringComparison.Ordinal))
                verifiedFlags++;
        }
        bool qualityVerified = App.GlobalSettings.GetInt("SavedQualityLevel", -1) == qualityLevel;
        App.Logger.WriteLine(
            "FastFlagsPage::ApplyRecommended",
            "Profile " + profile + ": " + appliedFlags + " flags written, " + verifiedFlags + " verified; quality level " + qualityLevel + (qualityVerified ? " verified" : " NOT verified") + "; FPS cap " + (fpsCap > 0 ? fpsCap.ToString() : "unchanged")
        );
        RefreshBindings();

        string modeName = profile switch
        {
            "Performance" => Zerostrap.Utility.Tr.T("Low (best performance)"),
            "Quality" => Zerostrap.Utility.Tr.T("High (best quality)"),
            _ => Zerostrap.Utility.Tr.T("Medium (recommended)"),
        };
        System.Text.StringBuilder message = new System.Text.StringBuilder();
        message.AppendLine(string.Format(Zerostrap.Utility.Tr.T("{0} mode applied."), modeName));
        message.AppendLine();
        if (gameSettingsChanged)
        {
            message.AppendLine("•  " + string.Format(Zerostrap.Utility.Tr.T("Roblox graphics quality: level {0}"), qualityLevel));
            if (fpsCap > 0)
                message.AppendLine("•  " + string.Format(Zerostrap.Utility.Tr.T("FPS limit: {0} FPS"), fpsCap));
        }
        else
        {
            message.AppendLine(Zerostrap.Utility.Tr.T("Open Roblox once so Zerostrap can adjust the in-game graphics settings."));
        }
        if (appliedFlags > 0)
            message.AppendLine("•  " + string.Format(Zerostrap.Utility.Tr.T("Textures and anti-aliasing: {0} flags updated"), appliedFlags));
        message.AppendLine();
        message.Append(Zerostrap.Utility.Tr.T("Your other settings were left unchanged. You can change any of this later."));
        Frontend.ShowMessageBox(message.ToString(), MessageBoxImage.Asterisk);
    }

    [GeneratedRegex(
        "<p><strong>(?<category>[^<]+)</strong>:</p>\\s*<ul>(?<items>.*?)</ul>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline,
        "en-US"
    )]
    private static partial Regex CategorySectionPattern { get; }

    [GeneratedRegex("<li>(?<flag>[A-Za-z][A-Za-z0-9_]*)</li>", RegexOptions.IgnoreCase, "en-US")]
    private static partial Regex FlagListItemPattern { get; }

    private void OpenAdvancedFlags_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        FlagTabs.SelectedItem = AdvancedFlagsTab;
    }
}
