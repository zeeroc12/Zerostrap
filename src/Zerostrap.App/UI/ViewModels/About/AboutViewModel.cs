using System.Windows;
using Zerostrap.Extensions;
using Zerostrap.Models.Attributes;
using Zerostrap.Resources;

namespace Zerostrap.UI.ViewModels.About;

public class AboutViewModel : NotifyPropertyChangedViewModel
{
    public string Version => string.Format(Strings.Menu_About_Version, App.Version);

    public BuildMetadataAttribute BuildMetadata => App.BuildMetadata;

    public string BuildTimestamp => BuildMetadata.Timestamp.ToFriendlyString();

    public string CommitHash => BuildMetadata.CommitHash;

    public string BuildCommitHashUrl => "https://github.com/zeeroc12/Zerostrap/commit/" + BuildMetadata.CommitHash;

    public Visibility BuildInformationVisibility
    {
        get
        {
            if (!App.IsProductionBuild)
            {
                return Visibility.Visible;
            }
            return Visibility.Collapsed;
        }
    }

    public Visibility BuildCommitVisibility
    {
        get
        {
            if (!App.IsActionBuild)
            {
                return Visibility.Collapsed;
            }
            return Visibility.Visible;
        }
    }
}
