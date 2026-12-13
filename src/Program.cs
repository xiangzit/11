using System;
using System.Drawing;
using System.Windows.Forms;

namespace VideoUsageGuard;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new GuardContext());
    }
}

internal sealed class GuardContext : ApplicationContext
{
    private readonly NotifyIcon _tray;
    private readonly System.Windows.Forms.Timer _timer;
    private int _secondsToday;
    private DateTime _day = DateTime.Today;
    private DateTime _nextReminder = DateTime.Now.AddMinutes(5);
    private bool _paused;

    public GuardContext()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("状态", null, (_, _) => ShowStatus());
        menu.Items.Add("暂停/恢复监控", null, (_, _) => _paused = !_paused);
        menu.Items.Add("退出", null, (_, _) => ExitThread());

        _tray = new NotifyIcon { Icon = SystemIcons.Shield, Text = "Video Usage Guard", ContextMenuStrip = menu, Visible = true };
        _timer = new System.Windows.Forms.Timer { Interval = 1000 };
        _timer.Tick += (_, _) => Tick();
        _timer.Start();
    }

    private void Tick()
    {
        if (DateTime.Today != _day) { _day = DateTime.Today; _secondsToday = 0; _nextReminder = DateTime.Now.AddMinutes(5); }
        if (_paused) return;
        // Safe bootstrap build: no generic Windows API can prove that an arbitrary app is playing video.
        // No time is charged until the full video-specific detector is integrated and validated.
    }

    private void ShowStatus()
    {
        MessageBox.Show($"Video Usage Guard\nDaily limit: 27 minutes\nReminder interval: 5 minutes\nConfirmed video time: {_secondsToday / 60} minutes\n\nThis bootstrap build does not yet enable video detection or enforcement.", "Video Usage Guard");
    }

    protected override void ExitThreadCore()
    {
        _timer.Stop();
        _timer.Dispose();
        _tray.Visible = false;
        _tray.Dispose();
        base.ExitThreadCore();
    }
}