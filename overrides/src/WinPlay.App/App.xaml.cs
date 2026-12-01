// SPDX-License-Identifier: GPL-3.0-or-later
using System.Diagnostics;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using WinPlay.App.Tray;
using WinPlay.App.ViewModels;

namespace WinPlay.App;
public partial class App : Application
{
    private TrayIcon? _tray;
    private MainWindow? _window;
    private MainViewModel? _vm;
    private DispatcherQueue? _dispatcher;
    private static Mutex? _mutex;
    public App() { InitializeComponent(); UnhandledException += (_, e) => LogCrash(e.Exception); }
    private static void LogCrash(Exception? ex) { try { File.AppendAllText(Path.Combine(Path.GetTempPath(),"airplay-windows-crash.log"), ex+"\n\n"); } catch { } }
    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _mutex = new Mutex(true, @"Local\AirPlayWindows.SingleInstance", out bool created);
        if (!created) { Process.GetCurrentProcess().Kill(); return; }
        _dispatcher = DispatcherQueue.GetForCurrentThread();
        _vm = new MainViewModel(_dispatcher);
        _window = new MainWindow(_vm);
        _window.Activate();
        string icon = Path.Combine(AppContext.BaseDirectory,"Assets","winplay.ico");
        _tray = new TrayIcon("AirPlay Windows — AirPlay sender", icon);
        _tray.LeftClicked += () => _dispatcher.TryEnqueue(() => { _window?.Activate(); });
        _tray.MenuBuilder = () => [ new TrayMenuItem { Text="Open AirPlay Windows", IsDefault=true, Clicked=()=>_dispatcher?.TryEnqueue(()=>_window?.Activate()) }, TrayMenuItem.Separator, new TrayMenuItem { Text="Quit", Clicked=()=>_dispatcher?.TryEnqueue(ExitApp) } ];
    }
    private async void ExitApp() { _tray?.Dispose(); _tray=null; if(_vm is not null) await _vm.DisposeAsync(); Exit(); }
}
