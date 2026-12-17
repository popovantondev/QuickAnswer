using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace QuickAnswerDesktop
{
    static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            // координаты экрана = физические пиксели (манифест уже просит PerMonitorV2; это запасной вариант)
            try { Native.SetProcessDPIAware(); } catch { }
            // Groq (Cloudflare) требует TLS 1.2+; по умолчанию .NET 4.8 без настройки берёт старые протоколы
            try { System.Net.ServicePointManager.SecurityProtocol = (System.Net.SecurityProtocolType)(3072 | 12288); }
            catch { try { System.Net.ServicePointManager.SecurityProtocol = (System.Net.SecurityProtocolType)3072; } catch { } }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args.Length >= 2 && args[0] == "--demo") return Demo(args[1]);
            if (args.Length >= 3 && args[0] == "--selftest") return SelfTest(args);
            // проверка автозапуска на пробной папке: --autostart-test <папка>
            if (args.Length >= 2 && args[0] == "--autostart-test") { Autostart.StartupDir = args[1]; Log.Write("autostart-test: " + (Autostart.Toggle() ? "on" : "off")); return 0; }

            bool created;
            using (Mutex single = new Mutex(true, @"Local\QuickAnswerDesktop.Single", out created))
            {
                if (!created) return 0;   // уже запущена — значок в трее
                try { Application.Run(new TrayApp()); }
                catch (Exception e) { Log.Write("Аварийный выход: " + e.GetType().Name + " " + e.Message); return 1; }
                GC.KeepAlive(single);
            }
            return 0;
        }

        /// <summary>Снимки окна ответа для проверки вида (без хука и трея): QuickAnswerDesktop.exe --demo папка</summary>
        static int Demo(string dir)
        {
            Directory.CreateDirectory(dir);
            L.Lang = "ru";
            AnswerWindow w = new AnswerWindow(Native.DpiScale());
            w.SetTarget(Screen.PrimaryScreen.WorkingArea);

            Result test = new Result();
            test.Answer = "2"; test.SelectedText = "4"; test.Explanation = "2+2 равно 4, это вариант 2.";
            w.ShowAnswer(test, "Groq 1", 1.4); Shot(w, Path.Combine(dir, "demo-test.png"));

            Result multi = new Result();
            multi.Answer = "1,3"; multi.SelectedText = "Ein sehr langer deutscher Antworttext, der in mehrere Zeilen umbrechen muss und niemals abgeschnitten werden darf";
            multi.Explanation = "Оба утверждения верны по определению, остальные содержат ошибку.";
            w.ShowAnswer(multi, "ChatGPT + Haiku", 3.2); Shot(w, Path.Combine(dir, "demo-long.png"));

            Result k = new Result(); k.QuizMode = "kahoot"; k.Answer = "ЖЁЛТЫЙ, СИНИЙ";
            w.ShowAnswer(k, "Gemini 1", 0.9); Shot(w, Path.Combine(dir, "demo-kahoot.png"));

            w.ShowError("Groq 1: лимит 429. | Gemini 1: ключ неверный или доступ запрещён (403). | Мост ChatGPT не запущен. Меню трея → «Запустить мост».");
            Shot(w, Path.Combine(dir, "demo-error.png"));
            w.Dispose();
            File.WriteAllText(Path.Combine(dir, "demo-menu.txt"),
                "фон, меню не открывалось: изменилось " + MenuDiff(null) + "% пикселей\r\n" +
                "меню без скрытия (контроль): изменилось " + MenuDiff(false) + "% пикселей\r\n" +
                "меню со скрытием: изменилось " + MenuDiff(true) + "% пикселей\r\n", new System.Text.UTF8Encoding(false));
            return 0;
        }

        /// <summary>Открывает меню с подменю, снимает экран в этом месте до и после; доля изменившихся пикселей, %.</summary>
        static string MenuDiff(bool? hide)
        {
            ContextMenuStrip m = new ContextMenuStrip();
            ToolStripMenuItem sub = new ToolStripMenuItem("Модель");
            for (int i = 0; i < 6; i++) sub.DropDownItems.Add("Пункт подменю " + i);
            m.Items.Add("Ответить на выделенное"); m.Items.Add(sub); m.Items.Add("Выход");
            if (hide == true) TrayApp.HideMenuFromCapture(m);
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            Rectangle r = new Rectangle(wa.Left + 100, wa.Top + 100, 600, 400);
            using (Bitmap before = Grab(r))
            {
                if (hide != null) { m.Show(r.Location); sub.ShowDropDown(); }
                for (int i = 0; i < 5; i++) { Application.DoEvents(); Thread.Sleep(80); }
                using (Bitmap after = Grab(r))
                {
                    m.Close(); m.Dispose();
                    int changed = 0;
                    for (int y = 0; y < r.Height; y += 2)
                        for (int x = 0; x < r.Width; x += 2)
                            if (before.GetPixel(x, y).ToArgb() != after.GetPixel(x, y).ToArgb()) changed++;
                    return (changed * 100.0 / ((r.Width / 2) * (r.Height / 2))).ToString("0.0");
                }
            }
        }

        static Bitmap Grab(Rectangle r)
        {
            Bitmap b = new Bitmap(r.Width, r.Height);
            using (Graphics g = Graphics.FromImage(b)) g.CopyFromScreen(r.Location, Point.Empty, r.Size);
            return b;
        }

        /// <summary>Проверка моделей без окон: --selftest файл.txt [--image снимок.png] модель1 модель2 ...
        /// Каждой модели — контрольный вопрос (текстом или картинкой); в файл: модель | секунды | ответ или ошибка.</summary>
        static int SelfTest(string[] args)
        {
            string outFile = args[1], jpeg = "", text = "";
            int i = 2;
            if (args.Length > i + 1 && args[i] == "--image")
            {
                using (Bitmap b = new Bitmap(args[i + 1])) jpeg = ScreenCap.ToJpegDataUrl(b, 82, 1920);
                i += 2;
            }
            else text = "Welche Schicht des OSI-Modells ist für das Routing zuständig?\n1) Sicherungsschicht\n2) Vermittlungsschicht\n3) Transportschicht\n4) Anwendungsschicht";
            L.Lang = "ru";
            Settings baseCfg = Settings.Load();
            Providers.EnsureBridge(baseCfg, 20000);
            using (StreamWriter w = new StreamWriter(outFile, false, new System.Text.UTF8Encoding(false)))
            {
                for (; i < args.Length; i++)
                {
                    Settings cfg = Settings.Load(); cfg.Provider = args[i]; cfg.FastMode = false;
                    System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
                    string line;
                    try
                    {
                        using (CancellationTokenSource cts = new CancellationTokenSource(180000))
                        {
                            Outcome o = Providers.Solve(cfg, "test", jpeg.Length > 0 ? "JPEG ЭКРАНА" : "ТЕКСТ", text, jpeg.Length > 0 ? jpeg : null, cts.Token).GetAwaiter().GetResult();
                            line = o.Label + " | ответ: " + o.Answer.Answer + " | " + o.Answer.Explanation;
                        }
                    }
                    catch (Exception e) { line = "ОШИБКА: " + Providers.Short(e.Message); }
                    w.WriteLine(args[i] + " | " + sw.Elapsed.TotalSeconds.ToString("0.0") + " с | " + line);
                    w.Flush();
                }
            }
            return 0;
        }

        static void Shot(AnswerWindow w, string path)
        {
            Application.DoEvents();
            Thread.Sleep(150);
            Application.DoEvents();
            using (Bitmap b = w.Snapshot()) b.Save(path, System.Drawing.Imaging.ImageFormat.Png);
            // проверка невидимости: настоящий снимок экрана в месте окна — окна там быть не должно
            Rectangle r = w.Bounds;
            if (r.Width > 0 && r.Height > 0)
                using (Bitmap s = new Bitmap(r.Width, r.Height))
                {
                    using (Graphics g = Graphics.FromImage(s)) g.CopyFromScreen(r.Location, Point.Empty, r.Size);
                    s.Save(Path.ChangeExtension(path, ".screen.png"), System.Drawing.Imaging.ImageFormat.Png);
                }
        }
    }
}
