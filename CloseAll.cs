// CloseAll: press Ctrl+Q anywhere to close every open app window.
// Each window is asked to close, exactly like clicking its X, so apps with
// unsaved work still show their "Save?" question. Nothing is force-killed.
//
//   CloseAll.exe                      run in the background
//   CloseAll.exe --quit               stop the running copy
//   CloseAll.exe --test <log> [pid]   dry run: the hotkey only logs the windows it
//                                     would close; with a pid, it closes just that app
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

static class CloseAll
{
    // ---- The shortcut. To change it, edit these two lines and run Build.cmd. ----
    // Modifiers: Alt = 1, Ctrl = 2, Shift = 4 (add them up, so Ctrl+Shift = 6)
    const uint Modifiers = 2;
    const Keys Key = Keys.Q;

    const uint NoRepeat = 0x4000;
    const int WM_CLOSE = 0x0010, WM_HOTKEY = 0x0312;

    static string log;
    static uint onlyPid;

    [STAThread]
    static void Main(string[] args)
    {
        bool test = args.Length > 1 && args[0] == "--test";
        if (test)
        {
            log = args[1];
            if (args.Length > 2) onlyPid = uint.Parse(args[2]);
        }

        using (var quit = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\CloseAll.Quit"))
        {
            if (args.Length > 0 && args[0] == "--quit") { quit.Set(); return; }

            bool first;
            using (new Mutex(true, "Local\\CloseAll.Running", out first))
            {
                if (!first) return;
                quit.Reset();
                using (new HotkeyWindow(quit)) Application.Run();
            }
        }
    }

    sealed class HotkeyWindow : NativeWindow, IDisposable
    {
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 1000 };
        bool registered;

        public HotkeyWindow(EventWaitHandle quit)
        {
            CreateHandle(new CreateParams());
            Register();
            timer.Tick += delegate
            {
                if (quit.WaitOne(0)) { Application.ExitThread(); return; }
                // If another program holds the shortcut, keep trying until it is free.
                if (!registered) Register();
            };
            timer.Start();
        }

        void Register()
        {
            registered = RegisterHotKey(Handle, 1, Modifiers | NoRepeat, (uint)Key);
            Log("registered=" + registered);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY) CloseWindows();
            base.WndProc(ref m);
        }

        public void Dispose()
        {
            timer.Dispose();
            UnregisterHotKey(Handle, 1);
            DestroyHandle();
        }
    }

    static void CloseWindows()
    {
        var windows = new List<IntPtr>();
        EnumWindows(delegate(IntPtr w, IntPtr p) { if (IsAppWindow(w)) windows.Add(w); return true; }, IntPtr.Zero);

        foreach (IntPtr w in windows)
        {
            uint pid;
            GetWindowThreadProcessId(w, out pid);
            bool close = log == null || (onlyPid != 0 && pid == onlyPid);
            Log((close ? "close " : "would close ") + pid + " " + ProcessName(pid) + " [" + ClassName(w) + "]");
            if (close) PostMessage(w, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
        }
        Log("done");
    }

    // True for windows that would appear in Alt+Tab, on any virtual desktop.
    static bool IsAppWindow(IntPtr w)
    {
        if (!IsWindowVisible(w)) return false;

        int style = GetWindowLong(w, -20);
        bool appWindow = (style & 0x00040000) != 0;
        bool toolWindow = (style & 0x00000080) != 0;
        bool noActivate = (style & 0x08000000) != 0;
        if (!appWindow && (toolWindow || noActivate || GetWindow(w, 4) != IntPtr.Zero)) return false;

        string name = ClassName(w);
        if (name == "Progman" || name == "WorkerW" || name == "Shell_TrayWnd" || name == "Shell_SecondaryTrayWnd"
            || name == "Windows.UI.Core.CoreWindow") return false;

        // Cloaked = drawn nowhere right now. 2 also covers windows on other virtual
        // desktops, which we want, except for sleeping Store apps.
        int cloaked;
        if (DwmGetWindowAttribute(w, 14, out cloaked, 4) == 0 && cloaked != 0
            && (cloaked != 2 || name == "ApplicationFrameWindow")) return false;

        return GetWindowTextLength(w) > 0;
    }

    static string ClassName(IntPtr w)
    {
        var s = new StringBuilder(256);
        GetClassName(w, s, s.Capacity);
        return s.ToString();
    }

    static string ProcessName(uint pid)
    {
        try { using (var p = Process.GetProcessById((int)pid)) return p.ProcessName; }
        catch { return "?"; }
    }

    static void Log(string line)
    {
        if (log != null) File.AppendAllText(log, line + Environment.NewLine);
    }

    delegate bool EnumProc(IntPtr w, IntPtr p);
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr w, int id, uint mods, uint key);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr w, int id);
    [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc f, IntPtr p);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr w);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr w, int index);
    [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr w, uint cmd);
    [DllImport("user32.dll")] static extern int GetWindowTextLength(IntPtr w);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr w, StringBuilder s, int max);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr w, out uint pid);
    [DllImport("user32.dll")] static extern bool PostMessage(IntPtr w, int msg, IntPtr a, IntPtr b);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr w, int attr, out int value, int size);
}
