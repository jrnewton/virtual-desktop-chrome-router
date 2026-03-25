# Virtual Desktop Chrome Router

## Environment
You are running a PowerShell terminal under admin privileges.

---

## Goal

Build a small Windows tray application that registers itself as the default browser,
intercepts URL opens, and routes them to a Chrome window on the **current** virtual
desktop — opening a new Chrome window on the current desktop if none exists there.
This fixes the longstanding Chromium bug where external links always open in whichever
desktop Chrome was first launched on.

Echo "ROUTER DONE" when complete

---

## Technology

- **Language:** C# (.NET 8, Windows-only)
- **UI:** WinForms (minimal — tray icon + context menu only, no main window)
- **Target:** x64 Windows 10/11
- **Distribution:** Single self-contained `.exe` (no installer required for basic use)

---

## Edge Cases to Handle

| Scenario | Handling |
|---|---|
| Chrome not installed | Show error notification, fall back to `ShellExecute` |
| COM interfaces fail (future Windows update) | Catch exception, fall back to plain Chrome launch |
| Multiple Chrome windows on current desktop | Pick the most recently focused one (use `GetLastActivePopup` or window Z-order) |
| URL contains special characters | Ensure proper quoting/escaping before passing to Chrome |
| VDRouter not set as default | Tray icon shows warning badge |
| Running multiple VDRouter instances | Use a named Mutex to enforce single instance |

---

## Suggested Claude Code Session Order

1. Scaffold project and confirm it builds and runs as a tray app with no window
2. Implement and test `VirtualDesktopHelper` COM interop in isolation (write a small test harness that prints which desktop each open window is on)
3. Implement `ChromeFinder` and verify it correctly identifies Chrome windows on the current desktop
4. Implement `ChromeLauncher` and test URL opening
5. Wire up `UrlHandler` end-to-end and test via command line: `.\VDRouter.exe https://example.com`
6. Implement registry registration and `install.ps1`
7. Build tray icon, settings persistence, and startup toggle
8. End-to-end test: set VDRouter as default browser, click a link in Outlook/Teams, verify it opens on the correct desktop

----

## References

- [IVirtualDesktopManager (unofficial docs)](https://github.com/MScholtes/VirtualDesktop)
- [Registering as default browser (MSDN)](https://learn.microsoft.com/en-us/windows/win32/shell/default-browser)
- [Chrome command-line switches](https://peter.sh/experiments/chromium-command-line-switches/)
- [EnumWindows (Win32 API)](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-enumwindows)
