using Avalonia.Controls;
using Avalonia.Controls.MediaPlayer;
using Avalonia.Interactivity;
using Avalonia.Media;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Vortice;

namespace AvaloniaMediaTest;

public partial class MainView : UserControl
{
    private const string VideoUrl =
        "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/BigBuckBunny.mp4";

    private const string LocalUrl = "file:///C:/BigBuckBunny.mp4";
    private Model _vm;

    public MainView()
    {
        InitializeComponent();

        _vm = new Model();
        DataContext = _vm;
        _vm.SetSource(new UriSource(VideoUrl));
    }

   
}

public partial class Model : ObservableObject
{
    [ObservableProperty] private MediaSource? _source;

    public void SetSource(UriSource uriSource)
    {
        // Just call prop changed for now as a HACK.
        Source = uriSource;
        OnPropertyChanged(nameof(Source));
    }
}