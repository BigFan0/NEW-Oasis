using System;

namespace RSBot.Core;

/// <summary>
///     Central switch for WinForms cross-thread checks.
///     Default behavior is unchanged (checks OFF). Set the environment variable
///     OASISBOT_STRICT_THREADS=1 to turn the checks ON and surface illegal cross-thread UI access.
/// </summary>
public static class UiThreadGuard
{
    public static bool Strict { get; } = Environment.GetEnvironmentVariable("OASISBOT_STRICT_THREADS") == "1";

    public static void Apply()
    {
        System.Windows.Forms.Control.CheckForIllegalCrossThreadCalls = Strict;
    }

    /// <summary>
    ///     Runs the action on the control's UI thread without blocking the calling thread.
    /// </summary>
    public static void SafeInvoke(this System.Windows.Forms.Control control, System.Action action)
    {
        if (control == null || control.IsDisposed)
            return;

        if (!control.InvokeRequired)
        {
            action();
            return;
        }

        try
        {
            control.BeginInvoke(action);
        }
        catch (ObjectDisposedException)
        {
            Log.Debug("[UiThreadGuard] Control was disposed before the UI update could run.");
        }
        catch (InvalidOperationException)
        {
            Log.Debug("[UiThreadGuard] Control has no window handle yet; UI update skipped.");
        }
    }
}