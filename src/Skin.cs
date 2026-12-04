using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;

namespace CodeSnake {
    // Uma skin = uma linguagem. O corpo da cobra "digita" as linhas de codigo dela.
    public sealed class Skin {
        public string Name = "BINARIO";
        public string Head = "@";
        public string Error = "overflow";
        public int Unlock = 0;          // so usado para ordenar arquivos antigos que nao tem "price="
        public long Price = -1;         // preco em bits; -1 = nao definido no arquivo
        public Color Tint = Color.FromArgb(55, 220, 147);
        public List<string> Lines = new List<string>();

        // Cor de cada segmento: esmaece em direcao a cauda.
        public Color BodyColor(int i) {
            int v = Math.Max(78, 220 - Math.Min(i * 3, 140));
            float f = v / 220f;
            return Color.FromArgb((int)(Tint.R * f), (int)(Tint.G * f), (int)(Tint.B * f));
        }
        public Color HeadColor() {
            return Color.FromArgb(Tint.R + (255 - Tint.R) * 35 / 100, Tint.G + (255 - Tint.G) * 35 / 100, Tint.B + (255 - Tint.B) * 35 / 100);
        }

        static int Clamp(int n) { return Math.Max(0, Math.Min(255, n)); }

        // Formato do arquivo .skin:
        //   name=PYTHON / price=675 / head=P / color=90,165,255 / error=mensagem de game over
        //   ---
        //   uma linha de codigo por linha (a primeira deve ser o "Hello, World!")
        public static Skin Parse(string[] fileLines) {
            Skin s = new Skin();
            bool inCode = false;
            foreach (string raw in fileLines) {
                string line = raw.TrimEnd('\r', '\n');
                if (!inCode) {
                    if (line.Trim() == "---") { inCode = true; continue; }
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string key = line.Substring(0, eq).Trim().ToLowerInvariant();
                    string val = line.Substring(eq + 1).Trim();
                    int n; long big;
                    switch (key) {
                        case "name": if (val.Length > 0) s.Name = val.ToUpperInvariant(); break;
                        case "unlock": if (Int32.TryParse(val, NumberStyles.Integer, CultureInfo.InvariantCulture, out n)) s.Unlock = Math.Max(0, n); break;
                        case "price": if (Int64.TryParse(val, NumberStyles.Integer, CultureInfo.InvariantCulture, out big)) s.Price = Math.Max(0, big); break;
                        case "head": if (val.Length > 0) s.Head = val.Substring(0, 1); break;
                        case "error": if (val.Length > 0) s.Error = val; break;
                        case "color":
                            string[] p = val.Split(',');
                            int r, g, b;
                            if (p.Length == 3 && Int32.TryParse(p[0].Trim(), out r) && Int32.TryParse(p[1].Trim(), out g) && Int32.TryParse(p[2].Trim(), out b))
                                s.Tint = Color.FromArgb(Clamp(r), Clamp(g), Clamp(b));
                            break;
                    }
                } else {
                    string t = line.Trim();
                    if (t.Length > 0) s.Lines.Add(t);
                }
            }
            if (s.Lines.Count == 0) s.Lines.Add("Hello, World!");
            return s;
        }

        public static Skin Fallback() {
            Skin s = new Skin();
            s.Lines.Add("01001000 01101001");
            s.Lines.Add("01010111 01101111");
            return s;
        }

        // Escada de precos padrao, usada por arquivos sem "price=": cada um custa ~35% a mais que o anterior.
        public static long LadderPrice(int k) {
            return (long)Math.Round(500.0 * Math.Pow(1.35, k - 1));
        }

        // Carrega todos os *.skin da pasta, ordenados por preco (depois pelo nome).
        public static List<Skin> LoadAll(string dir) {
            List<Skin> list = new List<Skin>();
            try {
                if (Directory.Exists(dir)) {
                    string[] files = Directory.GetFiles(dir, "*.skin");
                    Array.Sort(files, StringComparer.OrdinalIgnoreCase);
                    foreach (string f in files) {
                        try { list.Add(Parse(File.ReadAllLines(f, Encoding.UTF8))); } catch { }
                    }
                }
            } catch { }
            if (list.Count == 0) list.Add(Fallback());

            // Arquivos sem "price=" entram na escada, pela ordem antiga do "unlock=".
            List<Skin> semPreco = new List<Skin>();
            foreach (Skin s in list) if (s.Price < 0) semPreco.Add(s);
            semPreco.Sort(delegate(Skin a, Skin b) {
                int c = a.Unlock.CompareTo(b.Unlock);
                return c != 0 ? c : String.Compare(a.Name, b.Name, StringComparison.Ordinal);
            });
            for (int k = 0; k < semPreco.Count; k++) semPreco[k].Price = k == 0 ? 0 : LadderPrice(k);

            list.Sort(delegate(Skin a, Skin b) {
                int c = a.Price.CompareTo(b.Price);
                return c != 0 ? c : String.Compare(a.Name, b.Name, StringComparison.Ordinal);
            });
            if (list[0].Price > 0) list[0].Price = 0;   // sempre existe uma skin gratuita
            return list;
        }
    }

    // Formatacao do banco: bit, kb, mb, gb... (1 kb = 1000 bits).
    public static class Money {
        static readonly string[] Units = { "kb", "mb", "gb", "tb", "pb", "eb" };

        public static string Format(double v) {
            if (v < 0) v = 0;
            if (v < 1000) return ((long)v).ToString(CultureInfo.InvariantCulture) + " bit";
            int i = -1;
            while (v >= 1000 && i < Units.Length - 1) { v /= 1000.0; i++; }
            string fmt = v < 10 ? "0.00" : v < 100 ? "0.0" : "0";
            return v.ToString(fmt, CultureInfo.InvariantCulture) + " " + Units[i];
        }
    }
}
