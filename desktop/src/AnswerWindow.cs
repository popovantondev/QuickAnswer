// Quick Answer Desktop — окно ответа (оформление в стиле оверлея расширения edge-quick-answer).
// Слоистое окно с попиксельной прозрачностью (UpdateLayeredWindow): гладкие скруглённые углы и мягкая тень.
// Всё рисуется вручную в одну картинку; текст меряется той же функцией, что и рисуется, поэтому не обрезается.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QuickAnswerDesktop
{

    static class Theme
    {
        // палитра оверлея расширения (content.js)
        public static readonly Color Orange = Color.FromArgb(245, 138, 50);     // #f58a32 рамка
        public static readonly Color Accent = Color.FromArgb(255, 182, 121);    // #ffb679 заголовки
        public static readonly Color Dark = Color.FromArgb(21, 30, 48);         // #151e30 фон ответа
        public static readonly Color Text = Color.FromArgb(248, 250, 252);      // #f8fafc
        public static readonly Color Muted = Color.FromArgb(176, 190, 212);     // пояснение
        public static readonly Color LoadBg = Color.FromArgb(32, 43, 56);       // #202b38
        public static readonly Color LoadBorder = Color.FromArgb(214, 138, 75); // #d68a4b
        public static readonly Color InfoBg = Color.FromArgb(23, 69, 91);       // #17455b
        public static readonly Color InfoBorder = Color.FromArgb(58, 143, 145); // #3a8f91
        public static readonly Color InfoAccent = Color.FromArgb(160, 226, 222);
        public static readonly Color RedBg = Color.FromArgb(118, 30, 37);
        public static readonly Color RedBorder = Color.FromArgb(239, 83, 80);
        public static readonly Color RedAccent = Color.FromArgb(255, 204, 204);
        public static readonly Color Ink = Color.FromArgb(24, 26, 32);          // тёмный текст на светлых плашках

        public static Color KahootColor(string name)
        {
            switch (name)
            {
                case "КРАСНЫЙ": return Color.FromArgb(226, 27, 60);
                case "СИНИЙ": return Color.FromArgb(19, 104, 206);
                case "ЖЁЛТЫЙ": return Color.FromArgb(216, 158, 0);
                case "ЗЕЛЁНЫЙ": return Color.FromArgb(38, 137, 12);
                default: return Color.FromArgb(90, 98, 112);
            }
        }

        /// <summary>Цвет текста на плитке Kahoot: на жёлтом — тёмный (контраст), на остальных — белый.</summary>
        public static Color KahootTextColor(string name)
        {
            return name == "ЖЁЛТЫЙ" ? Ink : Color.White;
        }

        /// <summary>Фигура Kahoot: 0 треугольник, 1 ромб, 2 круг, 3 квадрат, -1 нет.</summary>
        public static int KahootShape(string name)
        {
            switch (name)
            {
                case "КРАСНЫЙ": return 0;
                case "СИНИЙ": return 1;
                case "ЖЁЛТЫЙ": return 2;
                case "ЗЕЛЁНЫЙ": return 3;
                default: return -1;
            }
        }
    }

    /// <summary>Окно ответа: тёмное, оранжевая рамка, поверх всех окон, фокус не забирает.</summary>
    class AnswerWindow : Form
    {
        // ---- элементы рисунка ----
        const int OpText = 0, OpFill = 1, OpLine = 2, OpTile = 3, OpProgress = 4, OpDot = 5, OpErrIcon = 6, OpBullet = 7;

        class Op
        {
            public int K;
            public RectangleF R, R2;
            public string T;
            public Font F;
            public Color C, C2;
            public bool Center;
            public float Radius;
            public int Shape;
        }

        delegate float BodyFn(float y, float x, float w);

        readonly float sc;
        readonly Font fTitle, fBig, fLong, fMid, fInfo, fBody, fBodyB, fCaption, fTile;
        readonly StringFormat fmtL, fmtC;
        readonly Bitmap measBmp;
        readonly Graphics mg;
        readonly System.Windows.Forms.Timer tick;
        readonly Stopwatch sw = new Stopwatch();
        readonly List<Op> ops = new List<Op>();

        Rectangle area;
        Color bg, br, ac;
        int cardW, cardH, margin, winX, winY;
        float radius, bw;
        RectangleF closeRect;
        bool loading, hoverClose;
        double totalMs, remainingMs, phase;
        Bitmap last;

        public AnswerWindow(float scale)
        {
            sc = scale <= 0 ? 1f : scale;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            Text = "Quick Answer";
            AutoScaleMode = AutoScaleMode.None;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);

            margin = S(14);
            radius = SF(13);
            bw = Math.Max(1f, SF(1.5f));

            fTitle = PxFont("Segoe UI Semibold", 13f, FontStyle.Regular);
            fBig = PxFont("Segoe UI", 34f, FontStyle.Bold);
            fLong = PxFont("Segoe UI", 18f, FontStyle.Bold);
            fMid = PxFont("Segoe UI Semibold", 16f, FontStyle.Regular);
            fInfo = PxFont("Segoe UI Semibold", 15f, FontStyle.Regular);
            fBody = PxFont("Segoe UI", 14f, FontStyle.Regular);
            fBodyB = PxFont("Segoe UI", 14f, FontStyle.Bold);
            fCaption = PxFont("Segoe UI Semibold", 12f, FontStyle.Regular);
            fTile = PxFont("Segoe UI", 24f, FontStyle.Bold);

            fmtL = new StringFormat();
            fmtL.Alignment = StringAlignment.Near;
            fmtL.Trimming = StringTrimming.None;
            fmtC = new StringFormat();
            fmtC.Alignment = StringAlignment.Center;
            fmtC.Trimming = StringTrimming.None;

            measBmp = new Bitmap(4, 4, PixelFormat.Format32bppArgb);
            mg = Graphics.FromImage(measBmp);
            mg.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            tick = new System.Windows.Forms.Timer();
            tick.Interval = 40;
            tick.Tick += delegate { OnTick(); };
            area = Screen.PrimaryScreen.WorkingArea;
        }

        int S(float v) { return (int)Math.Round(v * sc); }
        float SF(float v) { return v * sc; }
        Font PxFont(string family, float px, FontStyle st) { return new Font(family, px * sc, st, GraphicsUnit.Pixel); }

        protected override bool ShowWithoutActivation { get { return true; } }
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Native.HideFromCapture(Handle); }
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                // NOACTIVATE | TOOLWINDOW | TOPMOST | LAYERED (попиксельная прозрачность)
                cp.ExStyle |= 0x08000000 | 0x00000080 | 0x00000008 | 0x00080000;
                return cp;
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0021) { m.Result = (IntPtr)3; return; }   // WM_MOUSEACTIVATE → MA_NOACTIVATE
            base.WndProc(ref m);
        }

        public void HideNow()
        {
            tick.Stop();
            hoverClose = false;
            if (Visible) Hide();
        }

        public void SetTarget(Rectangle workingArea) { area = workingArea; }

        // ================= публичные состояния =================

        public void ShowLoading(string text)
        {
            Present(Theme.LoadBg, Theme.LoadBorder, Theme.Accent, "Quick Answer", OpDot, delegate (float y, float x, float w)
            {
                y += Txt(text, fInfo, Theme.Text, x, y, w, false);
                y += S(12);
                Op p = new Op(); p.K = OpProgress; p.R = new RectangleF(x, y, w, SF(4)); p.C = Theme.Orange;
                ops.Add(p);
                return y + SF(4);
            }, 60, true);
        }

        public void ShowInfo(string text)
        {
            Present(Theme.InfoBg, Theme.InfoBorder, Theme.InfoAccent, "Quick Answer", OpDot, delegate (float y, float x, float w)
            {
                return y + Txt(text, fInfo, Theme.Text, x, y, w, false);
            }, 8, false);
        }

        public void ShowError(string text)
        {
            string head = "Quick Answer · " + (L.Lang == "de" ? "Fehler" : L.Lang == "en" ? "Error" : "ошибка");
            Present(Theme.RedBg, Theme.RedBorder, Theme.RedAccent, head, OpErrIcon, delegate (float y, float x, float w)
            {
                List<string> parts = new List<string>();
                foreach (string p in (text ?? "").Split('|'))
                    if (p.Trim().Length > 0) parts.Add(p.Trim());
                if (parts.Count <= 1) return y + Txt((text ?? "").Trim(), fBody, Color.White, x, y, w, false);
                float lineH = LineHeight(fBody);
                for (int i = 0; i < parts.Count; i++)
                {
                    if (i > 0) y += S(7);
                    Op b = new Op(); b.K = OpBullet; b.C = Theme.RedAccent;
                    b.R = new RectangleF(x + SF(3), y + lineH / 2f, 0, 0);
                    ops.Add(b);
                    y += Txt(parts[i], fBody, Color.White, x + S(14), y, w - S(14), false);
                }
                return y;
            }, 20, false);
        }

        public void ShowAnswer(Result r, string label, double seconds)
        {
            string head = "Quick Answer · " + label + " · " + seconds.ToString("0.0") + " " + L.G("seconds");
            Present(Theme.Dark, Theme.Orange, Theme.Accent, head, OpDot, delegate (float y, float x, float w)
            {
                return AnswerBody(r, y, x, w);
            }, 20, false);
        }

        public Bitmap Snapshot()
        {
            // Картинка, которую получает экран (с тенью), поверх светло-серого «рабочего стола», чтобы тень было видно.
            if (last == null) return new Bitmap(1, 1);
            Bitmap b = new Bitmap(last.Width, last.Height, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(b))
            {
                g.Clear(Color.FromArgb(226, 229, 234));
                g.DrawImage(last, 0, 0, last.Width, last.Height);
            }
            return b;
        }

        // ================= содержимое ответа =================

        float AnswerBody(Result r, float y, float x, float w)
        {
            string ans = (r.Answer ?? "").Trim();
            string sel = (r.SelectedText ?? "").Trim();
            string expl = (r.Explanation ?? "").Trim();

            if (ans == "НЕВИДНО")
            {
                y += Txt(L.Lang == "de" ? "Frage nicht erkannt" : L.Lang == "en" ? "Could not read the question" : "Не разобрал вопрос",
                    fLong, Theme.Text, x, y, w, false);
                y += S(4);
                y += Txt(L.Lang == "de" ? "Versuche Strg+Umschalt+4 (Bereich)." : L.Lang == "en" ? "Try Ctrl+Shift+4 (region)." : "Попробуй Ctrl+Shift+4 (область).",
                    fBody, Theme.Muted, x, y, w, false);
                return y;
            }

            if (r.QuizMode == "kahoot")
            {
                bool first = true;
                foreach (string raw in ans.Split(','))
                {
                    string name = raw.Trim();
                    if (name.Length == 0) continue;
                    if (!first) y += S(8);
                    first = false;
                    y = Tile(name, x, y, w);
                }
                return y;
            }

            if (r.Pairs != null && r.Pairs.Count > 0)
            {
                y += Txt(L.Lang == "de" ? "ZUORDNUNG" : L.Lang == "en" ? "MATCHING" : "СОПОСТАВЛЕНИЕ", fCaption, Theme.Accent, x, y, w, false);
                foreach (Pair p in r.Pairs)
                {
                    y += S(7);
                    Line(x, y, w, Color.FromArgb(40, 255, 255, 255));
                    y += S(7);
                    y += Txt((p.Item ?? "") + "  →", fBodyB, Theme.Accent, x, y, w, false);
                    y += Txt(p.Choice ?? "", fBody, Theme.Text, x, y, w, false);
                }
                return Explanation(expl, y, x, w);
            }

            if (ans.Length > 0)
            {
                y += S(2);
                SizeF one = mg.MeasureString(ans, fBig, new PointF(0, 0), fmtL);
                float pillW = (float)Math.Ceiling(one.Width) + S(26);
                float pillH = (float)Math.Ceiling(one.Height);
                if (ans.IndexOf('\n') < 0 && pillW <= w)
                {
                    pillW = Math.Max(pillW, S(64));
                    Op p = new Op(); p.K = OpFill; p.R = new RectangleF(x, y, pillW, pillH); p.C = Theme.Orange; p.Radius = SF(11);
                    ops.Add(p);
                    Op t = new Op(); t.K = OpText; t.T = ans; t.F = fBig; t.C = Theme.Ink; t.Center = true;
                    t.R = new RectangleF(x, y - SF(1), pillW, pillH);
                    ops.Add(t);
                    y += pillH;
                }
                else
                {
                    y += Txt(ans, fLong, Theme.Text, x, y, w, false);
                }
            }
            if (sel.Length > 0)
            {
                y += S(10);
                y += Txt(sel, fMid, Theme.Text, x, y, w, false);
            }
            return Explanation(expl, y, x, w);
        }

        float Explanation(string expl, float y, float x, float w)
        {
            if (expl.Length == 0) return y;
            y += S(12);
            Line(x, y, w, Color.FromArgb(48, 255, 255, 255));
            y += S(9);
            return y + Txt(expl, fBody, Theme.Muted, x, y, w, false);
        }

        float Tile(string name, float x, float y, float w)
        {
            float icon = SF(24), side = S(16) + icon + S(12);
            float textW = w - 2 * side;
            if (textW < S(80)) textW = w - side - S(12);
            SizeF sz = mg.MeasureString(name, fTile, new SizeF(textW, 100000f), fmtC);
            float th = (float)Math.Ceiling(sz.Height);
            float h = Math.Max(SF(64), th + S(20));
            Op o = new Op(); o.K = OpTile; o.T = name; o.F = fTile;
            o.R = new RectangleF(x, y, w, h);
            float tx = (textW == w - 2 * side) ? x + side : x + side;
            o.R2 = new RectangleF(tx, y + (h - th) / 2f, textW, th);
            o.C = Theme.KahootColor(name); o.C2 = Theme.KahootTextColor(name); o.Shape = Theme.KahootShape(name);
            o.Radius = SF(10);
            ops.Add(o);
            return y + h;
        }

        // ================= раскладка =================

        float Txt(string s, Font f, Color c, float x, float y, float w, bool center)
        {
            if (string.IsNullOrEmpty(s)) return 0;
            SizeF sz = mg.MeasureString(s, f, new SizeF(w, 100000f), center ? fmtC : fmtL);
            float h = (float)Math.Ceiling(sz.Height);
            Op o = new Op(); o.K = OpText; o.T = s; o.F = f; o.C = c; o.Center = center;
            o.R = new RectangleF(x, y, w, h);
            ops.Add(o);
            return h;
        }

        float LineHeight(Font f)
        {
            return (float)Math.Ceiling(mg.MeasureString("Ag", f, new PointF(0, 0), fmtL).Height);
        }

        void Line(float x, float y, float w, Color c)
        {
            Op o = new Op(); o.K = OpLine; o.R = new RectangleF(x, y, w, 0); o.C = c;
            ops.Add(o);
        }

        void LayoutCard(int w, string title, int icon, BodyFn body)
        {
            cardW = w;
            ops.Clear();
            float pad = S(16);
            closeRect = new RectangleF(w - S(8) - S(28), S(8), S(28), S(28));
            float iconSz = SF(16);
            float tx = pad + iconSz + S(8);
            float tw = closeRect.Left - S(4) - tx;
            float lineH = LineHeight(fTitle);
            float titleTop = closeRect.Top + (closeRect.Height - lineH) / 2f;

            Op ic = new Op(); ic.K = icon; ic.C = ac;
            ic.R = new RectangleF(pad, titleTop + lineH / 2f - iconSz / 2f, iconSz, iconSz);
            ops.Add(ic);
            float th = Txt(title, fTitle, ac, tx, titleTop, tw, false);

            float y = Math.Max(titleTop + th, closeRect.Bottom) + S(8);
            y = body(y, pad, w - 2 * pad);
            y += loading ? S(16) : S(22);   // внизу место под полоску таймера
            cardH = (int)Math.Ceiling(y);
        }

        void Present(Color bg_, Color br_, Color ac_, string title, int icon, BodyFn body, int seconds, bool isLoading)
        {
            bg = bg_; br = br_; ac = ac_; loading = isLoading;
            int baseW = S(380);
            int maxW = Math.Max(baseW, (int)(area.Width * 0.6));
            int w = baseW;
            for (int i = 0; i < 8; i++)
            {
                LayoutCard(w, title, icon, body);
                // окно не помещается по высоте — делаем шире, а не режем текст
                if (cardH + 2 * margin <= area.Height - S(16) || w >= maxW) break;
                w = Math.Min(maxW, (int)(w * 1.3));
            }
            totalMs = seconds * 1000.0;
            remainingMs = totalMs;
            phase = 0;
            hoverClose = false;
            sw.Reset(); sw.Start();

            int W = cardW + 2 * margin, H = cardH + 2 * margin;
            winX = area.Right - S(16) - cardW - margin;
            winY = area.Top + S(16) - margin;
            BuildBase();
            SetBounds(winX, winY, W, H);
            Redraw();
            if (!Visible) Show();
            Native.SetWindowPos(Handle, Native.HWND_TOPMOST, winX, winY, W, H, Native.SWP_NOACTIVATE);
            Redraw();
            tick.Stop();
            tick.Interval = isLoading ? 40 : 100;
            tick.Start();
        }

        // ================= таймер, мышь =================

        void OnTick()
        {
            if (!Visible) { tick.Stop(); return; }
            double dt = sw.Elapsed.TotalMilliseconds;
            sw.Reset(); sw.Start();
            Point m = Cursor.Position;
            Rectangle card = new Rectangle(winX + margin, winY + margin, cardW, cardH);
            bool over = card.Contains(m);
            if (loading) phase += dt / 1500.0;
            if (loading || !over) remainingMs -= dt;   // мышь над окном — таймер ждёт
            if (remainingMs <= 0) { HideNow(); return; }
            bool oc = CloseHit(new Point(m.X - winX, m.Y - winY));
            if (oc != hoverClose) { hoverClose = oc; Cursor = oc ? Cursors.Hand : Cursors.Default; }
            Redraw();
        }

        bool CloseHit(Point p)
        {
            RectangleF r = closeRect;
            r.Offset(margin, margin);
            r.Inflate(S(3), S(3));
            return r.Contains(p);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            bool oc = CloseHit(e.Location);
            if (oc != hoverClose)
            {
                hoverClose = oc;
                Cursor = oc ? Cursors.Hand : Cursors.Default;
                Redraw();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (hoverClose) { hoverClose = false; Cursor = Cursors.Default; if (Visible) Redraw(); }
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && CloseHit(e.Location)) { HideNow(); return; }
            base.OnMouseDown(e);
        }

        // ================= рисование =================

        static GraphicsPath Round(RectangleF r, float rad)
        {
            GraphicsPath p = new GraphicsPath();
            float d = Math.Max(0.5f, Math.Min(rad * 2, Math.Min(r.Width, r.Height)));
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        static void FillRound(Graphics g, RectangleF r, float rad, Color c)
        {
            using (GraphicsPath p = Round(r, rad))
            using (SolidBrush b = new SolidBrush(c))
                g.FillPath(b, p);
        }

        // Неподвижная часть (тень, карточка, текст, рамка) рисуется один раз на показ — baseBmp.
        // Каждый кадр таймера: копия baseBmp + подвижное (полоска таймера, полоса загрузки, подсветка крестика).
        Bitmap baseBmp;

        void BuildBase()
        {
            if (baseBmp != null) baseBmp.Dispose();
            baseBmp = RenderBase();
            if (last == null || last.Width != baseBmp.Width || last.Height != baseBmp.Height)
            {
                if (last != null) last.Dispose();
                last = new Bitmap(baseBmp.Width, baseBmp.Height, PixelFormat.Format32bppArgb);
            }
        }

        void Redraw()
        {
            if (cardW <= 0 || cardH <= 0 || baseBmp == null) return;
            using (Graphics g = Graphics.FromImage(last))
            {
                g.CompositingMode = CompositingMode.SourceCopy;
                g.DrawImageUnscaled(baseBmp, 0, 0);
                g.CompositingMode = CompositingMode.SourceOver;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                RectangleF inner = new RectangleF(margin, margin, cardW, cardH);
                inner.Inflate(-bw, -bw);
                using (GraphicsPath ip = Round(inner, Math.Max(1f, radius - bw)))
                {
                    g.SetClip(ip);
                    g.TranslateTransform(margin, margin);
                    foreach (Op o in ops)
                        if (o.K == OpProgress) DrawProgress(g, o);
                    if (hoverClose) DrawClose(g, true);
                    if (!loading && totalMs > 0)
                    {
                        // тонкая полоска «сколько осталось до закрытия»
                        float frac = (float)Math.Max(0, Math.Min(1, remainingMs / totalMs));
                        float lh = SF(2.5f), lx = S(16), lw = cardW - 2 * S(16), ly = cardH - S(10);
                        FillRound(g, new RectangleF(lx, ly, lw, lh), lh / 2f, Color.FromArgb(26, 255, 255, 255));
                        if (frac * lw >= lh)
                            FillRound(g, new RectangleF(lx, ly, lw * frac, lh), lh / 2f, Color.FromArgb(190, ac));
                    }
                }
            }
            Push(last);
        }

        Bitmap RenderBase()
        {
            int W = cardW + 2 * margin, H = cardH + 2 * margin;
            Bitmap bmp = new Bitmap(W, H, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                // мягкая тень: слои с убывающей прозрачностью, чуть сдвинута вниз
                int steps = margin;
                float dy = SF(4);
                float k = 3f * 80f / steps;
                for (int i = steps; i >= 1; i--)
                {
                    float t = 1f - (i - 1) / (float)steps;
                    int a = (int)Math.Round(k * t * t / 3f + 0.4f);
                    if (a <= 0) continue;
                    RectangleF sr = new RectangleF(margin - i, margin - i + dy, cardW + 2 * i, cardH + 2 * i - dy);
                    FillRound(g, sr, radius + i, Color.FromArgb(Math.Min(255, a), 0, 0, 0));
                }

                RectangleF card = new RectangleF(margin, margin, cardW, cardH);
                using (GraphicsPath cp = Round(card, radius))
                {
                    using (SolidBrush b = new SolidBrush(bg)) g.FillPath(b, cp);
                    GraphicsState st = g.Save();
                    g.SetClip(cp);
                    g.TranslateTransform(margin, margin);
                    foreach (Op o in ops) DrawOp(g, o);
                    DrawClose(g, false);
                    g.Restore(st);
                }
                RectangleF inner = card;
                inner.Inflate(-bw / 2f, -bw / 2f);
                using (GraphicsPath bp = Round(inner, radius - bw / 2f))
                using (Pen p = new Pen(br, bw))
                    g.DrawPath(p, bp);
            }
            return bmp;
        }

        void DrawProgress(Graphics g, Op o)
        {
            using (GraphicsPath tp = Round(o.R, o.R.Height / 2f))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(34, 255, 255, 255))) g.FillPath(b, tp);
                GraphicsState st = g.Save();
                g.SetClip(tp, CombineMode.Intersect);
                double f = phase % 1.0;
                float segW = o.R.Width * 0.35f;
                float sx = o.R.X + (float)(f * (o.R.Width + segW)) - segW;
                FillRound(g, new RectangleF(sx, o.R.Y, segW, o.R.Height), o.R.Height / 2f, o.C);
                g.Restore(st);
            }
        }

        void DrawOp(Graphics g, Op o)
        {
            switch (o.K)
            {
                case OpText:
                    using (SolidBrush b = new SolidBrush(o.C))
                        g.DrawString(o.T, o.F, b, new RectangleF(o.R.X, o.R.Y, o.R.Width, o.R.Height * 2 + 50), o.Center ? fmtC : fmtL);
                    break;
                case OpFill:
                    FillRound(g, o.R, o.Radius, o.C);
                    break;
                case OpLine:
                    using (Pen p = new Pen(o.C, Math.Max(1f, sc)))
                        g.DrawLine(p, o.R.X, o.R.Y, o.R.Right, o.R.Y);
                    break;
                case OpTile:
                    FillRound(g, o.R, o.Radius, o.C);
                    DrawShape(g, o.Shape, o.R.X + S(16) + SF(12), o.R.Y + o.R.Height / 2f, SF(24), o.C2);
                    using (SolidBrush b = new SolidBrush(o.C2))
                        g.DrawString(o.T, o.F, b, new RectangleF(o.R2.X, o.R2.Y, o.R2.Width, o.R2.Height * 2 + 50), fmtC);
                    break;
                case OpProgress:
                    break;   // рисуется в каждом кадре (Redraw)
                case OpDot:
                    {
                        float cx = o.R.X + o.R.Width / 2f, cy = o.R.Y + o.R.Height / 2f;
                        float r1 = SF(7), r2 = SF(4);
                        using (SolidBrush b = new SolidBrush(Color.FromArgb(60, o.C))) g.FillEllipse(b, cx - r1, cy - r1, 2 * r1, 2 * r1);
                        using (SolidBrush b = new SolidBrush(o.C)) g.FillEllipse(b, cx - r2, cy - r2, 2 * r2, 2 * r2);
                    }
                    break;
                case OpErrIcon:
                    {
                        float cx = o.R.X + o.R.Width / 2f, cy = o.R.Y + o.R.Height / 2f;
                        float r = SF(8.5f);
                        using (SolidBrush b = new SolidBrush(Theme.RedBorder)) g.FillEllipse(b, cx - r, cy - r, 2 * r, 2 * r);
                        using (SolidBrush b = new SolidBrush(Color.White))
                        {
                            FillRound(g, new RectangleF(cx - SF(1.1f), cy - SF(5), SF(2.2f), SF(6.2f)), SF(1.1f), Color.White);
                            float d = SF(2.4f);
                            g.FillEllipse(b, cx - d / 2f, cy + SF(2.6f), d, d);
                        }
                    }
                    break;
                case OpBullet:
                    {
                        float r = SF(2.6f);
                        using (SolidBrush b = new SolidBrush(o.C)) g.FillEllipse(b, o.R.X - r + SF(1), o.R.Y - r, 2 * r, 2 * r);
                    }
                    break;
            }
        }

        void DrawShape(Graphics g, int shape, float cx, float cy, float size, Color c)
        {
            float h = size / 2f;
            using (SolidBrush b = new SolidBrush(c))
            {
                switch (shape)
                {
                    case 0:
                        g.FillPolygon(b, new PointF[] { new PointF(cx, cy - h), new PointF(cx + h, cy + h * 0.8f), new PointF(cx - h, cy + h * 0.8f) });
                        break;
                    case 1:
                        g.FillPolygon(b, new PointF[] { new PointF(cx, cy - h), new PointF(cx + h * 0.8f, cy), new PointF(cx, cy + h), new PointF(cx - h * 0.8f, cy) });
                        break;
                    case 2:
                        g.FillEllipse(b, cx - h * 0.9f, cy - h * 0.9f, h * 1.8f, h * 1.8f);
                        break;
                    case 3:
                        FillRound(g, new RectangleF(cx - h * 0.8f, cy - h * 0.8f, h * 1.6f, h * 1.6f), SF(2), c);
                        break;
                }
            }
        }

        void DrawClose(Graphics g, bool hover)
        {
            RectangleF r = closeRect;
            if (hover)
                using (SolidBrush b = new SolidBrush(Color.FromArgb(46, 255, 255, 255)))
                    g.FillEllipse(b, r);
            float cx = r.X + r.Width / 2f, cy = r.Y + r.Height / 2f, h = SF(5);
            Color c = hover ? Color.White : Color.FromArgb(200, Theme.Text);
            using (Pen p = new Pen(c, Math.Max(1.2f, SF(1.7f))))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                g.DrawLine(p, cx - h, cy - h, cx + h, cy + h);
                g.DrawLine(p, cx - h, cy + h, cx + h, cy - h);
            }
        }

        // ================= вывод на экран =================

        void Push(Bitmap bmp)
        {
            if (!IsHandleCreated) CreateHandle();
            IntPtr screenDc = Ulw.GetDC(IntPtr.Zero);
            IntPtr memDc = Ulw.CreateCompatibleDC(screenDc);
            IntPtr hBmp = IntPtr.Zero, old = IntPtr.Zero;
            try
            {
                hBmp = bmp.GetHbitmap(Color.FromArgb(0));
                old = Ulw.SelectObject(memDc, hBmp);
                Ulw.SIZE size = new Ulw.SIZE(); size.cx = bmp.Width; size.cy = bmp.Height;
                Ulw.POINT src = new Ulw.POINT();
                Ulw.POINT dst = new Ulw.POINT(); dst.x = winX; dst.y = winY;
                Ulw.BLEND blend = new Ulw.BLEND();
                blend.BlendOp = 0; blend.BlendFlags = 0; blend.SourceConstantAlpha = 255; blend.AlphaFormat = 1;
                Ulw.UpdateLayeredWindow(Handle, screenDc, ref dst, ref size, memDc, ref src, 0, ref blend, 2);
            }
            finally
            {
                if (old != IntPtr.Zero) Ulw.SelectObject(memDc, old);
                if (hBmp != IntPtr.Zero) Ulw.DeleteObject(hBmp);
                Ulw.DeleteDC(memDc);
                Ulw.ReleaseDC(IntPtr.Zero, screenDc);
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }
        protected override void OnPaint(PaintEventArgs e) { }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                tick.Dispose();
                if (last != null) { last.Dispose(); last = null; }
                if (baseBmp != null) { baseBmp.Dispose(); baseBmp = null; }
                mg.Dispose(); measBmp.Dispose();
                fmtL.Dispose(); fmtC.Dispose();
                fTitle.Dispose(); fBig.Dispose(); fLong.Dispose(); fMid.Dispose(); fInfo.Dispose();
                fBody.Dispose(); fBodyB.Dispose(); fCaption.Dispose(); fTile.Dispose();
            }
            base.Dispose(disposing);
        }

        static class Ulw
        {
            [StructLayout(LayoutKind.Sequential)] public struct POINT { public int x, y; }
            [StructLayout(LayoutKind.Sequential)] public struct SIZE { public int cx, cy; }
            [StructLayout(LayoutKind.Sequential, Pack = 1)]
            public struct BLEND { public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }

            [DllImport("user32.dll", SetLastError = true)]
            public static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize,
                IntPtr hdcSrc, ref POINT pptSrc, int crKey, ref BLEND pblend, int dwFlags);
            [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr hWnd);
            [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
            [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleDC(IntPtr hDC);
            [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr hdc);
            [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);
            [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr hObject);
        }
    }

}
