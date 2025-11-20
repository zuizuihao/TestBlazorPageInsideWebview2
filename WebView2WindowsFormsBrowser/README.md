---
description: "Demonstrates the features and usage patterns of WebView2 in Windows Forms apps."
extendedZipContent:
  -
    path: SharedContent
    target: SharedContent
  -
    path: LICENSE
    target: LICENSE
languages:
  - csharp
page_type: sample
products:
  - microsoft-edge
urlFragment: WebView2WindowsFormsBrowser
---
# WinForms sample app

<!-- only enough info to differentiate this sample vs the others; what is different about this sample compared to the sibling samples? -->
This sample, **WebView2WindowsFormsBrowser**, embeds a WebView within a Windows Forms application.

This sample is built as a Windows Forms Visual Studio project.  It uses C# and HTML/CSS/JavaScript in the WebView2 environment.

For more information, see [WinForms sample app](https://learn.microsoft.com/microsoft-edge/webview2/samples/webview2windowsformsbrowser).

![The WinForms sample app running](screenshots/winforms-browser-screenshot.png)

## Hosting Blazor Server Inside WebView2

This sample includes a Blazor Server application (`BlazorApp1`) that can be hosted within the WebView2 control. When hosting Blazor Server applications in WebView2, there are important behavioral differences compared to running them in a standard browser.

### Blazor Circuit Lifecycle Differences

**Important:** The Blazor Server circuit cleanup behavior differs significantly between WebView2 and standard browsers.

#### Standard Browser Behavior
When a user closes a browser tab or window:
1. The browser immediately terminates the SignalR WebSocket connection
2. Blazor Server detects the disconnection quickly
3. `CircuitHandler.OnCircuitClosedAsync` is invoked promptly
4. The circuit is cleaned up and resources are released

#### WebView2 Behavior
When the WinForms window hosting WebView2 is closed:
1. The WebView2 disposal process may **not immediately terminate** the SignalR/WebSocket connection
2. There can be a **significant delay or timeout period** before Blazor Server recognizes the circuit as closed
3. The circuit may remain in a "disconnected" state rather than transitioning to "closed"
4. `CircuitHandler.OnCircuitClosedAsync` may not fire immediately (or at all in some cases)
5. Resources may not be released until the circuit retention timeout expires

#### Root Causes

1. **Connection Lifecycle Management**: WebView2's embedded browser context handles connection teardown differently than standalone browsers. The WebSocket connection may linger during the `Dispose()` process.

2. **Missing Browser Events**: Standard browsers fire well-defined window/tab close events that trigger immediate WebSocket closure. WebView2's `Dispose()` method doesn't trigger these events in the same manner.

3. **Default Circuit Retention**: Blazor Server retains disconnected circuits for a default period (typically 3 minutes) to allow reconnection. This is more noticeable in WebView2 scenarios.

### Recommended Solutions

#### Option 1: Force Navigation Before Disposal

Force the WebView2 to navigate away before disposing, which helps ensure SignalR disconnects properly:
