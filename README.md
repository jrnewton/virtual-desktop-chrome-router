VDRouter - Virtual Desktop Chrome Router
========================================

Routes URLs to Chrome on your current virtual desktop, fixing the
longstanding Chromium bug where external links always open on whichever
desktop Chrome was first launched on.

Installation
------------
1. Extract this zip to any folder.
2. Open PowerShell as Administrator.
3. Run:  powershell -ExecutionPolicy Bypass -File install.ps1
4. In the Settings window that opens, select VDRouter as your default browser.

Uninstallation
--------------
Open PowerShell as Administrator in the install folder and run:
  powershell -ExecutionPolicy Bypass -File install.ps1 -Uninstall

How It Works
------------
VDRouter registers as a browser. When an app opens a URL, VDRouter finds
a Chrome window on the current virtual desktop and opens the link there.
If no Chrome window exists on the current desktop, it opens a new one.
