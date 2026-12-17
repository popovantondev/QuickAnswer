// Quick Answer Desktop — вызовы Windows API и низкоуровневый хук клавиатуры.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace QuickAnswerDesktop
{
    static class Native
    {
        public delegate IntPtr LowLevelProc(int nCode, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct KBDLLHOOKSTRUCT { public uint vkCode, scanCode, flags, time; public UIntPtr dwExtraInfo; }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSG { public IntPtr hwnd; public uint message; public UIntPtr wParam; public IntPtr lParam; public uint time; public int x, y; }

        [StructLayout(LayoutKind.Sequential)]
        public struct MOUSEINPUT { public int dx, dy; public uint mouseData, dwFlags, time; public UIntPtr dwExtraInfo; }
        [StructLayout(LayoutKind.Sequential)]
        public struct KEYBDINPUT { public ushort wVk, wScan; public uint dwFlags, time; public UIntPtr dwExtraInfo; }
        [StructLayout(LayoutKind.Explicit)]
        public struct INPUTUNION { [FieldOffset(0)] public MOUSEINPUT mi; [FieldOffset(0)] public KEYBDINPUT ki; }
        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT { public uint type; public INPUTUNION u; }

        [DllImport("user32.dll")] static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint affinity);
        /// <summary>Окно видно на мониторе, но не попадает в скриншоты, запись и показ экрана (Teams и т. п.). Windows 10 2004+.</summary>
        public static void HideFromCapture(IntPtr hWnd)
        {
            try { if (!SetWindowDisplayAffinity(hWnd, 0x11)) SetWindowDisplayAffinity(hWnd, 0x01); }   // WDA_EXCLUDEFROMCAPTURE, иначе WDA_MONITOR (чёрный прямоугольник)
            catch { }
        }
        [DllImport("user32.dll", SetLastError = true)] public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelProc lpfn, IntPtr hMod, uint dwThreadId);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool UnhookWindowsHookEx(IntPtr hhk);
        [DllImport("user32.dll")] public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr GetModuleHandle(string name);
        [DllImport("kernel32.dll")] public static extern uint GetCurrentThreadId();
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
        [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int vKey);
        [DllImport("user32.dll")] public static extern int GetMessage(out MSG msg, IntPtr hWnd, uint min, uint max);
        [DllImport("user32.dll")] public static extern bool TranslateMessage(ref MSG msg);
        [DllImport("user32.dll")] public static extern IntPtr DispatchMessage(ref MSG msg);
        [DllImport("user32.dll")] public static extern bool PostThreadMessage(uint idThread, uint msg, UIntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll", SetLastError = true)] public static extern uint SendInput(uint n, INPUT[] inputs, int size);
        [DllImport("user32.dll")] public static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr hWnd, StringBuilder sb, int max);
        [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
        [DllImport("user32.dll")] public static extern uint GetClipboardSequenceNumber();
        [DllImport("user32.dll")] public static extern uint GetDpiForSystem();
        [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
        [DllImport("kernel32.dll", SetLastError = true)] public static extern IntPtr OpenProcess(uint access, bool inherit, uint pid);
        [DllImport("kernel32.dll")] public static extern bool CloseHandle(IntPtr h);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool QueryFullProcessImageName(IntPtr hProc, uint flags, StringBuilder name, ref uint size);

        public const int VK_SHIFT = 0x10, VK_CONTROL = 0x11, VK_MENU = 0x12, VK_ESCAPE = 0x1B;
        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public const uint SWP_NOACTIVATE = 0x0010, SWP_SHOWWINDOW = 0x0040;

        public static bool IsDown(int vk) { return (GetAsyncKeyState(vk) & 0x8000) != 0; }

        /// <summary>Имя exe (строчными) для окна, "" если не удалось узнать.</summary>
        public static string ProcessNameOf(IntPtr hwnd)
        {
            try
            {
                uint pid;
                GetWindowThreadProcessId(hwnd, out pid);
                if (pid == 0) return "";
                IntPtr h = OpenProcess(0x1000, false, pid); // PROCESS_QUERY_LIMITED_INFORMATION
                if (h == IntPtr.Zero) return "";
                try
                {
                    StringBuilder sb = new StringBuilder(520);
                    uint size = (uint)sb.Capacity;
                    if (!QueryFullProcessImageName(h, 0, sb, ref size)) return "";
                    return Path.GetFileName(sb.ToString()).ToLowerInvariant();
                }
                finally { CloseHandle(h); }
            }
            catch { return ""; }
        }

        public static string ClassNameOf(IntPtr hwnd)
        {
            StringBuilder sb = new StringBuilder(256);
            GetClassName(hwnd, sb, 256);
            return sb.ToString();
        }

        public static float DpiScale()
        {
            try { return Math.Max(1f, GetDpiForSystem() / 96f); } catch { return 1f; }
        }

        static INPUT Key(ushort vk, bool up)
        {
            INPUT i = new INPUT();
            i.type = 1;
            i.u.ki.wVk = vk;
            i.u.ki.dwFlags = up ? 2u : 0u;
            return i;
        }

        public static void SendCtrlC()
        {
            // по одной клавише с короткими паузами: WinUI-приложения (Блокнот Windows 11) теряют слишком быстрые нажатия
            ushort[] vks = new ushort[] { 0x11, 0x43, 0x43, 0x11 };
            bool[] ups = new bool[] { false, false, true, true };
            int[] waits = new int[] { 40, 50, 40, 0 };
            int sent = 0;
            for (int i = 0; i < 4; i++)
            {
                INPUT[] one = new INPUT[] { Key(vks[i], ups[i]) };
                sent += (int)SendInput(1, one, Marshal.SizeOf(typeof(INPUT)));
                if (waits[i] > 0) Thread.Sleep(waits[i]);
            }
            Log.Write("SendInput Ctrl+C: отправлено " + sent + " из 4");
        }

        public static void ReleaseShift()
        {
            INPUT[] a = new INPUT[] { Key(0x10, true) };
            SendInput(1, a, Marshal.SizeOf(typeof(INPUT)));
        }

        /// <summary>Заставляет Windows отдать окну передний план (трюк с Alt).</summary>
        public static void ForceForeground(IntPtr hwnd)
        {
            keybd_event(0x12, 0, 0, UIntPtr.Zero);
            SetForegroundWindow(hwnd);
            keybd_event(0x12, 0, 2, UIntPtr.Zero);
        }
    }

    /// <summary>
    /// Низкоуровневый хук клавиатуры (WH_KEYBOARD_LL) в своём потоке.
    /// Ctrl+Shift+1..4 перехватывается, если активное окно — НЕ Edge и НЕ Chrome:
    /// в браузере клавиши достаются расширению Quick Answer. Ctrl+Shift+0 (меню) — везде.
    /// </summary>
    class KeyHook
    {
        public Action<int, IntPtr> OnHotkey;
        public volatile bool Enabled = true;
        public volatile int Passed;          // сколько раз пропустили в браузер (для проверки)
        public volatile string LastPassedTo = "";

        Thread thread;
        Native.LowLevelProc proc;
        IntPtr hook;
        uint threadId;
        readonly ManualResetEvent ready = new ManualResetEvent(false);
        readonly HashSet<uint> held = new HashSet<uint>();   // только поток хука
        static readonly string[] Browsers = new string[] { "msedge.exe", "chrome.exe" };

        public bool Start()
        {
            thread = new Thread(Run);
            thread.IsBackground = true;
            thread.Name = "QA keyboard hook";
            thread.Start();
            ready.WaitOne(3000);
            return hook != IntPtr.Zero;
        }

        public void Stop()
        {
            if (threadId != 0) Native.PostThreadMessage(threadId, 0x0012, UIntPtr.Zero, IntPtr.Zero); // WM_QUIT
        }

        void Run()
        {
            proc = Callback;
            threadId = Native.GetCurrentThreadId();
            hook = Native.SetWindowsHookEx(13, proc, Native.GetModuleHandle(null), 0);
            ready.Set();
            if (hook == IntPtr.Zero) return;
            Native.MSG m;
            while (Native.GetMessage(out m, IntPtr.Zero, 0, 0) > 0)
            {
                Native.TranslateMessage(ref m);
                Native.DispatchMessage(ref m);
            }
            Native.UnhookWindowsHookEx(hook);
        }

        IntPtr Callback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            try
            {
                if (nCode >= 0)
                {
                    int msg = (int)wParam;
                    Native.KBDLLHOOKSTRUCT k = (Native.KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(Native.KBDLLHOOKSTRUCT));
                    bool down = msg == 0x100 || msg == 0x104;
                    bool up = msg == 0x101 || msg == 0x105;
                    if (down && k.vkCode >= 0x30 && k.vkCode <= 0x34)   // 0 = меню, 1…4 = действия
                    {
                        if (held.Contains(k.vkCode)) return (IntPtr)1; // автоповтор нашей клавиши
                        if (Enabled && Native.IsDown(Native.VK_CONTROL) && Native.IsDown(Native.VK_SHIFT) && !Native.IsDown(Native.VK_MENU))
                        {
                            IntPtr fg = Native.GetForegroundWindow();
                            string exe = Native.ProcessNameOf(fg);
                            if (k.vkCode != 0x30 && Array.IndexOf(Browsers, exe) >= 0)
                            {
                                // Edge / Chrome: клавиша принадлежит расширению — не трогаем.
                                Passed++;
                                LastPassedTo = exe;
                                return Native.CallNextHookEx(hook, nCode, wParam, lParam);
                            }
                            held.Add(k.vkCode);
                            Action<int, IntPtr> cb = OnHotkey;
                            if (cb != null) cb((int)(k.vkCode - 0x30), fg);
                            return (IntPtr)1;
                        }
                    }
                    else if (up && held.Contains(k.vkCode))
                    {
                        held.Remove(k.vkCode);
                        return (IntPtr)1;
                    }
                }
            }
            catch { }
            return Native.CallNextHookEx(hook, nCode, wParam, lParam);
        }
    }

    static class Log
    {
        static readonly object gate = new object();
        public static string Path_
        {
            get { return Path.Combine(Settings.Dir, "log.txt"); }
        }
        /// <summary>В журнал — только события и коды статусов. Ключи и коды подключения не пишем никогда.</summary>
        public static void Write(string text)
        {
            try
            {
                lock (gate)
                {
                    Directory.CreateDirectory(Settings.Dir);
                    string p = Path_;
                    if (File.Exists(p) && new FileInfo(p).Length > 200000) File.Delete(p);
                    File.AppendAllText(p, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + Model.Scrub(text) + "\r\n", Encoding.UTF8);
                }
            }
            catch { }
        }
    }
}
