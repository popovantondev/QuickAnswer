// Quick Answer Desktop — настройки (ключи под DPAPI), импорт ключей из расширения, строки интерфейса.
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace QuickAnswerDesktop
{
    class Settings
    {
        public string Language = "ru";      // ru / de / en
        public string Mode = "auto";        // auto / test  (Kahoot определяется в АВТО сам)
        public string Provider = "auto";    // auto (каскад) / groq / gemini / codex (ChatGPT) / haiku
        public bool FastMode = false;
        public bool HideTray = true;        // по умолчанию без значка в трее: меню по Ctrl+Shift+0
        public int Quality = 82;
        public string Reasoning = "balanced";
        public string[] Groq = new string[] { "", "", "" };
        public string[] Gemini = new string[] { "", "", "" };
        public string BridgeDir = DefaultBridgeDir();

        // The bridge ships with the extension (edge-quick-answer\companion). Look for it next to the program;
        // a different place can be set in settings.json -> bridgeDir.
        static string DefaultBridgeDir()
        {
            string b = AppDomain.CurrentDomain.BaseDirectory;
            string[] cand = new string[] {
                Path.Combine(b, "companion"),
                Path.Combine(b, @"edge-quick-answer\companion"),
                Path.Combine(b, @"..\edge-quick-answer\companion"),
                Path.Combine(b, @"..\..\edge-quick-answer\companion") };
            foreach (string c in cand)
                if (File.Exists(Path.Combine(c, "START_LUNA_HIDDEN.vbs"))) return Path.GetFullPath(c);
            return "";
        }

        public static string Dir
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "QuickAnswerDesktop"); }
        }
        static string FilePath { get { return Path.Combine(Dir, "settings.json"); } }
        public static bool Exists() { return File.Exists(FilePath); }

        public bool HasAnyKey()
        {
            foreach (string k in Groq) if (!string.IsNullOrWhiteSpace(k)) return true;
            foreach (string k in Gemini) if (!string.IsNullOrWhiteSpace(k)) return true;
            return false;
        }

        static string Seal(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            byte[] b = ProtectedData.Protect(Encoding.UTF8.GetBytes(s.Trim()), null, DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(b);
        }
        static string Unseal(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            try { return Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(s), null, DataProtectionScope.CurrentUser)); }
            catch { return ""; }
        }

        public static Settings Load()
        {
            Settings s = new Settings();
            try
            {
                if (!File.Exists(FilePath)) return s;
                IDictionary<string, object> d = Json.Parse(File.ReadAllText(FilePath, Encoding.UTF8)) as IDictionary<string, object>;
                if (d == null) return s;
                s.Language = Pick(Json.Str(d, "language"), new string[] { "ru", "de", "en" }, "ru");
                s.Mode = Pick(Json.Str(d, "mode"), new string[] { "auto", "test" }, "auto");
                s.Provider = Pick(Json.Str(d, "provider"), new string[] { "auto", "groq", "gemini", "codex", "haiku", "codexpro", "codexsol", "codexterra", "sonnet", "opus", "localqwen" }, "auto");
                s.Reasoning = Pick(Json.Str(d, "reasoning"), new string[] { "fast", "balanced", "deep" }, "balanced");
                s.FastMode = Json.Bool(d, "fastMode");
                if (d.ContainsKey("hideTray")) s.HideTray = Json.Bool(d, "hideTray");   // нет ключа — по умолчанию без значка
                int q; if (int.TryParse(Json.Str(d, "quality"), out q)) s.Quality = Math.Max(55, Math.Min(95, q));
                string bd = Json.Str(d, "bridgeDir"); if (!string.IsNullOrEmpty(bd)) s.BridgeDir = bd;
                for (int i = 0; i < 3; i++)
                {
                    s.Groq[i] = Unseal(Json.Str(d, "groq" + (i + 1)));
                    s.Gemini[i] = Unseal(Json.Str(d, "gemini" + (i + 1)));
                }
            }
            catch (Exception e) { Log.Write("Настройки не прочитаны: " + e.GetType().Name); }
            return s;
        }

        static string Pick(string v, string[] allowed, string def)
        {
            return Array.IndexOf(allowed, v) >= 0 ? v : def;
        }

        public void Save()
        {
            Directory.CreateDirectory(Dir);
            Dictionary<string, object> d = new Dictionary<string, object>();
            d["language"] = Language; d["mode"] = Mode; d["provider"] = Provider; d["reasoning"] = Reasoning;
            d["fastMode"] = FastMode; d["hideTray"] = HideTray; d["quality"] = Quality; d["bridgeDir"] = BridgeDir;
            for (int i = 0; i < 3; i++) { d["groq" + (i + 1)] = Seal(Groq[i]); d["gemini" + (i + 1)] = Seal(Gemini[i]); }
            string tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, Json.Dump(d), new UTF8Encoding(false));
            if (File.Exists(FilePath)) File.Delete(FilePath);
            File.Move(tmp, FilePath);
        }
    }

    /// <summary>
    /// Достаёт ключи Groq/Gemini из хранилища расширения Quick Answer (LevelDB .log):
    /// только чтение, с общим доступом. Ничего не печатает.
    /// </summary>
    static class BrowserImport
    {
        public const string ExtensionId = "mmphbfmcdieecbdnbjkibaofemlmglge";

        public class Imported
        {
            public string Browser = "";
            public string[] Groq = new string[3] { "", "", "" };
            public string[] Gemini = new string[3] { "", "", "" };
            public string Language = "", Mode = "";
            public bool HasFast, Fast;
            public int KeyCount
            {
                get
                {
                    int n = 0;
                    foreach (string k in Groq) if (k.Length > 0) n++;
                    foreach (string k in Gemini) if (k.Length > 0) n++;
                    return n;
                }
            }
        }

        static IEnumerable<KeyValuePair<string, string>> StoreDirs()
        {
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string[][] roots = new string[][] {
                new string[] { "Edge", Path.Combine(local, @"Microsoft\Edge\User Data") },
                new string[] { "Chrome", Path.Combine(local, @"Google\Chrome\User Data") } };
            foreach (string[] r in roots)
            {
                if (!Directory.Exists(r[1])) continue;
                List<string> profiles = new List<string>();
                profiles.Add(Path.Combine(r[1], "Default"));
                try { foreach (string p in Directory.GetDirectories(r[1], "Profile *")) profiles.Add(p); } catch { }
                foreach (string p in profiles)
                {
                    string d = Path.Combine(p, @"Local Extension Settings\" + ExtensionId);
                    if (Directory.Exists(d)) yield return new KeyValuePair<string, string>(r[0], d);
                }
            }
        }

        public static Imported Read()
        {
            Imported best = null;
            foreach (KeyValuePair<string, string> store in StoreDirs())
            {
                try
                {
                    Dictionary<string, string> kv = new Dictionary<string, string>();
                    string[] logs = Directory.GetFiles(store.Value, "*.log");
                    Array.Sort(logs, StringComparer.OrdinalIgnoreCase);
                    foreach (string f in logs)
                    {
                        if (Path.GetFileName(f).Equals("LOG", StringComparison.OrdinalIgnoreCase)) continue;
                        byte[] data = ReadShared(f);
                        ParseLog(data, kv);
                    }
                    Imported im = new Imported();
                    im.Browser = store.Key;
                    string[] gk = new string[] { "groqKey", "groqKey2", "groqKey3" };
                    string[] ak = new string[] { "apiKey", "apiKey2", "apiKey3" };
                    for (int i = 0; i < 3; i++)
                    {
                        im.Groq[i] = Clean(kv, gk[i]);
                        im.Gemini[i] = Clean(kv, ak[i]);
                    }
                    im.Language = Clean(kv, "language");
                    im.Mode = Clean(kv, "mode");
                    string fm; if (kv.TryGetValue("fastMode", out fm)) { im.HasFast = true; im.Fast = fm.Trim() == "true"; }
                    Log.Write("Импорт: " + store.Key + ", ключей найдено " + im.KeyCount);
                    if (best == null || im.KeyCount > best.KeyCount) best = im;
                }
                catch (Exception e) { Log.Write("Импорт из " + store.Key + " не удался: " + e.GetType().Name); }
            }
            return best;
        }

        static string Clean(Dictionary<string, string> kv, string key)
        {
            string raw;
            if (!kv.TryGetValue(key, out raw)) return "";
            try
            {
                object o = Json.Parse(raw);
                string s = o as string;
                return s == null ? "" : s.Trim();
            }
            catch { return ""; }
        }

        static byte[] ReadShared(string path)
        {
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (MemoryStream ms = new MemoryStream())
            {
                fs.CopyTo(ms);
                return ms.ToArray();
            }
        }

        // Формат журнала LevelDB: блоки по 32 КБ, записи [crc(4) len(2) type(1)] + данные;
        // запись = WriteBatch: seq(8) count(4) затем операции (1=put, 0=delete).
        static void ParseLog(byte[] data, Dictionary<string, string> kv)
        {
            const int BLOCK = 32768;
            List<byte[]> recs = new List<byte[]>();
            MemoryStream cur = new MemoryStream();
            int pos = 0;
            while (pos + 7 <= data.Length)
            {
                int boff = pos % BLOCK;
                if (BLOCK - boff < 7) { pos += BLOCK - boff; continue; }
                int len = data[pos + 4] | (data[pos + 5] << 8);
                int typ = data[pos + 6];
                if (pos + 7 + len > data.Length) break;
                byte[] frag = new byte[len];
                Array.Copy(data, pos + 7, frag, 0, len);
                pos += 7 + len;
                if (typ == 0 && len == 0) continue;
                if (typ == 1) recs.Add(frag);
                else if (typ == 2) { cur = new MemoryStream(); cur.Write(frag, 0, frag.Length); }
                else if (typ == 3) cur.Write(frag, 0, frag.Length);
                else if (typ == 4) { cur.Write(frag, 0, frag.Length); recs.Add(cur.ToArray()); cur = new MemoryStream(); }
            }
            foreach (byte[] rec in recs)
            {
                try
                {
                    if (rec.Length < 12) continue;
                    uint count = BitConverter.ToUInt32(rec, 8);
                    int i = 12;
                    for (uint n = 0; n < count && i < rec.Length; n++)
                    {
                        int op = rec[i++];
                        int kl = (int)Varint(rec, ref i);
                        string key = Encoding.UTF8.GetString(rec, i, kl); i += kl;
                        if (op == 1)
                        {
                            int vl = (int)Varint(rec, ref i);
                            string val = Encoding.UTF8.GetString(rec, i, vl); i += vl;
                            kv[key] = val;
                        }
                        else kv.Remove(key);
                    }
                }
                catch { }
            }
        }

        static ulong Varint(byte[] b, ref int i)
        {
            ulong r = 0; int s = 0;
            while (true)
            {
                byte c = b[i++];
                r |= (ulong)(c & 0x7f) << s; s += 7;
                if ((c & 0x80) == 0) return r;
            }
        }
    }

    /// <summary>Строки интерфейса (ru / de / en).</summary>
    static class L
    {
        public static string Lang = "ru";
        static readonly Dictionary<string, string[]> T = new Dictionary<string, string[]>();
        static void A(string k, string ru, string de, string en) { T[k] = new string[] { ru, de, en }; }
        static L()
        {
            A("m1", "Весь текст окна", "Gesamter Fenstertext", "All window text");
            A("m2", "Весь экран", "Ganzer Bildschirm", "Whole screen");
            A("m3", "Выделенный текст", "Markierter Text", "Selected text");
            A("m4", "Обвести область", "Bereich markieren", "Select region");
            A("fast", "Быстрый режим (все 4 сразу)", "Schnellmodus (alle 4 gleichzeitig)", "Fast mode (all 4 at once)");
            A("mode", "Режим", "Modus", "Mode");
            A("mode_auto", "АВТО", "AUTO", "AUTO");
            A("mode_test", "Тест", "Test", "Test");
            A("model", "Модель", "Modell", "Model");
            A("prov_auto", "Авто (Groq → Gemini → ChatGPT → Haiku → умные → локальная)", "Auto (Groq → Gemini → ChatGPT → Haiku → schlaue)", "Auto (Groq → Gemini → ChatGPT → Haiku → smart)");
            A("prov_codexpro", "ChatGPT умный (gpt-6.3-astra, дольше)", "ChatGPT schlau (gpt-6.3-astra, langsamer)", "ChatGPT smart (gpt-6.3-astra, slower)");
            A("prov_codexsol", "GPT Sol (gpt-6.2-sol, дольше)", "GPT Sol (gpt-6.2-sol, langsamer)", "GPT Sol (gpt-6.2-sol, slower)");
            A("prov_codexterra", "GPT Terra (gpt-6.1-terra, дольше)", "GPT Terra (gpt-6.1-terra, langsamer)", "GPT Terra (gpt-6.1-terra, slower)");
            A("prov_localqwen", "Qwen3-VL локально (без интернета, легче)", "Qwen3-VL lokal (offline, leichter)", "Qwen3-VL local (offline, lighter)");
            A("prov_sonnet", "Claude Sonnet (дольше)", "Claude Sonnet (langsamer)", "Claude Sonnet (slower)");
            A("prov_opus", "Claude Opus (самый умный, дольше)", "Claude Opus (am klügsten, langsamer)", "Claude Opus (smartest, slower)");
            A("err_noprov", "Для выбранной модели нет ключа или моста. Выбери «Авто» или добавь ключ в «Настройках».",
                "Für das gewählte Modell fehlt Schlüssel oder Bridge. Wähle «Auto» oder füge einen Schlüssel hinzu.",
                "The chosen model has no key or bridge. Pick Auto or add a key in Settings.");
            A("bridge_started", "Мост ChatGPT/Haiku запущен вместе с программой.", "Bridge wurde mit dem Programm gestartet.", "The ChatGPT/Haiku bridge was started with the program.");
            A("autostart_on", "Автозапуск включён. Отдельный автозапуск моста убран (в Корзину) — мост запускает эта программа.",
                "Autostart aktiv. Der separate Bridge-Autostart wurde entfernt (Papierkorb) – das Programm startet die Bridge.",
                "Autostart on. The separate bridge autostart was removed (Recycle Bin) — this program starts the bridge.");
            A("lang", "Язык", "Sprache", "Language");
            A("settings", "Настройки…", "Einstellungen…", "Settings…");
            A("autostart", "Автозапуск", "Autostart", "Start with Windows");
            A("exit", "Выход", "Beenden", "Exit");
            A("loading", "Анализирую…", "Analysiere…", "Analyzing…");
            A("reading", "Читаю текст окна…", "Lese Fenstertext…", "Reading window text…");
            A("busy", "Уже обрабатываю вопрос…", "Frage wird bereits bearbeitet…", "Already working on a question…");
            A("err_notext", "Не удалось прочитать текст окна. Нажми Ctrl+Shift+2 (весь экран) или Ctrl+Shift+4 (область).",
                "Fenstertext konnte nicht gelesen werden. Drücke Strg+Umschalt+2 (ganzer Bildschirm) oder Strg+Umschalt+4 (Bereich).",
                "Could not read the window text. Press Ctrl+Shift+2 (whole screen) or Ctrl+Shift+4 (region).");
            A("err_nosel", "Ничего не выделено. Выдели текст и нажми Ctrl+Shift+3.",
                "Nichts markiert. Text markieren und Strg+Umschalt+3 drücken.",
                "Nothing selected. Select some text and press Ctrl+Shift+3.");
            A("err_cancel", "Выделение отменено.", "Auswahl abgebrochen.", "Selection cancelled.");
            A("err_small", "Выделенная область слишком мала.", "Der gewählte Bereich ist zu klein.", "The selected area is too small.");
            A("err_nokeys", "Нет ключей. Открой «Настройки» (значок в трее) → «Взять из браузера».",
                "Keine Schlüssel. Öffne «Einstellungen» (Tray-Symbol) → «Aus Browser holen».",
                "No keys. Open Settings (tray icon) → «Import from browser».");
            A("err_timeout", "Истекло время ожидания. Попробуй ещё раз, текст (Ctrl+Shift+1/3) или другую модель.",
                "Zeitüberschreitung. Versuche es erneut.", "Timed out. Try again.");
            A("seconds", "с", "s", "s");
            A("started", "Quick Answer запущен: Ctrl+Shift+1…4. Меню — значок в трее.",
                "Quick Answer läuft: Strg+Umschalt+1…4. Menü: Tray-Symbol.",
                "Quick Answer is running: Ctrl+Shift+1…4. Menu: tray icon.");
            A("started_hidden", "Quick Answer запущен без значка: Ctrl+Shift+1…4. Меню — Ctrl+Shift+0.",
                "Quick Answer läuft ohne Symbol: Strg+Umschalt+1…4. Menü: Strg+Umschalt+0.",
                "Quick Answer is running without icon: Ctrl+Shift+1…4. Menu: Ctrl+Shift+0.");
            A("hide_tray", "Без значка в трее (меню — Ctrl+Shift+0)", "Ohne Tray-Symbol (Menü: Strg+Umschalt+0)", "No tray icon (menu: Ctrl+Shift+0)");
            A("tray_hidden", "Значок убран. Меню теперь — Ctrl+Shift+0.", "Symbol ausgeblendet. Menü jetzt: Strg+Umschalt+0.", "Icon hidden. Menu is now Ctrl+Shift+0.");
            A("imported", "Ключи взяты из браузера: ", "Schlüssel aus dem Browser übernommen: ", "Keys imported from the browser: ");
            A("nokeys_start", "Ключей нет — открой «Настройки» (значок в трее).", "Keine Schlüssel – öffne «Einstellungen» (Tray-Symbol).", "No keys — open Settings (tray icon).");
            // настройки
            A("s_title", "Quick Answer — настройки", "Quick Answer – Einstellungen", "Quick Answer — settings");
            A("s_groq", "Ключ Groq", "Groq-Schlüssel", "Groq key");
            A("s_gemini", "Ключ Gemini", "Gemini-Schlüssel", "Gemini key");
            A("s_import", "Взять из браузера", "Aus Browser holen", "Import from browser");
            A("s_save", "Сохранить", "Speichern", "Save");
            A("s_cancel", "Отмена", "Abbrechen", "Cancel");
            A("s_note", "Ключи хранятся только на этом ПК, зашифрованы Windows (DPAPI), и нигде не показываются.",
                "Schlüssel bleiben nur auf diesem PC, durch Windows (DPAPI) verschlüsselt.",
                "Keys stay on this PC only, encrypted by Windows (DPAPI).");
            A("s_bridge_ok", "Мост ChatGPT/Haiku: код найден.", "Bridge: Code gefunden.", "Bridge: pairing code found.");
            A("s_bridge_no", "Мост ChatGPT/Haiku: кода нет (запусти расширение/мост хотя бы раз).", "Bridge: kein Code (Bridge einmal starten).", "Bridge: no pairing code (start the bridge once).");
            A("s_imp_ok", "Из браузера взято ключей: ", "Aus dem Browser übernommen: ", "Imported keys: ");
            A("s_imp_no", "В хранилище расширения ключи не найдены.", "Keine Schlüssel im Speicher der Erweiterung gefunden.", "No keys found in the extension storage.");
        }
        public static string G(string key)
        {
            string[] v;
            if (!T.TryGetValue(key, out v)) return key;
            int i = Lang == "de" ? 1 : Lang == "en" ? 2 : 0;
            return v[i];
        }
    }
}
