using Avalonia;
using Avalonia.LinuxFramebuffer;
using System;
using System.Linq;
using System.Threading;

namespace AvaloniaMediaTest;

internal class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static int Main(string[] args)
    {
        var builder = BuildAvaloniaApp();

        if (args.ToList().Contains("--drm"))
        {
            // On embedded Linux with DRM, silence console key echo and start the DRM backend.
            // Pass card: null to auto-detect the DRM device (e.g. /dev/dri/card0).
            // Adjust scaling to match your display DPI if needed.
            SilenceConsole();
            return builder.StartLinuxDrm(args: args, card: "/dev/dri/card0", scaling: 1.0);
        }

        return builder.StartWithClassicDesktopLifetime(args);
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();

    /// <summary>
    /// Prevents raw key input from echoing to the console when running in DRM mode
    /// without a display manager (headless terminal).
    /// </summary>
    private static void SilenceConsole()
    {
        new Thread(() =>
        {
            Console.CursorVisible = false;
            while (true)
                Console.ReadKey(true);
        })
        { IsBackground = true }.Start();
    }
}
