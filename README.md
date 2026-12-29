<div align="center">

# CloseAll

**Every open app, gone in one Ctrl+Q.**

Done for the day? Skip the parade of little X buttons. Press Ctrl+Q and every window gets asked to close at once.

![Windows 10 and 11](https://img.shields.io/badge/Windows-10%20%7C%2011-11678F)
[![Licence: free to use](https://img.shields.io/badge/licence-free%20to%20use-5BBB5C)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/CarenYsf/closeall?label=release&color=E8503E)](https://github.com/CarenYsf/closeall/releases/latest)

<img src="docs/hero.svg" alt="The Ctrl and Q keys next to four app windows tumbling away" width="100%">

</div>

## Download

### From Command Prompt

Open **Command Prompt** (press Start and type `cmd`), then paste this:

```bat
mkdir "%LOCALAPPDATA%\Programs\CloseAll"
cd /d "%LOCALAPPDATA%\Programs\CloseAll"
curl -fL -o CloseAll.zip https://github.com/CarenYsf/closeall/releases/latest/download/CloseAll.zip
tar -xf CloseAll.zip
start "" CloseAll.exe
```

No window appears. That's the point: it's already waiting for your Ctrl+Q.

**Want it there every time you log in?** Paste this too:

```bat
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Run" /v CloseAll /d "\"%LOCALAPPDATA%\Programs\CloseAll\CloseAll.exe\"" /f
```

### From your browser

1. Download **CloseAll.zip** from the [latest release](https://github.com/CarenYsf/closeall/releases/latest).
2. Extract it to a folder you'll keep.
3. Open `CloseAll.exe`, then press Ctrl+Q when you're ready to say goodbye to everything.

To start it with Windows, press **Win+R**, type `shell:startup` and press Enter. Copy `CloseAll.exe`, then right-click in the folder that opened and choose **Paste shortcut**.

### Before you start

There is nothing to install. CloseAll needs Windows 11, or Windows 10 with .NET Framework 4.8.

**Windows may show "Windows protected your PC".** That's because the app isn't signed. If you're happy to run it, choose **More info**, then **Run anyway**. You can also read the code and [build it yourself](#build-it-yourself).

> **Some apps already use Ctrl+Q**, usually to quit just that app. While CloseAll is running, Ctrl+Q closes everything instead. If that gets in your way, [pick another shortcut](#change-the-shortcut).

## What it does

- Closes every open window, as if you had clicked each X yourself
- Asks nicely: apps with unsaved work can still ask you to save, and they stay open until you answer
- Reaches all your virtual desktops, and File Explorer folders too
- Works from anywhere, whichever app you're in
- Stays out of sight, with no window and no icon

## Privacy

- **Keyboard:** CloseAll asks Windows to tell it about one shortcut only. It doesn't watch, store or send anything you type.
- **Internet:** it never goes online.

## Updating

Paste this into Command Prompt:

```bat
cd /d "%LOCALAPPDATA%\Programs\CloseAll"
CloseAll.exe --quit
timeout /t 3 /nobreak >nul
curl -fL -o CloseAll.zip https://github.com/CarenYsf/closeall/releases/latest/download/CloseAll.zip
tar -xf CloseAll.zip
start "" CloseAll.exe
```

If you downloaded it from your browser, end **CloseAll** in Task Manager, replace `CloseAll.exe` with the new one and open it again.

## Removing it

If you installed it from Command Prompt, paste this:

```bat
"%LOCALAPPDATA%\Programs\CloseAll\CloseAll.exe" --quit
timeout /t 3 /nobreak >nul
reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Run" /v CloseAll /f
cd /d "%USERPROFILE%"
rmdir /s /q "%LOCALAPPDATA%\Programs\CloseAll"
```

If you never set it to start with Windows, the `reg delete` line shows an error you can ignore.

Otherwise, end **CloseAll** in Task Manager, then delete its folder and its shortcut in `shell:startup`.

## Good to know

- It closes your apps, but it doesn't shut down the computer.
- Apps running as administrator stay open, because Windows doesn't let other programs close them.
- Apps that keep running next to the clock when you click X will still do that.
- If another program already uses the shortcut, CloseAll keeps trying until it's free.
- So far it has only been tested on one Windows 11 laptop.

## Change the shortcut

Not a Ctrl+Q person? Download the code, edit these two lines near the top of `CloseAll.cs`, then double-click `Build.cmd`:

```csharp
const uint Modifiers = 2;
const Keys Key = Keys.Q;
```

For `Modifiers`, add up the keys you want: Alt = 1, Ctrl = 2, Shift = 4. For example, Ctrl+Shift+X is `6` and `Keys.X`.

## Build it yourself

Double-click `Build.cmd`. It uses the compiler that comes with Windows, so there's nothing to install. It creates `CloseAll.exe` and starts it.

## Licence

CloseAll is free to use. The code is here for you to read, but not to reuse or redistribute. See [LICENSE](LICENSE).
