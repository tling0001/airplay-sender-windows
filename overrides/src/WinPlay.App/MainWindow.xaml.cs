// SPDX-License-Identifier: GPL-3.0-or-later
using Microsoft.UI.Xaml;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using WinRT.Interop;
using System.Runtime.InteropServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Dispatching;
using WinPlay.App.ViewModels;

namespace WinPlay.App;

public sealed partial class MainWindow : Window
{
    public MainViewModel ViewModel { get; }
    public MainWindow(MainViewModel vm)
    {
        ViewModel = vm;
        InitializeComponent();
        // Native Windows 11 Mica material, with the platform-provided fallback on older systems.
        SystemBackdrop = new MicaBackdrop();
        ViewModel.RequestPin = ShowPinDialogAsync;
        var hwnd = WindowNative.GetWindowHandle(this);
        var dpi = GetDpiForWindow(hwnd) / 96.0;
        AppWindow.GetFromWindowId(Win32Interop.GetWindowIdFromWindow(hwnd)).Resize(new Windows.Graphics.SizeInt32((int)(920*dpi), (int)(760*dpi)));
    }

    private Task<string?> ShowPinDialogAsync(string deviceName)
    {
        // Pairing continues on a worker thread after the receiver begins displaying its PIN.
        // WinUI ContentDialogs must be created and shown on the window's UI thread.
        if (DispatcherQueue.HasThreadAccess)
            return ShowPinDialogOnUiThreadAsync(deviceName);

        var completion = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        if (!DispatcherQueue.TryEnqueue(async () =>
        {
            try { completion.TrySetResult(await ShowPinDialogOnUiThreadAsync(deviceName)); }
            catch (Exception ex) { completion.TrySetException(ex); }
        }))
            completion.TrySetException(new InvalidOperationException("Could not open the PIN dialog because the UI thread is unavailable."));
        return completion.Task;
    }

    private async Task<string?> ShowPinDialogOnUiThreadAsync(string deviceName)
    {
        var box = new TextBox { PlaceholderText = "4-digit PIN", MaxLength = 4, Width = 180 };
        var dialog = new ContentDialog
        {
            Title = $"Pair with {deviceName}",
            Content = new StackPanel
            {
                Spacing = 12,
                Children =
                {
                    new TextBlock { Text = "Enter the code shown on your AirPlay receiver." },
                    box
                }
            },
            PrimaryButtonText = "Pair",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = Content.XamlRoot
        };
        var result = await dialog.ShowAsync();
        return result == ContentDialogResult.Primary ? box.Text.Trim() : null;
    }
    [DllImport("user32.dll")] private static extern uint GetDpiForWindow(IntPtr hwnd);
    private void Refresh_Click(object sender, RoutedEventArgs e) => ViewModel.RefreshDevices();
    private async void Settings_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ContentDialog { Title="Settings", Content=new TextBlock { Text="AirPlay Windows uses system audio capture and screen capture only when you explicitly start streaming. Pairing credentials are stored encrypted for your Windows user." , TextWrapping=Microsoft.UI.Xaml.TextWrapping.Wrap }, CloseButtonText="Close", XamlRoot=Content.XamlRoot };
        await dialog.ShowAsync();
    }
}
