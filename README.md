# ChatGPT Window Labeler

A small Windows utility for people who keep several ChatGPT desktop windows
open at the same time.

The ChatGPT desktop app gives every top-level window the same `ChatGPT` title.
That makes the windows difficult to distinguish in Alt+Tab and taskbar
previews. ChatGPT Window Labeler lets you assign a temporary, meaningful label
to the active window with one keyboard shortcut.

> This is an unofficial utility and is not affiliated with or endorsed by
> OpenAI.

![Several ChatGPT windows with distinct labels](assets/window-titles.png)

![Label entry dialog](assets/rename-dialog.png)

## Features

- Press `Ctrl+Alt+T` to label the active ChatGPT window.
- Shows labels such as `ChatGPT - Research` in Alt+Tab and taskbar previews.
- Uses standard Windows APIs; it does not inject code into ChatGPT.
- No network access, telemetry, account access, or chat-content access.
- Silent background operation with a small notification-area icon.
- Optional start-at-logon installation for the current Windows user.
- Single-instance and battery-friendly.

## Download

Download `ChatGPTWindowLabeler-v1.0.0-win-x64.zip` from the
[latest release](https://github.com/FUTUREEEEEE/chatgpt-window-labeler/releases/latest),
then extract it.

Because the executable is not code-signed, Windows SmartScreen may show an
unknown-publisher warning. The SHA-256 checksum is attached to each release,
and the executable can also be rebuilt from the included source.

## Install at logon

Open PowerShell in the extracted folder and run:

```powershell
powershell -ExecutionPolicy Bypass -File .\Install.ps1
```

The installer copies the executable to
`%LOCALAPPDATA%\ChatGPTWindowLabeler` and creates a current-user scheduled task.
Administrator rights are not required.

## Use

1. Activate the ChatGPT window you want to identify.
2. Press `Ctrl+Alt+T`.
3. Enter a label such as `Research`, `8GPU`, or `Paper review`.
4. Press Enter.

The title becomes `ChatGPT - <label>`. Labels last until the corresponding
ChatGPT window closes. The tool deliberately does not inspect the ChatGPT UI,
so labels are not automatically restored across app or Windows restarts.

Right-click the tag icon in the notification area and choose `Exit` to stop the
current session.

## Portable use

Run `ChatGPTWindowLabeler.exe` directly. Nothing is installed and no automatic
startup entry is created.

## Uninstall

From the extracted release folder or cloned repository:

```powershell
powershell -ExecutionPolicy Bypass -File .\Uninstall.ps1
```

## Build from source

Requirements: Windows 10 or 11 and Windows PowerShell 5.1 or later.

```powershell
powershell -ExecutionPolicy Bypass -File .\Build.ps1
```

The build uses the .NET Framework C# compiler included with Windows and writes
the executable to `dist\ChatGPTWindowLabeler.exe`.

## How it works

The utility registers a global hotkey with `RegisterHotKey`. When the hotkey is
pressed, it captures the foreground window with `GetForegroundWindow`, confirms
that the owning process is `ChatGPT.exe`, asks for a label, and updates the
top-level caption with `SetWindowTextW`.

It does not read messages, conversation titles, login state, browser data, or
API credentials.

## Limitations

- Windows only.
- Works with the ChatGPT desktop app process named `ChatGPT.exe`.
- Labels are associated with live window handles and do not survive window
  recreation or restart.
- `Ctrl+Alt+T` must not already be registered by another application.

## 中文说明

ChatGPT Windows 桌面版同时打开多个窗口时，所有窗口在任务栏和 Alt+Tab
中通常都显示为 `ChatGPT`，不容易区分。运行本工具后，激活目标窗口并按
`Ctrl+Alt+T`，输入“论文”“8GPU”等标签即可手动修改标题。

工具仅调用 Windows 标准窗口接口，不读取聊天内容、不访问账号、不联网、
不上传遥测。标签只在当前窗口存活期间有效。安装、卸载和源码构建方法见上文。

## License

[MIT](LICENSE)
