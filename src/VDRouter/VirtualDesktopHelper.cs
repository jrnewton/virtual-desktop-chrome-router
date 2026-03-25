using System.Runtime.InteropServices;
using VDRouter.Interop;

namespace VDRouter;

internal sealed class VirtualDesktopHelper : IDisposable
{
    private IVirtualDesktopManager? _manager;
    private bool _disposed;

    public VirtualDesktopHelper()
    {
        try
        {
            _manager = (IVirtualDesktopManager)new VirtualDesktopManagerCom();
        }
        catch (COMException)
        {
            _manager = null;
        }
    }

    public bool IsAvailable => _manager != null;

    public bool IsWindowOnCurrentDesktop(IntPtr hWnd)
    {
        if (_manager == null) return true; // Fallback: assume yes

        try
        {
            int hr = _manager.IsWindowOnCurrentVirtualDesktop(hWnd, out bool onCurrent);
            if (hr != 0) return true; // Fallback on error
            return onCurrent;
        }
        catch (COMException)
        {
            return true;
        }
    }

    public Guid GetWindowDesktopId(IntPtr hWnd)
    {
        if (_manager == null) return Guid.Empty;

        try
        {
            int hr = _manager.GetWindowDesktopId(hWnd, out Guid desktopId);
            return hr == 0 ? desktopId : Guid.Empty;
        }
        catch (COMException)
        {
            return Guid.Empty;
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        if (_manager != null)
        {
            Marshal.ReleaseComObject(_manager);
            _manager = null;
        }
    }
}
