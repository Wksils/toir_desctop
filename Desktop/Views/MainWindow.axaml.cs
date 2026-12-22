using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Desktop.ViewModels;

namespace Desktop.Views;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _idleTimer;

    public MainWindow()
    {
        InitializeComponent();

        _idleTimer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(1) };
        _idleTimer.Tick += (_, _) =>
        {
            if (DataContext is MainWindowViewModel vm)
                vm.LockScreen();
        };
        _idleTimer.Start();

        AddHandler(PointerMovedEvent, (_, _) => ResetIdleTimer(), RoutingStrategies.Tunnel);
        AddHandler(PointerPressedEvent, (_, _) => ResetIdleTimer(), RoutingStrategies.Tunnel);
        AddHandler(KeyDownEvent, (_, _) => ResetIdleTimer(), RoutingStrategies.Tunnel);
    }

    private void ResetIdleTimer()
    {
        _idleTimer.Stop();
        _idleTimer.Start();
    }
}