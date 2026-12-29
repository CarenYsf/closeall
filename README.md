# CloseAll

**Press Ctrl+W to close every open app on Windows.**

A tiny program that waits in the background. Press the shortcut and every open window is asked to close, as if you had clicked each X yourself.

> **This replaces the usual Ctrl+W.** While CloseAll is running, Ctrl+W no longer closes a single browser tab: it closes everything. If you use Ctrl+W for tabs, [pick another shortcut](#change-the-shortcut).

## Download

1. Download **CloseAll.zip** from the [latest release](https://github.com/CarenYsf/closeall/releases/latest).
2. Extract it to a folder you'll keep.
3. Open `CloseAll.exe`. No window appears, but Ctrl+W now works.

There is nothing to install. CloseAll needs Windows 11, or Windows 10 with .NET Framework 4.8.

**Windows may show "Windows protected your PC".** That's because the app isn't signed. If you're happy to run it, choose **More info**, then **Run anyway**. You can also read the code and [build it yourself](#build-it-yourself).

## Start it with Windows

1. Press **Win+R**, type `shell:startup` and press Enter.
2. Right-click `CloseAll.exe`, copy it, then right-click in the folder that opened and choose **Paste shortcut**.

## Good to know

- **Unsaved work:** apps can still ask you to save, and they stay open until you answer. Nothing is force-closed.
- It closes windows on all your virtual desktops, including File Explorer folders.
- It doesn't shut down the computer.
- Apps running as administrator stay open, because Windows blocks other programs from closing them.
- Apps that keep running next to the clock when you click X will still do that.
- If another program already uses the shortcut, CloseAll keeps trying until it's free.
- So far it has only been tested on one Windows 11 laptop.

## Privacy

CloseAll asks Windows to tell it about one shortcut only. It doesn't watch, store or send anything you type, and it never connects to the internet.

## Change the shortcut

Edit these two lines near the top of `CloseAll.cs`, then double-click `Build.cmd`:

```csharp
const uint Modifiers = 2;
const Keys Key = Keys.W;
```

For `Modifiers`, add up the keys you want: Alt = 1, Ctrl = 2, Shift = 4. For example, Ctrl+Shift+Q is `6` and `Keys.Q`.

## Build it yourself

Double-click `Build.cmd`. It uses the compiler that comes with Windows, so there's nothing to install. It creates `CloseAll.exe` and starts it.

## Stop or remove it

Press **Win+R** and run `CloseAll.exe --quit` with its full path, or end **CloseAll** in Task Manager. To remove it, also delete its folder and the shortcut in `shell:startup`.

## Licence

CloseAll is free to use. The code is here for you to read, but not to reuse or redistribute. See [LICENSE](LICENSE).
