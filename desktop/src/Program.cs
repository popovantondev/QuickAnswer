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
            return 0;
        }

        static void Shot(AnswerWindow w, string path)
        {
            Application.DoEvents();
            Thread.Sleep(150);
            Application.DoEvents();
            using (Bitmap b = w.Snapshot()) b.Save(path, System.Drawing.Imaging.ImageFormat.Png);
        }
    }
}
