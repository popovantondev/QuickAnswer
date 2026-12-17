// Quick Answer Desktop — захват: текст окна (UI Automation), снимок экрана, выделенный текст, обводка области.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Automation;
using System.Windows.Forms;

namespace QuickAnswerDesktop
{
    static class UiaText
    {
        static readonly HashSet<ControlType> Skip = new HashSet<ControlType> {
            ControlType.TitleBar, ControlType.ScrollBar, ControlType.MenuBar, ControlType.Menu, ControlType.MenuItem,
            ControlType.ToolBar, ControlType.Thumb, ControlType.Separator, ControlType.Image, ControlType.ToolTip,
            ControlType.StatusBar, ControlType.Header, ControlType.HeaderItem, ControlType.Window, ControlType.Tab,
            ControlType.Slider, ControlType.Spinner, ControlType.ProgressBar };

        /// <summary>Читает текст окна через UI Automation. Возвращает null, если текста нет (&lt; 20 знаков).</summary>
        public static string GetWindowText(IntPtr hwnd)
        {
            string result = null;
            Thread t = new Thread(delegate () { try { result = Read(hwnd); } catch (Exception e) { Log.Write("UIA: " + e.GetType().Name); } });
            t.IsBackground = true;
            t.SetApartmentState(ApartmentState.MTA);
            t.Start();
            if (!t.Join(8000)) { Log.Write("UIA: превышено время"); return null; }
            return result;
        }

        static string Read(IntPtr hwnd)
        {
            AutomationElement root = AutomationElement.FromHandle(hwnd);
            CacheRequest cr = new CacheRequest();
            cr.Add(AutomationElement.NameProperty);
            cr.Add(AutomationElement.ControlTypeProperty);
            cr.Add(AutomationElement.IsOffscreenProperty);
            cr.Add(AutomationElement.IsTextPatternAvailableProperty);
            cr.Add(AutomationElement.IsValuePatternAvailableProperty);
            cr.Add(TextPattern.Pattern);
            cr.Add(ValuePattern.Pattern);
            cr.AutomationElementMode = AutomationElementMode.Full;
            AutomationElementCollection all;
            using (cr.Activate())
            {
                all = root.FindAll(TreeScope.Descendants, Condition.TrueCondition);
            }
            List<string> lines = new List<string>();
            List<string> big = new List<string>();
            HashSet<string> seen = new HashSet<string>();
            int total = 0;
            foreach (AutomationElement e in all)
            {
                if (total > 14000) break;
                try
                {
                    if (e.Cached.IsOffscreen) continue;
                    string text = null;
                    bool isBig = false;
                    if ((bool)e.GetCachedPropertyValue(AutomationElement.IsTextPatternAvailableProperty))
                    {
                        TextPattern tp = (TextPattern)e.GetCachedPattern(TextPattern.Pattern);
                        text = tp.DocumentRange.GetText(20000);
                        isBig = true;
                    }
                    else if ((bool)e.GetCachedPropertyValue(AutomationElement.IsValuePatternAvailableProperty) &&
                             (e.Cached.ControlType == ControlType.Edit || e.Cached.ControlType == ControlType.ComboBox))
                    {
                        ValuePattern vp = (ValuePattern)e.GetCachedPattern(ValuePattern.Pattern);
                        text = vp.Cached.Value;
                    }
                    else if (!Skip.Contains(e.Cached.ControlType))
                    {
                        text = e.Cached.Name;
                    }
                    if (text == null) continue;
                    text = text.Replace("\r\n", "\n").Replace('\u00A0', ' ').Trim();
                    if (text.Length < 1) continue;
                    if (!isBig)
                    {
                        if (seen.Contains(text)) continue;
                        bool inside = false;
                        foreach (string b in big) if (b.Contains(text)) { inside = true; break; }
                        if (inside) continue;
                    }
                    seen.Add(text);
                    if (isBig) big.Add(text);
                    lines.Add(text);
                    total += text.Length + 1;
                }
                catch { }
            }
            string joined = string.Join("\n", lines.ToArray());
            if (joined.Length > 14000) joined = joined.Substring(0, 14000);
            return joined.Trim().Length >= 20 ? joined : null;
        }
    }

    static class ScreenCap
    {
        public static Bitmap CaptureRect(Rectangle r)
        {
            Bitmap b = new Bitmap(r.Width, r.Height, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(b)) g.CopyFromScreen(r.Location, Point.Empty, r.Size);
            return b;
        }

        public static Rectangle MonitorOf(IntPtr hwnd)
        {
            try { return Screen.FromHandle(hwnd).Bounds; } catch { return Screen.PrimaryScreen.Bounds; }
        }

        /// <summary>JPEG data-URL; крупные снимки уменьшаются до maxDim по длинной стороне.</summary>
        public static string ToJpegDataUrl(Bitmap src, int quality, int maxDim)
        {
            Bitmap work = src;
            bool own = false;
            int big = Math.Max(src.Width, src.Height);
            if (big > maxDim)
            {
                double k = (double)maxDim / big;
                int w = Math.Max(1, (int)(src.Width * k)), h = Math.Max(1, (int)(src.Height * k));
                work = new Bitmap(w, h, PixelFormat.Format24bppRgb);
                own = true;
                using (Graphics g = Graphics.FromImage(work))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(src, 0, 0, w, h);
                }
            }
            try
            {
                ImageCodecInfo codec = ImageCodecInfo.GetImageEncoders().First(c => c.MimeType == "image/jpeg");
                EncoderParameters ep = new EncoderParameters(1);
                ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, (long)quality);
                using (MemoryStream ms = new MemoryStream())
                {
                    work.Save(ms, codec, ep);
                    return "data:image/jpeg;base64," + Convert.ToBase64String(ms.ToArray());
                }
            }
            finally { if (own) work.Dispose(); }
        }
    }

    static class SelectionGrab
    {
        /// <summary>
        /// Выделенный текст: сохранить буфер, послать Ctrl+C, прочитать, вернуть буфер. Только в STA-потоке.
        /// </summary>
        public static string GetSelectedText()
        {
            DataObject saved = SaveClipboard();
            string text = null;
            try
            {
                // ждём, пока пользователь отпустит Ctrl+Shift+3, иначе приложение увидит Ctrl+Shift+C
                DateTime until = DateTime.Now.AddMilliseconds(1200);
                while (DateTime.Now < until && (Native.IsDown(Native.VK_SHIFT) || Native.IsDown(Native.VK_CONTROL) || Native.IsDown(0x33)))
                    Thread.Sleep(20);
                if (Native.IsDown(Native.VK_SHIFT)) Native.ReleaseShift();
                TryClipboard(delegate { Clipboard.Clear(); });
                uint seq = Native.GetClipboardSequenceNumber();
                for (int attempt = 0; attempt < 2 && text == null; attempt++)
                {
                    Native.SendCtrlC();     // при неудаче один повтор: приложения иногда теряют первое нажатие
                    DateTime end = DateTime.Now.AddMilliseconds(attempt == 0 ? 700 : 900);
                    while (DateTime.Now < end)
                    {
                        Thread.Sleep(40);
                        if (Native.GetClipboardSequenceNumber() == seq) continue;
                        string t = null;
                        TryClipboard(delegate { if (Clipboard.ContainsText()) t = Clipboard.GetText(TextDataFormat.UnicodeText); });
                        if (!string.IsNullOrEmpty(t)) { text = t; break; }
                    }
                }
            }
            finally { RestoreClipboard(saved); }
            Log.Write("Выделение: буфер менялся=" + (text != null || false) + ", длина=" + (text == null ? 0 : text.Length) + ", окно=" + Native.ProcessNameOf(Native.GetForegroundWindow()));
            return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }

        static void TryClipboard(Action a)
        {
            for (int i = 0; i < 6; i++)
            {
                try { a(); return; } catch { Thread.Sleep(40); }
            }
        }

        static DataObject SaveClipboard()
        {
            DataObject copy = null;
            TryClipboard(delegate
            {
                IDataObject src = Clipboard.GetDataObject();
                if (src == null) return;
                DataObject d = new DataObject();
                int n = 0;
                foreach (string f in src.GetFormats(false))
                {
                    try
                    {
                        object o = src.GetData(f, false);
                        if (o == null) continue;
                        if (o is MemoryStream) { MemoryStream ms = (MemoryStream)o; byte[] b = ms.ToArray(); o = new MemoryStream(b); }
                        d.SetData(f, false, o); n++;
                    }
                    catch { }
                }
                if (n > 0) copy = d;
            });
            return copy;
        }

        static void RestoreClipboard(DataObject saved)
        {
            TryClipboard(delegate
            {
                if (saved != null) Clipboard.SetDataObject(saved, true, 5, 50);
                else Clipboard.Clear();
            });
        }
    }

    /// <summary>Затемнённый экран, рамка мышью; Esc — отмена.</summary>
    class RegionSelector : Form
    {
        readonly Bitmap shot;
        readonly Rectangle virt;
        Point? start;
        Rectangle sel;
        readonly string hint;
        readonly float scale;
        System.Windows.Forms.Timer escTimer;
        public Rectangle Selection;      // в координатах снимка
        public bool Chosen;

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Native.HideFromCapture(Handle); }

        public RegionSelector(Bitmap shot, Rectangle virt, string hint, float scale)
        {
            this.shot = shot; this.virt = virt; this.hint = hint; this.scale = scale;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = virt;
            ShowInTaskbar = false;
            TopMost = true;
            DoubleBuffered = true;
            Cursor = Cursors.Cross;
            KeyPreview = true;
            BackColor = Color.Black;
            escTimer = new System.Windows.Forms.Timer();
            escTimer.Interval = 60;
            escTimer.Tick += delegate { if (Native.IsDown(Native.VK_ESCAPE)) { Chosen = false; Close(); } };
            Shown += delegate
            {
                Native.ForceForeground(Handle);
                Activate();
                escTimer.Start();
            };
            FormClosed += delegate { escTimer.Stop(); escTimer.Dispose(); };
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) { start = e.Location; sel = Rectangle.Empty; }
            else if (e.Button == MouseButtons.Right) { Chosen = false; Close(); }
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (start == null) return;
            sel = Norm(start.Value, e.Location);
            Invalidate();
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || start == null) return;
            sel = Norm(start.Value, e.Location);
            start = null;
            Selection = sel; Chosen = true;
            Close();
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { Chosen = false; Close(); }
        }
        static Rectangle Norm(Point a, Point b)
        {
            return new Rectangle(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y));
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.DrawImage(shot, 0, 0, shot.Width, shot.Height);
            using (SolidBrush dim = new SolidBrush(Color.FromArgb(140, 0, 0, 0))) g.FillRectangle(dim, 0, 0, Width, Height);
            if (sel.Width > 0 && sel.Height > 0)
            {
                g.DrawImage(shot, sel, sel, GraphicsUnit.Pixel);
                using (Pen p = new Pen(Color.FromArgb(255, 154, 31), Math.Max(2, (int)(2 * scale)))) g.DrawRectangle(p, sel);
            }
            using (Font f = new Font("Segoe UI", 13f, FontStyle.Bold))
            {
                Size sz = TextRenderer.MeasureText(hint, f);
                Rectangle box = new Rectangle((Width - sz.Width) / 2 - 12, (int)(24 * scale), sz.Width + 24, sz.Height + 12);
                using (SolidBrush b = new SolidBrush(Color.FromArgb(230, 27, 29, 34))) g.FillRectangle(b, box);
                using (Pen p = new Pen(Color.FromArgb(255, 154, 31), 2)) g.DrawRectangle(p, box);
                TextRenderer.DrawText(g, hint, f, new Point(box.X + 12, box.Y + 6), Color.White);
            }
        }
    }
}
