$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$upstream = Join-Path $root "upstream"
if (-not (Test-Path $upstream)) {
    git clone https://github.com/dineshdhotrad/WinPlay.git $upstream
    git -C $upstream checkout 76c130aa7a61ae19f7d40f763ed2181136b83cc2
}
Copy-Item (Join-Path $root "overrides/Directory.Build.props") (Join-Path $upstream "Directory.Build.props") -Force
Copy-Item (Join-Path $root "overrides/src/WinPlay.App/App.xaml.cs") (Join-Path $upstream "src/WinPlay.App/App.xaml.cs") -Force
Copy-Item (Join-Path $root "overrides/src/WinPlay.App/MainWindow.xaml") (Join-Path $upstream "src/WinPlay.App/MainWindow.xaml") -Force
Copy-Item (Join-Path $root "overrides/src/WinPlay.App/MainWindow.xaml.cs") (Join-Path $upstream "src/WinPlay.App/MainWindow.xaml.cs") -Force
Copy-Item (Join-Path $root "overrides/src/WinPlay.App/ViewModels/MainViewModel.cs") (Join-Path $upstream "src/WinPlay.App/ViewModels/MainViewModel.cs") -Force
Copy-Item (Join-Path $root "overrides/src/WinPlay.App/ViewModels/PickerRowViewModel.cs") (Join-Path $upstream "src/WinPlay.App/ViewModels/PickerRowViewModel.cs") -Force
Copy-Item (Join-Path $root "overrides/src/WinPlay.App/MainWindow.xaml.cs") (Join-Path $upstream "src/WinPlay.App/MainWindow.xaml.cs") -Force
New-Item -ItemType Directory -Force (Join-Path $upstream "src/WinPlay.App/Services") | Out-Null
Copy-Item (Join-Path $root "overrides/src/WinPlay.App/Services/StreamController.cs") (Join-Path $upstream "src/WinPlay.App/Services/StreamController.cs") -Force
Copy-Item (Join-Path $root "overrides/src/WinPlay.Core/Discovery/AirPlayDevice.cs") (Join-Path $upstream "src/WinPlay.Core/Discovery/AirPlayDevice.cs") -Force
Copy-Item (Join-Path $root "overrides/tests/WinPlay.Core.Tests/AirPlayParsingTests.cs") (Join-Path $upstream "tests/WinPlay.Core.Tests/AirPlayParsingTests.cs") -Force
dotnet build (Join-Path $upstream "src/WinPlay.App/WinPlay.App.csproj") -c Release -p:Platform=x64 -p:RuntimeIdentifier=win-x64
 dotnet test (Join-Path $upstream "tests/WinPlay.Core.Tests/WinPlay.Core.Tests.csproj") -c Release
