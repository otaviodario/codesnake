using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CodeSnake {
    // Desenho de todas as telas.
    public sealed partial class GameForm {
        void Write(Graphics g, string text, Font f, Color c, float x, float y) { using (var b = new SolidBrush(c)) g.DrawString(text, f, b, x, y); }
        void Center(Graphics g, string text, Font f, Color c, float y) { SizeF s = g.MeasureString(text, f); Write(g, text, f, c, (ClientSize.Width - s.Width) / 2, y); }
        Font FitFont(Graphics g, string t, int maxW) {
            if (g.MeasureString(t, large).Width <= maxW) return large;
            if (g.MeasureString(t, glyph).Width <= maxW) return glyph;
            return mono;
        }

        // Uma celula da cobra: i == 0 e a cabeca (cursor de terminal); os demais mostram a letra digitada.
        void DrawCell(Graphics g, Skin s, int i, char ch, bool hidden, float x, float y) {
            if (i == 0) {
                using (var b = new SolidBrush(s.HeadColor())) g.FillRectangle(b, x + 1, y + 1, Cell - 2, Cell - 2);
                Write(g, s.Head, glyph, Color.Black, x + 2, y - 1);
                return;
            }
            Color c = s.BodyColor(i);
            using (var b = new SolidBrush(Color.FromArgb(c.R / 7, c.G / 7, c.B / 7))) g.FillRectangle(b, x + 1, y + 1, Cell - 2, Cell - 2);
            if (hidden) { Write(g, "?", glyph, Color.FromArgb(50, 66, 58), x + 2, y - 1); return; }
            Write(g, ch == ' ' ? "·" : ch.ToString(), glyph, c, x + 2, y - 1);   // espaco aparece como ponto
        }

        // Cobra horizontal de previa (cabeca na direita) usando o buffer de digitacao animada.
        void DrawPreview(Graphics g, int skinIdx, int len, float x, float y, bool hidden) {
            Skin s = skins[skinIdx]; List<char> buf = previewBufs[skinIdx];
            for (int i = len - 1; i >= 0; i--)
                DrawCell(g, s, i, i == 0 ? ' ' : buf[buf.Count - i], hidden, x + (len - 1 - i) * Cell, y);
        }

        string FooterText() {
            if (page == Page.Menu) return Loc.FooterMenu();
            if (page == Page.Skins) return Loc.FooterSkins();
            if (page == Page.Tips) return Loc.FooterBack();
            if (page == Page.Settings) return Loc.FooterSettings();
            if (page == Page.Lang) return Loc.FooterLang(langFirst);
            if (ready || paused || dead || won || crowded) return Loc.FooterGame();
            return "";   // durante o jogo a tela fica limpa
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e); if (cols < 1 || rows < 1) return; Graphics g = e.Graphics; g.Clear(Bg);
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            using (var b = new SolidBrush(PanelBg)) { g.FillRectangle(b, 0, 0, ClientSize.Width, Header); g.FillRectangle(b, 0, ClientSize.Height - Footer, ClientSize.Width, Footer); }
            DrawHeader(g);
            switch (page) {
                case Page.Game: DrawGame(g); break;
                case Page.Menu: DrawMenu(g); break;
                case Page.Skins: DrawSkins(g); break;
                case Page.Settings: DrawSettings(g); break;
                case Page.Lang: DrawLang(g); break;
                default: DrawTips(g); break;
            }
            string ft = FooterText(); if (ft.Length > 0) Center(g, ft, mono, Dim, ClientSize.Height - Footer + 3);
        }

        void DrawHeader(Graphics g) {
            string l1, l2;
            if (page == Page.Game) {
                l1 = "RUN " + Money.Format(runBits) + "  " + Loc.Bank() + " " + Money.Format(bits);
                l2 = Loc.Seg() + " " + snake.Count + " // " + Cur.Name + " // " + (1000.0 / timer.Interval).ToString("0.0") + " t/s // " + Money.Format(EarnRate()) + "/s";
            } else if (page == Page.Lang && langFirst) {
                l1 = "CODE SNAKE"; l2 = "";   // primeira abertura: ainda sem idioma escolhido
            } else {
                l1 = Loc.Bank() + " " + Money.Format(bits) + "  " + Loc.Best() + " " + Money.Format(bestRun);
                l2 = "SKIN " + Cur.Name;
            }
            bool t = DateTime.Now < toastUntil; if (t) l2 = toast;
            Write(g, l1, mono, Bright, 8, 5);
            Write(g, l2, mono, t ? FoodColor : Dim, 8, 18);
            string pin = TopMost ? "PIN ON" : "PIN OFF"; float pw = g.MeasureString(pin, mono).Width; Write(g, pin, mono, Dim, ClientSize.Width - pw - 7, 5);
        }

        void DrawGame(Graphics g) {
            Skin s = Cur;
            using (var b = new SolidBrush(Color.FromArgb(24, 38, 31))) for (int y = 0; y < rows; y++) for (int x = 0; x < cols; x++) g.FillRectangle(b, gx + x * Cell + 7, gy + y * Cell + 7, 1, 1);
            if (hasFood) { Point f = Wrap(food); Write(g, "$", glyph, FoodColor, gx + f.X * Cell + 2, gy + f.Y * Cell - 1); }
            for (int i = snake.Count - 1; i >= 0; i--) {
                Point p = Wrap(snake[i]);
                DrawCell(g, s, i, letters[i], false, gx + p.X * Cell, gy + p.Y * Cell);
            }
            if (ready || paused || dead || won || crowded) {
                string title, sub; Color tc = Bright; int maxW = Math.Max(60, cols * Cell - 12);
                if (crowded) { title = Loc.CrowdedTitle(); sub = Loc.CrowdedSub(); }
                else if (won) { title = "// BUILD SUCCESS"; sub = Loc.WonSub(); }
                else if (dead) { title = s.Error; tc = ErrorColor; sub = Loc.DeadSub(); }
                else if (ready) { title = "// " + s.Lines[0]; sub = Loc.ReadySub(); }
                else { title = Loc.PausedTitle(); sub = Loc.PausedSub(); }
                Font tf = FitFont(g, title, maxW);
                int mid = gy + rows * Cell / 2;
                using (var b = new SolidBrush(Color.FromArgb(235, 0, 0, 0))) g.FillRectangle(b, gx, mid - 29, cols * Cell, 58);
                Center(g, title, tf, tc, mid - (tf == large ? 22 : tf == glyph ? 20 : 17)); Center(g, sub, mono, Dim, mid + 5);
            }
        }

        void DrawMenu(Graphics g) {
            int avail = ClientSize.Height - Header - Footer;
            string[] menuItems = Loc.MenuItems();
            int top = Header + Math.Max(4, (avail - 186) / 2);
            Center(g, "// CODE SNAKE", large, Bright, top);
            int len = 14;
            DrawPreview(g, skinCur, len, (ClientSize.Width - len * Cell) / 2f, top + 34, false);
            for (int i = 0; i < menuItems.Length; i++) {
                bool sel = (i == menuIdx);
                string t = sel ? "> " + menuItems[i] + " <" : menuItems[i];
                Center(g, t, glyph, sel ? Bright : Dim, top + 82 + i * 26);
            }
        }

        void DrawSkins(Graphics g) {
            int top = Header + 6;
            Write(g, "// SKINS", large, Bright, 10, top);
            int own = 0; for (int i = 0; i < skins.Count; i++) if (IsOwned(i)) own++;
            string cnt = (skinSel + 1) + "/" + skins.Count + "  " + own + " " + Loc.Unlocked();
            Write(g, cnt, mono, Dim, ClientSize.Width - g.MeasureString(cnt, mono).Width - 8, top + 8);
            const int rowH = 18;
            int y0 = top + 30; int vis = Math.Min(skins.Count, Math.Max(1, (ClientSize.Height - Footer - y0 - 4) / rowH));
            if (skinSel < skinScroll) skinScroll = skinSel;
            if (skinSel >= skinScroll + vis) skinScroll = skinSel - vis + 1;
            for (int r = 0; r < vis; r++) {
                int i = skinScroll + r; int y = y0 + r * rowH;
                bool sel = (i == skinSel), owns = IsOwned(i), afford = bits >= skins[i].Price;
                if (sel) using (var b = new SolidBrush(Color.FromArgb(14, 24, 19))) g.FillRectangle(b, 4, y, ClientSize.Width - 8, rowH);
                if (sel) Write(g, ">", mono, Bright, 8, y + 4);
                Color nameC = owns ? (sel ? Bright : Dim) : Color.FromArgb(70, 90, 82);
                Write(g, skins[i].Name, mono, nameC, 22, y + 4);
                string st; Color stC;
                if (i == skinCur) { st = Loc.InUse(); stC = Bright; }
                else if (owns) { st = "[ OK ]"; stC = Dim; }
                else { st = "[ " + Money.Format(skins[i].Price) + " ]"; stC = afford ? FoodColor : Dim; }
                Write(g, st, mono, stC, 104, y + 4);
                DrawPreview(g, i, 10, 220, y + 1, !owns);
            }
        }

        // Lista de opcoes centralizada, no mesmo estilo do menu principal.
        void DrawChoices(Graphics g, string[] items, int sel, float y0) {
            for (int i = 0; i < items.Length; i++) {
                string t = (i == sel) ? "> " + items[i] + " <" : items[i];
                Center(g, t, glyph, i == sel ? Bright : Dim, y0 + i * 26);
            }
        }

        void DrawSettings(Graphics g) {
            int top = Header + 6;
            Write(g, Loc.SettingsTitle(), large, Bright, 10, top);
            DrawChoices(g, new string[] { Loc.LanguageItem(), Loc.Back() }, setIdx, top + 50);
        }

        void DrawLang(Graphics g) {
            int avail = ClientSize.Height - Header - Footer;
            int top = Header + Math.Max(6, (avail - 120) / 2);
            Center(g, Loc.LangTitle(), FitFont(g, Loc.LangTitle(), ClientSize.Width - 16), Bright, top);
            string[] items = new string[Loc.Names.Length];
            for (int i = 0; i < items.Length; i++) items[i] = (i + 1) + "  " + Loc.Names[i];
            DrawChoices(g, items, langSel, top + 46);
        }

        void DrawTips(Graphics g) {
            int top = Header + 6;
            string[][] tips = Loc.Tips();
            Write(g, Loc.TipsTitle(), large, Bright, 10, top);
            int y = top + 32, x = Math.Max(10, (ClientSize.Width - 340) / 2);
            for (int i = 0; i < tips.Length; i++) {
                Write(g, tips[i][0], mono, Bright, x, y + i * 15);
                Write(g, tips[i][1], mono, Dim, x + 84, y + i * 15);
            }
        }
    }
}
