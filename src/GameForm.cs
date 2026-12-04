using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace CodeSnake {
    // Logica do jogo, teclado, economia e estado. O desenho fica em GameForm.Draw.cs.
    public sealed partial class GameForm : Form {
        const int Cell = 16, Header = 35, Footer = 18, Pad = 8, PreviewLen = 16;
        enum Page { Menu, Skins, Tips, Settings, Lang, Game }

        // ---------- economia (bits) ----------
        const double BitsPerSecond = 10.0;  // ganho por segundo com a cobra na velocidade inicial, na janela padrao
        const double RefCells = 425.0;      // celulas da janela padrao (25 x 17 = 430 x 350)
        const double EatBits = 30.0;        // bonus por comida, na velocidade inicial (multiplicado pela velocidade)

        readonly Color Bg = Color.FromArgb(0, 0, 0), PanelBg = Color.FromArgb(7, 11, 9), Dim = Color.FromArgb(100, 131, 121),
                       Bright = Color.FromArgb(129, 255, 172), FoodColor = Color.FromArgb(255, 188, 95), ErrorColor = Color.FromArgb(255, 105, 105);
        readonly Font mono = new Font("Consolas", 11, FontStyle.Regular, GraphicsUnit.Pixel);
        readonly Font glyph = new Font("Consolas", 15, FontStyle.Bold, GraphicsUnit.Pixel);
        readonly Font large = new Font("Consolas", 18, FontStyle.Bold, GraphicsUnit.Pixel);
        readonly Timer timer = new Timer();
        readonly Random rng = new Random();
        readonly List<Point> snake = new List<Point>();
        readonly List<char> letters = new List<char>();   // letters[i] = caractere escrito no segmento snake[i]
        readonly List<Skin> skins;
        readonly HashSet<string> owned = new HashSet<string>();   // skins compradas (as gratuitas sao sempre liberadas)
        readonly Typer[] previewTypers;                    // digitacao animada no menu / tela de skins
        readonly List<char>[] previewBufs;
        readonly string dataDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CodeSnake");
        readonly string saveFile;
        string savedSkin = "";
        Typer typer;
        string toast = "";
        DateTime toastUntil = DateTime.MinValue;
        int cols, rows, gx, gy, score, menuIdx, skinSel, skinCur, skinScroll, animTick, setIdx, langSel;
        bool langChosen, langFirst;   // langChosen: ja escolheu um idioma (gravado no save); langFirst: tela de idioma da primeira abertura
        double bits;      // banco: total de bits guardado
        double runBits;   // bits ganhos na partida atual
        double bestRun;   // maior partida (em bits)
        Page page = Page.Menu;
        Point dir = new Point(1, 0), next = new Point(1, 0), food;
        bool ready = true, paused = true, dead = false, crowded = false, won = false, turnQueued = false, hasFood = false;

        Skin Cur { get { return skins[skinCur]; } }

        public GameForm() {
            string skinDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "skins");
            skins = Skin.LoadAll(skinDir);
            previewTypers = new Typer[skins.Count];
            previewBufs = new List<char>[skins.Count];
            for (int i = 0; i < skins.Count; i++) {
                previewTypers[i] = new Typer(skins[i], false);
                previewBufs[i] = new List<char>();
                for (int k = 0; k < PreviewLen; k++) previewBufs[i].Add(previewTypers[i].Next());
            }
            saveFile = Path.Combine(dataDir, "save.txt");

            Text = "CodeSnake // terminal"; BackColor = Bg; ForeColor = Bright; StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(430, 350); MinimumSize = new Size(300, 260); TopMost = true; KeyPreview = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            LoadSave();
            for (int i = 0; i < skins.Count; i++) if (skins[i].Name == savedSkin && IsOwned(i)) skinCur = i;
            skinSel = skinCur;
            if (langChosen) langSel = Loc.Lang; else { page = Page.Lang; langFirst = true; langSel = 0; }

            timer.Interval = 120; timer.Tick += delegate { Step(); }; timer.Start();
            Resize += delegate { ResizeField(); };
            Deactivate += delegate { if (page == Page.Game && !ready && !dead && !won) { paused = true; SaveAll(); Invalidate(); } };
            FormClosing += delegate { SaveAll(); };
            ResizeField(); Reset(); timer.Interval = 120;
            if (!Directory.Exists(skinDir)) ShowToast(Loc.ToastNoSkinsDir());
        }

        // ---------- banco, skins e salvamento ----------
        bool IsOwned(int i) { return skins[i].Price <= 0 || owned.Contains(skins[i].Name); }
        void ShowToast(string t) { toast = t; toastUntil = DateTime.Now.AddSeconds(3.5); Invalidate(); }

        void Earn(double amount) {
            if (amount <= 0) return;
            bits += amount;
            runBits += amount;
            if (runBits > bestRun) bestRun = runBits;
        }

        // Velocidade relativa: 1.0 na velocidade inicial (165 ms por passo), ate ~3.7 na mais rapida.
        double SpeedMul() { return (1000.0 / timer.Interval) / 6.0; }
        // Tela menor = mais bits por tempo. Janela padrao = 1.0; limitado entre 0.25 e 3.0.
        double ScreenMul() { return Math.Max(0.25, Math.Min(3.0, RefCells / (cols * rows))); }
        // Bits por segundo agora.
        double EarnRate() { return BitsPerSecond * SpeedMul() * ScreenMul(); }

        void BuyOrEquip(int i) {
            Skin s = skins[i];
            if (!IsOwned(i)) {
                if (bits < s.Price) { ShowToast(Loc.ToastMissing(Money.Format(s.Price - bits), s.Name)); return; }
                bits -= s.Price;
                owned.Add(s.Name);
                skinCur = i;
                SaveAll();
                ShowToast(Loc.ToastBought(s.Name));
                return;
            }
            skinCur = i;
            SaveAll();
            ShowToast(Loc.ToastActive(s.Name));
        }

        void LoadSave() {
            try {
                if (!File.Exists(saveFile)) return;
                foreach (string raw in File.ReadAllLines(saveFile, Encoding.UTF8)) {
                    int eq = raw.IndexOf('='); if (eq <= 0) continue;
                    string k = raw.Substring(0, eq).Trim(), v = raw.Substring(eq + 1).Trim();
                    double d;
                    switch (k) {
                        case "bits": if (Double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out d)) bits = Math.Max(0, d); break;
                        case "best": if (Double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out d)) bestRun = Math.Max(0, d); break;
                        case "skin": savedSkin = v; break;
                        case "lang": { int li = Loc.FromCode(v); if (li >= 0) { Loc.Lang = li; langChosen = true; } break; }
                        case "owned":
                            foreach (string n in v.Split(',')) if (n.Trim().Length > 0) owned.Add(n.Trim().ToUpperInvariant());
                            break;
                    }
                }
            } catch { }
        }

        void SaveAll() {
            try {
                Directory.CreateDirectory(dataDir);
                List<string> ownedNames = new List<string>(owned);
                ownedNames.Sort(StringComparer.Ordinal);
                StringBuilder sb = new StringBuilder();
                sb.Append("bits=").Append(((long)Math.Floor(bits)).ToString(CultureInfo.InvariantCulture)).Append('\n');
                sb.Append("best=").Append(((long)Math.Floor(bestRun)).ToString(CultureInfo.InvariantCulture)).Append('\n');
                sb.Append("skin=").Append(Cur.Name).Append('\n');
                if (langChosen) sb.Append("lang=").Append(Loc.Codes[Loc.Lang]).Append('\n');
                sb.Append("owned=").Append(String.Join(",", ownedNames)).Append('\n');
                File.WriteAllText(saveFile, sb.ToString(), Encoding.UTF8);
            } catch { }
        }

        // ---------- jogo ----------
        void SetPage(Page p) {
            page = p;
            if (p != Page.Game) timer.Interval = 120;
            if (p == Page.Menu) SaveAll();
            Invalidate();
        }

        void AnimatePreviews() {
            if (++animTick % 2 != 0) return;   // ~ 8 letras por segundo
            for (int i = 0; i < skins.Count; i++) { previewBufs[i].RemoveAt(0); previewBufs[i].Add(previewTypers[i].Next()); }
            Invalidate();
        }

        static int Mod(int n, int m) { return ((n % m) + m) % m; }
        Point Wrap(Point p) { return new Point(Mod(p.X, cols), Mod(p.Y, rows)); }
        bool Occupied(Point p) { foreach (Point q in snake) if (Wrap(q) == p) return true; return false; }
        bool Overlap() { var set = new HashSet<Point>(); foreach (Point q in snake) if (!set.Add(Wrap(q))) return true; return false; }

        void ResizeField() {
            int oldC = cols, oldR = rows;
            cols = Math.Max(1, (ClientSize.Width - 2 * Pad) / Cell); rows = Math.Max(1, (ClientSize.Height - Header - Footer - 2 * Pad) / Cell);
            gx = (ClientSize.Width - cols * Cell) / 2; gy = Header + (ClientSize.Height - Header - Footer - rows * Cell) / 2;
            if (snake.Count > 0 && (oldC != cols || oldR != rows)) {
                if (oldC > 0 && oldR > 0) {
                    Point h = snake[0]; int dx = Math.Min(Mod(h.X, oldC), cols - 1) - h.X, dy = Math.Min(Mod(h.Y, oldR), rows - 1) - h.Y;
                    for (int i = 0; i < snake.Count; i++) snake[i] = new Point(snake[i].X + dx, snake[i].Y + dy);
                }
                crowded = Overlap(); if (crowded) paused = true;
                if (hasFood) food = Wrap(food);
                if (!crowded && (!hasFood || Occupied(food)) && !dead && !won) Spawn();
            }
            Invalidate();
        }

        void Reset() {
            snake.Clear(); letters.Clear(); typer = new Typer(Cur, true);
            int x = cols / 2, y = rows / 2;
            for (int i = 0; i < 4; i++) { snake.Add(new Point(x - i, y)); letters.Add(' '); }
            for (int i = snake.Count - 1; i >= 1; i--) letters[i] = typer.Next();   // rabo = primeira letra
            dir = next = new Point(1, 0); score = 0; runBits = 0; ready = true; paused = true; dead = false; won = false; crowded = false; turnQueued = false; hasFood = false;
            timer.Interval = 165; Spawn(); Invalidate();
        }

        void Spawn() {
            var used = new HashSet<Point>(); foreach (Point q in snake) used.Add(Wrap(q));
            int free = cols * rows - used.Count; if (free <= 0) { hasFood = false; won = true; paused = true; return; }
            int pick = rng.Next(free);
            for (int y = 0; y < rows; y++) for (int x = 0; x < cols; x++) { Point p = new Point(x, y); if (!used.Contains(p) && pick-- == 0) { food = p; hasFood = true; return; } }
        }

        void Step() {
            if (toastUntil != DateTime.MinValue && DateTime.Now >= toastUntil) { toastUntil = DateTime.MinValue; Invalidate(); }
            if (page != Page.Game) { AnimatePreviews(); return; }
            if (paused || dead || ready || crowded || won || WindowState == FormWindowState.Minimized) return;
            dir = next; turnQueued = false;
            Point p = new Point(snake[0].X + dir.X, snake[0].Y + dir.Y); Point w = Wrap(p);
            bool eat = hasFood && w == food; int limit = snake.Count - (eat ? 0 : 1);
            for (int i = 0; i < limit; i++) if (Wrap(snake[i]) == w) { dead = true; paused = true; SaveAll(); Invalidate(); return; }

            // A cabeca avanca e o "pescoco" recebe a proxima letra do codigo: a cobra digita enquanto anda.
            snake.Insert(0, p);
            letters.Insert(0, ' ');
            letters[1] = typer.Next();

            // Ganho por tempo: depende da velocidade e do tamanho da tela.
            Earn(EarnRate() * timer.Interval / 1000.0);

            if (eat) {
                score++;
                Earn(Math.Round(EatBits * SpeedMul()));   // bonus por comida
                timer.Interval = Math.Max(45, 165 - 5 * score); Spawn();
            } else {
                snake.RemoveAt(snake.Count - 1);
                letters.RemoveAt(letters.Count - 1);
            }
            if (Math.Abs(p.X) > 10000 || Math.Abs(p.Y) > 10000) {
                int dx = p.X - Mod(p.X, cols), dy = p.Y - Mod(p.Y, rows);
                for (int i = 0; i < snake.Count; i++) snake[i] = new Point(snake[i].X - dx, snake[i].Y - dy);
            }
            Invalidate();
        }

        void ChooseLang() {
            Loc.Lang = langSel; langChosen = true; SaveAll();
            if (langFirst) { langFirst = false; SetPage(Page.Menu); }
            else SetPage(Page.Settings);
        }

        // ---------- teclado ----------
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
            Keys k = keyData & Keys.KeyCode;
            if (k == Keys.F2) { TopMost = !TopMost; Invalidate(); return true; }
            int vy = 0; if (k == Keys.Up || k == Keys.W) vy = -1; else if (k == Keys.Down || k == Keys.S) vy = 1;
            bool ok = (k == Keys.Enter || k == Keys.Space);

            if (page == Page.Menu) {
                if (vy != 0) { menuIdx = Mod(menuIdx + vy, Loc.MenuItems().Length); Invalidate(); return true; }
                if (ok) {
                    if (menuIdx == 0) { Reset(); page = Page.Game; Invalidate(); }
                    else if (menuIdx == 1) { skinSel = skinCur; SetPage(Page.Skins); }
                    else if (menuIdx == 2) SetPage(Page.Tips);
                    else { setIdx = 0; SetPage(Page.Settings); }
                    return true;
                }
                return base.ProcessCmdKey(ref msg, keyData);
            }
            if (page == Page.Skins) {
                if (vy != 0) { skinSel = Mod(skinSel + vy, skins.Count); Invalidate(); return true; }
                if (ok) { BuyOrEquip(skinSel); Invalidate(); return true; }
                if (k == Keys.Escape || k == Keys.M || k == Keys.Left || k == Keys.Back) { SetPage(Page.Menu); return true; }
                return base.ProcessCmdKey(ref msg, keyData);
            }
            if (page == Page.Tips) {
                if (ok || k == Keys.Escape || k == Keys.M || k == Keys.Left || k == Keys.Back) { SetPage(Page.Menu); return true; }
                return base.ProcessCmdKey(ref msg, keyData);
            }

            if (page == Page.Settings) {
                if (vy != 0) { setIdx = Mod(setIdx + vy, 2); Invalidate(); return true; }
                if (ok) {
                    if (setIdx == 0) { langSel = Loc.Lang; SetPage(Page.Lang); }
                    else SetPage(Page.Menu);
                    return true;
                }
                if (k == Keys.Escape || k == Keys.M || k == Keys.Left || k == Keys.Back) { SetPage(Page.Menu); return true; }
                return base.ProcessCmdKey(ref msg, keyData);
            }
            if (page == Page.Lang) {
                if (vy != 0) { langSel = Mod(langSel + vy, Loc.Names.Length); Invalidate(); return true; }
                int num = (k >= Keys.D1 && k <= Keys.D3) ? k - Keys.D1 : (k >= Keys.NumPad1 && k <= Keys.NumPad3) ? k - Keys.NumPad1 : -1;
                if (num >= 0) { langSel = num; ChooseLang(); return true; }
                if (ok) { ChooseLang(); return true; }
                if (!langFirst && (k == Keys.Escape || k == Keys.M || k == Keys.Left || k == Keys.Back)) { SetPage(Page.Settings); return true; }
                return base.ProcessCmdKey(ref msg, keyData);
            }

            // Page.Game
            if (k == Keys.R) { Reset(); return true; }
            if (k == Keys.M) {
                if (paused || dead || won || ready || crowded) SetPage(Page.Menu);   // nao deixa sair sem querer no meio da jogada
                return true;
            }
            if (ok) {
                if (dead || won) Reset();
                else if (!crowded) {
                    if (ready) { ready = false; paused = false; }
                    else { paused = !paused; if (paused) SaveAll(); }
                }
                Invalidate(); return true;
            }
            if (k == Keys.Escape || k == Keys.P) { if (!ready && !dead && !won) { paused = true; SaveAll(); } Invalidate(); return true; }
            Point d = Point.Empty;
            switch (k) {
                case Keys.Up: case Keys.W: d = new Point(0, -1); break;
                case Keys.Down: case Keys.S: d = new Point(0, 1); break;
                case Keys.Left: case Keys.A: d = new Point(-1, 0); break;
                case Keys.Right: case Keys.D: d = new Point(1, 0); break;
            }
            if (d != Point.Empty) {
                if (!dead && !won && !crowded) {
                    if (!turnQueued && (d.X != -dir.X || d.Y != -dir.Y)) { next = d; turnQueued = true; }
                    ready = false; paused = false; Invalidate();
                }
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ---------- aparencia da janela ----------
        [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        // Barra de titulo escura, independente do tema do Windows (Windows 10 1809+ e 11).
        protected override void OnHandleCreated(EventArgs e) {
            base.OnHandleCreated(e);
            try {
                int on = 1;
                if (DwmSetWindowAttribute(Handle, 20, ref on, 4) != 0)   // atributo 20 (builds novas)
                    DwmSetWindowAttribute(Handle, 19, ref on, 4);        // atributo 19 (builds antigas)
            } catch { }
        }

        protected override void Dispose(bool disposing) {
            if (disposing) { timer.Dispose(); mono.Dispose(); glyph.Dispose(); large.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
