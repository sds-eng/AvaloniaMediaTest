using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Controls.MediaPlayer;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace AvaloniaMediaTest;

public partial class MainView : UserControl
{
    private const string VideoUrl =
        "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/BigBuckBunny.mp4";

    private const string LocalUrl = "file:///C:/BigBuckBunny.mp4";
    public MainView()
    {
        InitializeComponent();
        MediaPlayer.Source = new UriSource(LocalUrl);
    }

   
}
