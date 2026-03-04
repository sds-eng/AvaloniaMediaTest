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

    public MainView()
    {
        InitializeComponent();
       
    }

    private async void MediaPlayer_OnLoaded(object? sender, RoutedEventArgs e)
    {
        MediaPlayer.Source = new UriSource(VideoUrl);
        await Task.Delay(100);
        MediaPlayer.PlayPauseCommand.Execute(null); // pause
        await Task.Delay(50);
        MediaPlayer.PlayPauseCommand.Execute(null); // play
    }
}
