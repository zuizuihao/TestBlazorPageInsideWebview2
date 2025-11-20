
### Two samples:
#### BlazorApp1 in blazor server Sample project.
* only add ShutDownCircuitHandler for debubing.

#### [WebView2WindowsFormsBrowser](https://github.com/MicrosoftEdge/WebView2Samples/tree/main/SampleApps/WebView2WindowsFormsBrowser)

### Problem:
##### if we open blazor page inside browser, circuits will be closed and shut down application.
<img width="2594" height="1748" alt="Screenshot 2025-11-20 111559" src="https://github.com/user-attachments/assets/831dcce2-9dbf-4cfa-a433-66c985d609b2" />
<img width="1890" height="872" alt="Screenshot 2025-11-20 111733" src="https://github.com/user-attachments/assets/496c6874-2221-4be7-83c6-00528530277b" />

#### if we open blazor page inside webview2, circuits will not be closed, just down the connection.
<img width="2412" height="1750" alt="Screenshot 2025-11-20 111436" src="https://github.com/user-attachments/assets/e14a073a-3ff6-4652-a7e7-7882b6c17de2" />
<img width="2358" height="716" alt="Screenshot 2025-11-20 111458" src="https://github.com/user-attachments/assets/3bc73799-db59-49c6-ad37-00644df6235f" />



