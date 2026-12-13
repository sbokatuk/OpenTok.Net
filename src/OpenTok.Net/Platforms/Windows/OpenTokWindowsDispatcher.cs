using Microsoft.UI.Dispatching;
using OpenTok.Net.Win;

namespace OpenTok.Net;

/// <summary>Shares the UI-thread dispatcher across live sessions, publishers and subscribers.</summary>
internal static class OpenTokWindowsDispatcher
{
    private static readonly object Gate = new();
    private static OpenTokDispatcher? _dispatcher;
    private static int _references;

    /// <summary>
    /// The shared dispatcher, creating it if this is the first façade object. Each call must be paired
    /// with a <see cref="Release"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">Called off a UI thread before any dispatcher exists.</exception>
    internal static OpenTokDispatcher Acquire()
    {
        lock (Gate)
        {
            if (_dispatcher is null)
            {
                var dispatcherQueue = DispatcherQueue.GetForCurrentThread()
                    ?? throw new InvalidOperationException(
                        "The first OpenTok object on Windows must be created on a UI thread. The " +
                        "SDK's event dispatcher is bound to that thread's dispatcher queue so that session, " +
                        "publisher and subscriber events arrive somewhere they can safely touch the " +
                        "UI; there is no dispatcher queue on this thread to bind to.");

                _dispatcher = new OpenTokDispatcher(dispatcherQueue);
            }

            _references++;
            return _dispatcher;
        }
    }

    /// <summary>
    /// Releases the shared dispatcher after the last façade object has been disposed.
    /// </summary>
    internal static void Release()
    {
        lock (Gate)
        {
            if (_references == 0)
            {
                return;
            }

            _references--;

            if (_references > 0)
            {
                return;
            }

            _dispatcher = null;
        }
    }
}
