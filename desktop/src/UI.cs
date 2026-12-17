// Quick Answer Desktop — настройки и значок в трее.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuickAnswerDesktop
{

    class SettingsForm : Form
    {
        readonly Settings cfg;
        readonly TextBox[] groq = new TextBox[3];
        readonly TextBox[] gem = new TextBox[3];
        readonly Label status;
        public bool Saved;

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Native.HideFromCapture(Handle); }

        public SettingsForm(Settings cfg, float sc)
        {
            this.cfg = cfg;
            ShowInTaskbar = false;   // ни кнопки в панели задач, ни следа на скринах
            Func<int, int> S = delegate (int v) { return (int)Math.Round(v * sc); };
            Text = L.G("s_title");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10f);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            int lw = S(110), tw = S(380), x0 = S(16), y = S(16), row = S(34);
            for (int i = 0; i < 3; i++)
            {
                groq[i] = AddRow(L.G("s_groq") + " " + (i + 1), cfg.Groq[i], x0, ref y, lw, tw, row);
            }
            for (int i = 0; i < 3; i++)
            {
                gem[i] = AddRow(L.G("s_gemini") + " " + (i + 1), cfg.Gemini[i], x0, ref y, lw, tw, row);
            }
            Button imp = new Button();
            imp.Text = L.G("s_import"); imp.Left = x0; imp.Top = y + S(4); imp.Width = S(190); imp.Height = S(32);
            imp.Click += delegate { DoImport(); };
            Controls.Add(imp);
            y += S(44);
            status = new Label();
            status.AutoSize = false; status.Left = x0; status.Top = y; status.Width = lw + tw; status.Height = S(40);
            status.ForeColor = Color.DimGray;
            status.Text = (Providers.BridgeTokenFound() ? L.G("s_bridge_ok") : L.G("s_bridge_no"));
            Controls.Add(status);
            y += S(46);
            Label note = new Label();
            note.AutoSize = false; note.Left = x0; note.Top = y; note.Width = lw + tw; note.Height = S(44);
            note.ForeColor = Color.DimGray; note.Text = L.G("s_note");
            Controls.Add(note);
            y += S(50);
            Button save = new Button();
            save.Text = L.G("s_save"); save.Width = S(120); save.Height = S(32); save.Left = x0 + lw + tw - S(250); save.Top = y;
            save.Click += delegate { Apply(); Saved = true; Close(); };
            Controls.Add(save);
            Button cancel = new Button();
            cancel.Text = L.G("s_cancel"); cancel.Width = S(120); cancel.Height = S(32); cancel.Left = x0 + lw + tw - S(120); cancel.Top = y;
            cancel.Click += delegate { Close(); };
            Controls.Add(cancel);
            ClientSize = new Size(x0 * 2 + lw + tw, y + S(56));
            AcceptButton = save; CancelButton = cancel;
        }

        TextBox AddRow(string label, string value, int x0, ref int y, int lw, int tw, int row)
        {
            Label l = new Label();
            l.Text = label; l.Left = x0; l.Top = y + 4; l.Width = lw; l.AutoSize = false; l.Height = row - 6;
            Controls.Add(l);
            TextBox t = new TextBox();
            t.Left = x0 + lw; t.Top = y; t.Width = tw;
            t.UseSystemPasswordChar = true;
            t.Text = value ?? "";
            Controls.Add(t);
            y += row;
            return t;
        }

        void DoImport()
        {
            BrowserImport.Imported im = BrowserImport.Read();
            if (im == null || im.KeyCount == 0) { status.Text = L.G("s_imp_no"); return; }
            for (int i = 0; i < 3; i++)
            {
                if (im.Groq[i].Length > 0) groq[i].Text = im.Groq[i];
                if (im.Gemini[i].Length > 0) gem[i].Text = im.Gemini[i];
            }
            status.Text = L.G("s_imp_ok") + im.KeyCount + " (" + im.Browser + "). " + L.G("s_save") + "?";
        }

        void Apply()
        {
            for (int i = 0; i < 3; i++) { cfg.Groq[i] = groq[i].Text.Trim(); cfg.Gemini[i] = gem[i].Text.Trim(); }
            cfg.Save();
        }
    }

    class TrayApp : ApplicationContext
    {
        readonly NotifyIcon tray;
        readonly ContextMenuStrip menu = new ContextMenuStrip();
        readonly ToolStripMenuItem[] actions = new ToolStripMenuItem[4];
        ToolStripMenuItem miFast, miMode, miModel, miLang, miSettings, miAuto, miTray, miExit;
        bool menuByKey;   // меню открыто клавишей Ctrl+Shift+0 — после закрытия вернуть фокус окну теста
        ToolStripMenuItem[] modeItems = new ToolStripMenuItem[2];
        static readonly string[] ProvIds = new string[] { "auto", "groq", "gemini", "codex", "haiku", "codexpro", "codexsol", "codexterra", "sonnet", "opus", "localqwen" };
        ToolStripMenuItem[] provItems = new ToolStripMenuItem[ProvIds.Length];
        ToolStripMenuItem[] langItems = new ToolStripMenuItem[3];
        readonly Control invoker = new Control();
        readonly AnswerWindow win;
        readonly KeyHook hook = new KeyHook();
        readonly System.Windows.Forms.Timer fgTimer = new System.Windows.Forms.Timer();
        readonly float scale;
        Settings cfg;
        IntPtr lastWindow = IntPtr.Zero;
        volatile bool busy;
        int loggedPass;
        readonly uint ownPid = (uint)Process.GetCurrentProcess().Id;

        public TrayApp()
        {
            scale = Native.DpiScale();
            cfg = Settings.Load();
            L.Lang = cfg.Language;
            IntPtr force = invoker.Handle;   // создать дескриптор для Invoke
            win = new AnswerWindow(scale);

            bool imported = false;
            int importedCount = 0;
            if (!cfg.HasAnyKey())
            {
                BrowserImport.Imported im = BrowserImport.Read();
                if (im != null && im.KeyCount > 0)
                {
                    cfg.Groq = im.Groq; cfg.Gemini = im.Gemini;
                    if (!Settings.Exists())
                    {
                        if (im.Language == "ru" || im.Language == "de" || im.Language == "en") cfg.Language = im.Language;
                        if (im.Mode == "auto" || im.Mode == "test") cfg.Mode = im.Mode;
                        if (im.HasFast) cfg.FastMode = im.Fast;
                        L.Lang = cfg.Language;
                    }
                    try { cfg.Save(); } catch (Exception e) { Log.Write("Сохранение: " + e.GetType().Name); }
                    imported = true; importedCount = im.KeyCount;
                }
            }

            BuildMenu();
            tray = new NotifyIcon();
            try { tray.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { tray.Icon = SystemIcons.Application; }
            tray.Text = "Quick Answer";
            tray.ContextMenuStrip = menu;
            tray.Visible = !cfg.HideTray;
            tray.DoubleClick += delegate { OpenSettings(); };

            hook.OnHotkey = delegate (int n, IntPtr hwnd)
            {
                invoker.BeginInvoke(new Action(delegate { if (n == 0) ShowMenuByKey(); else RunAction(n, hwnd); }));
            };
            bool ok = hook.Start();
            Log.Write(ok ? "Хук клавиатуры запущен" : "Хук клавиатуры НЕ запустился");

            Settings bs = cfg;
            ThreadPool.QueueUserWorkItem(delegate { try { if (Providers.EnsureBridge(bs, 12000)) Log.Write("Мост работает"); else Log.Write("Мост не поднялся"); } catch (Exception ex) { Log.Write("Мост: " + ex.GetType().Name); } });

            fgTimer.Interval = 300;
            fgTimer.Tick += delegate { TrackForeground(); };
            fgTimer.Start();

            string msg = !ok ? "Не удалось включить горячие клавиши (хук клавиатуры)." :
                imported ? L.G("imported") + importedCount + ". " + L.G("started") :
                !cfg.HasAnyKey() ? L.G("nokeys_start") :
                cfg.HideTray ? L.G("started_hidden") : L.G("started");
            // своё окно, а не всплывашка Windows: её рисует система и прячет от снимков нельзя
            win.ShowInfo(msg);
        }

        // ---------- меню ----------
        void BuildMenu()
        {
            for (int i = 0; i < 4; i++)
            {
                int n = i + 1;
                actions[i] = new ToolStripMenuItem();
                actions[i].ShortcutKeyDisplayString = "Ctrl+Shift+" + n;
                actions[i].Click += delegate { RunFromMenu(n); };
                menu.Items.Add(actions[i]);
            }
            menu.Items.Add(new ToolStripSeparator());
            miFast = new ToolStripMenuItem(); miFast.CheckOnClick = true;
            miFast.Click += delegate { cfg.FastMode = miFast.Checked; SaveQuiet(); RefreshMenu(); };
            menu.Items.Add(miFast);
            miModel = new ToolStripMenuItem();
            for (int i = 0; i < ProvIds.Length; i++)
            {
                string pv = ProvIds[i];
                provItems[i] = new ToolStripMenuItem();
                provItems[i].Click += delegate { cfg.Provider = pv; if (pv != "auto") cfg.FastMode = false; SaveQuiet(); RefreshMenu(); };
                miModel.DropDownItems.Add(provItems[i]);
            }
            menu.Items.Add(miModel);
            miMode = new ToolStripMenuItem();
            string[] modes = new string[] { "auto", "test" };
            for (int i = 0; i < 2; i++)
            {
                string m = modes[i];
                modeItems[i] = new ToolStripMenuItem();
                modeItems[i].Click += delegate { cfg.Mode = m; SaveQuiet(); RefreshMenu(); };
                miMode.DropDownItems.Add(modeItems[i]);
            }
            menu.Items.Add(miMode);
            miLang = new ToolStripMenuItem();
            string[] langs = new string[] { "ru", "de", "en" };
            for (int i = 0; i < 3; i++)
            {
                string lg = langs[i];
                langItems[i] = new ToolStripMenuItem(lg == "ru" ? "Русский" : lg == "de" ? "Deutsch" : "English");
                langItems[i].Click += delegate { cfg.Language = lg; L.Lang = lg; SaveQuiet(); RefreshMenu(); };
                miLang.DropDownItems.Add(langItems[i]);
            }
            menu.Items.Add(miLang);
            menu.Items.Add(new ToolStripSeparator());
            miSettings = new ToolStripMenuItem(); miSettings.Click += delegate { OpenSettings(); };
            menu.Items.Add(miSettings);
                        miAuto = new ToolStripMenuItem(); miAuto.Click += delegate { ToggleAutostart(); };
            menu.Items.Add(miAuto);
            miTray = new ToolStripMenuItem(); miTray.CheckOnClick = true;
            miTray.Click += delegate
            {
                cfg.HideTray = miTray.Checked; SaveQuiet();
                tray.Visible = !cfg.HideTray;
                if (cfg.HideTray) { win.SetTarget(Screen.PrimaryScreen.WorkingArea); win.ShowInfo(L.G("tray_hidden")); }
            };
            menu.Items.Add(miTray);
            menu.Items.Add(new ToolStripSeparator());
            miExit = new ToolStripMenuItem(); miExit.Click += delegate { ExitApp(); };
            menu.Items.Add(miExit);
            menu.Opening += delegate { RefreshMenu(); };
            menu.Closed += delegate
            {
                if (!menuByKey) return;
                menuByKey = false;
                if (lastWindow != IntPtr.Zero) Native.ForceForeground(lastWindow);
            };
            HideMenuFromCapture(menu);
            RefreshMenu();
        }

        /// <summary>Меню и все подменю — отдельные окна: прячем каждое от скриншотов и показа экрана до первого кадра.</summary>
        internal static void HideMenuFromCapture(ToolStripDropDown dd)
        {
            dd.DropShadowEnabled = false;   // тень — отдельное окно Windows, её от снимков не спрятать
            dd.Opening += delegate { Native.HideFromCapture(dd.Handle); };
            foreach (ToolStripItem it in dd.Items)
            {
                ToolStripMenuItem mi = it as ToolStripMenuItem;
                if (mi != null && mi.HasDropDownItems) HideMenuFromCapture(mi.DropDown);
            }
        }

        void RefreshMenu()
        {
            actions[0].Text = L.G("m1"); actions[1].Text = L.G("m2"); actions[2].Text = L.G("m3"); actions[3].Text = L.G("m4");
            miFast.Text = L.G("fast"); miFast.Checked = cfg.FastMode;
            miMode.Text = L.G("mode");
            modeItems[0].Text = L.G("mode_auto"); modeItems[1].Text = L.G("mode_test");
            modeItems[0].Checked = cfg.Mode == "auto"; modeItems[1].Checked = cfg.Mode == "test";
            miModel.Text = L.G("model");
            string[] provNames = new string[] { L.G("prov_auto"), "Groq (qwen3.8-27b)", "Gemini (3.5 flash-lite)", "ChatGPT (Codex)", "Claude Haiku",
                L.G("prov_codexpro"), L.G("prov_codexsol"), L.G("prov_codexterra"), L.G("prov_sonnet"), L.G("prov_opus"), L.G("prov_localqwen") };
            for (int i = 0; i < ProvIds.Length; i++) { provItems[i].Text = provNames[i]; provItems[i].Checked = cfg.Provider == ProvIds[i] && !cfg.FastMode; provItems[i].Enabled = !cfg.FastMode; }
            miLang.Text = L.G("lang");
            langItems[0].Checked = cfg.Language == "ru"; langItems[1].Checked = cfg.Language == "de"; langItems[2].Checked = cfg.Language == "en";
            miSettings.Text = L.G("settings");
            miAuto.Text = L.G("autostart"); miAuto.Checked = File.Exists(ShortcutPath());
            miTray.Text = L.G("hide_tray"); miTray.Checked = cfg.HideTray;
            miExit.Text = L.G("exit");
        }

        void SaveQuiet() { try { cfg.Save(); } catch (Exception e) { Log.Write("Сохранение: " + e.GetType().Name); } }

        // ---------- запуск действий ----------
        void TrackForeground()
        {
            try
            {
                IntPtr fg = Native.GetForegroundWindow();
                if (fg == IntPtr.Zero) return;
                uint pid; Native.GetWindowThreadProcessId(fg, out pid);
                if (pid == ownPid) return;
                string cls = Native.ClassNameOf(fg);
                if (cls == "Shell_TrayWnd" || cls == "Shell_SecondaryTrayWnd" || cls == "NotifyIconOverflowWindow" ||
                    cls == "TopLevelWindowForOverflowXamlIsland" || cls == "XamlExplorerHostIslandWindow" ||
                    cls == "Windows.UI.Core.CoreWindow" || cls == "#32768" || cls == "TaskListThumbnailWnd") return;
                lastWindow = fg;
                if (hook.Passed > loggedPass)
                {
                    loggedPass = hook.Passed;
                    Log.Write("Ctrl+Shift+1…4 пропущено в " + hook.LastPassedTo + " (клавиши принадлежат расширению)");
                }
            }
            catch { }
        }

        /// <summary>Ctrl+Shift+0: то же меню, что у значка, — у курсора (работает и без значка в трее).</summary>
        void ShowMenuByKey()
        {
            if (menu.Visible) { menu.Close(); return; }
            menuByKey = true;
            menu.Show(Cursor.Position);
            Native.ForceForeground(menu.Handle);   // фокус меню: иначе оно не закроется щелчком мимо и не слушает стрелки
        }

        void RunFromMenu(int n)
        {
            IntPtr target = lastWindow;
            if (n == 3 && target != IntPtr.Zero) Native.ForceForeground(target);
            RunAction(n, target);
        }

        void RunAction(int n, IntPtr hwnd)
        {
            if (busy) { win.SetTarget(WorkingAreaOf(hwnd)); win.ShowInfo(L.G("busy")); return; }
            busy = true;
            Settings snapshot = cfg;
            Thread t = new Thread(delegate () { Work(n, hwnd, snapshot); });
            t.SetApartmentState(ApartmentState.STA);
            t.IsBackground = true;
            t.Start();
        }

        static Rectangle WorkingAreaOf(IntPtr hwnd)
        {
            try { return hwnd == IntPtr.Zero ? Screen.PrimaryScreen.WorkingArea : Screen.FromHandle(hwnd).WorkingArea; }
            catch { return Screen.PrimaryScreen.WorkingArea; }
        }

        void UI(Action a) { try { invoker.Invoke(a); } catch (Exception e) { Log.Write("UI: " + e.GetType().Name); } }

        class UserMessage : Exception { public UserMessage(string m) : base(m) { } }

        void Work(int n, IntPtr hwnd, Settings s)
        {
            Stopwatch sw = Stopwatch.StartNew();
            Rectangle wa = WorkingAreaOf(hwnd);
            try
            {
                UI(delegate { win.SetTarget(wa); });
                string text = null, jpeg = null, source = "";
                Log.Write("Действие " + n + " (окно: " + Native.ProcessNameOf(hwnd) + ")");
                if (n == 1)
                {
                    UI(delegate { win.ShowLoading(L.G("reading")); });
                    text = UiaText.GetWindowText(hwnd);
                    if (text == null) throw new UserMessage(L.G("err_notext"));
                    source = "ВОПРОС И ВАРИАНТЫ — ТЕКСТ ОКНА WINDOWS";
                }
                else if (n == 3)
                {
                    text = SelectionGrab.GetSelectedText();
                    if (text == null) throw new UserMessage(L.G("err_nosel"));
                    source = "ВЫДЕЛЕННЫЙ ТЕКСТ";
                }
                else if (n == 2)
                {
                    UI(delegate { win.HideNow(); });
                    Thread.Sleep(180);
                    using (Bitmap bmp = ScreenCap.CaptureRect(ScreenCap.MonitorOf(hwnd)))
                        jpeg = ScreenCap.ToJpegDataUrl(bmp, s.Quality, 1920);
                    source = "JPEG ВСЕГО ЭКРАНА WINDOWS";
                }
                else
                {
                    UI(delegate { win.HideNow(); });
                    Thread.Sleep(180);
                    Rectangle virt = SystemInformation.VirtualScreen;
                    using (Bitmap full = ScreenCap.CaptureRect(virt))
                    {
                        Rectangle chosen = Rectangle.Empty; bool ok = false;
                        string hint = L.Lang == "de" ? "Bereich mit der Maus markieren · Esc = Abbruch" :
                                      L.Lang == "en" ? "Drag to select an area · Esc = cancel" : "Обведи область мышью · Esc — отмена";
                        UI(delegate
                        {
                            using (RegionSelector f = new RegionSelector(full, virt, hint, scale))
                            {
                                f.ShowDialog();
                                ok = f.Chosen; chosen = f.Selection;
                            }
                        });
                        if (!ok) { UI(delegate { win.ShowInfo(L.G("err_cancel")); }); return; }
                        chosen.Intersect(new Rectangle(0, 0, full.Width, full.Height));
                        if (chosen.Width < 24 || chosen.Height < 24) throw new UserMessage(L.G("err_small"));
                        using (Bitmap crop = full.Clone(chosen, full.PixelFormat))
                            jpeg = ScreenCap.ToJpegDataUrl(crop, s.Quality, 1920);
                    }
                    source = "ВЫДЕЛЕННЫЙ JPEG";
                }
                UI(delegate { win.ShowLoading(L.G("loading")); });
                Outcome outcome;
                using (CancellationTokenSource cts = new CancellationTokenSource(180000))   // страховка 3 мин: умные модели думают долго
                    outcome = Providers.Solve(s, s.Mode, source, text, jpeg, cts.Token).GetAwaiter().GetResult();
                double sec = sw.Elapsed.TotalSeconds;
                Log.Write("Ответ: " + outcome.Label + ", " + sec.ToString("0.0") + " с");
                UI(delegate { win.ShowAnswer(outcome.Answer, outcome.Label, sec); });
            }
            catch (UserMessage um) { UI(delegate { win.ShowError(um.Message); }); }
            catch (OperationCanceledException) { UI(delegate { win.ShowError(L.G("err_timeout")); }); }
            catch (Exception e)
            {
                string m = Providers.Short(e.Message);
                Log.Write("Ошибка: " + m);
                UI(delegate { win.ShowError(m); });
            }
            finally { busy = false; }
        }

        // ---------- настройки, мост, автозапуск ----------
        void OpenSettings()
        {
            using (SettingsForm f = new SettingsForm(cfg, scale))
            {
                f.ShowDialog();
                if (f.Saved) { Log.Write("Настройки сохранены"); RefreshMenu(); }
            }
        }

        static string ShortcutPath() { return Autostart.ShortcutPath(); }

        void ToggleAutostart()
        {
            try
            {
                bool on = Autostart.Toggle();
                if (on) win.ShowInfo(L.G("autostart_on"));
            }
            catch (Exception e) { win.ShowError("Автозапуск: " + e.Message); }
            RefreshMenu();
        }

        void ExitApp()
        {
            hook.Stop();
            tray.Visible = false;
            tray.Dispose();
            win.Dispose();
            ExitThread();
        }
    }

    /// <summary>Автозапуск: ярлык в «Автозагрузке». Включение убирает отдельный ярлык моста (в Корзину): мост поднимает сама программа.</summary>
    static class Autostart
    {
        public static string StartupDir = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
        public static string ShortcutPath() { return Path.Combine(StartupDir, "Quick Answer Desktop.lnk"); }

        public static bool Toggle()
        {
            string p = ShortcutPath();
            if (File.Exists(p)) { File.Delete(p); Log.Write("Автозапуск: выключен"); return false; }
            Type t = Type.GetTypeFromProgID("WScript.Shell");
            object sh = Activator.CreateInstance(t);
            object lnk = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, sh, new object[] { p });
            Type lt = lnk.GetType();
            lt.InvokeMember("TargetPath", BindingFlags.SetProperty, null, lnk, new object[] { Application.ExecutablePath });
            lt.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, lnk, new object[] { Path.GetDirectoryName(Application.ExecutablePath) });
            lt.InvokeMember("Description", BindingFlags.SetProperty, null, lnk, new object[] { "Quick Answer Desktop" });
            lt.InvokeMember("Save", BindingFlags.InvokeMethod, null, lnk, null);
            Log.Write("Автозапуск: включён");
            string old = Path.Combine(StartupDir, "Quick Answer Bridge.lnk");
            if (File.Exists(old))
            {
                Microsoft.VisualBasic.FileIO.FileSystem.DeleteFile(old, Microsoft.VisualBasic.FileIO.UIOption.OnlyErrorDialogs, Microsoft.VisualBasic.FileIO.RecycleOption.SendToRecycleBin);
                Log.Write("Ярлык «Quick Answer Bridge» убран в Корзину");
            }
            return true;
        }
    }
}
