using System;
using System.Collections.Generic;
using System.Text;

namespace CodeSnake {
    // Fluxo de caracteres que "digita" codigo da skin sem repetir.
    //  - As linhas sao sorteadas num "saco embaralhado": so repetem depois de sairem todas.
    //  - Dentro de cada linha, marcadores {{...}} viram valores aleatorios a cada vez:
    //      {{n}} 0-99   {{N}} 100-999   {{id}} nome   {{Id}} Nome   {{ID}} NOME
    //      {{str}} palavra   {{bin}} 8 bits   {{hex}} 2 digitos hex   {{bf}} simbolos brainf
    //      {{a|b|c}} escolhe uma das opcoes
    public sealed class Typer {
        static readonly string[] Ids = new string[] {
            "snake", "apple", "score", "bug", "cafe", "data", "user", "list", "node", "item", "tmp", "count", "total",
            "index", "name", "key", "value", "result", "queue", "stack", "board", "level", "player", "food", "speed",
            "tail", "head", "cell", "grid", "timer", "buffer", "token", "cache", "event", "state", "config", "port"
        };
        static readonly string[] Strs = new string[] {
            "hello", "world", "ola", "mundo", "dev", "code", "snake", "ping", "pong", "42", "bug", "ok", "error",
            "done", "start", "game over", "coffee", "cafe", "hi", "ready", "init", "merge", "deploy", "it works"
        };

        readonly List<string> lines;
        readonly List<int> bag = new List<int>();
        readonly Random rng = new Random(Guid.NewGuid().GetHashCode());
        readonly bool helloFirst;
        string cur;
        int ci, last = -1;

        // helloFirst: a primeira linha (Hello, World!) sai primeiro e nao volta a aparecer.
        public Typer(Skin skin, bool helloFirst) {
            lines = skin.Lines;
            this.helloFirst = helloFirst && lines.Count > 1;
            cur = this.helloFirst ? Expand(lines[0]) : NextLine();
        }

        public char Next() {
            if (ci < cur.Length) return cur[ci++];
            cur = NextLine(); ci = 0;
            return ' ';   // "Enter" entre uma linha e outra
        }

        string NextLine() {
            if (bag.Count == 0) Refill();
            int idx = bag[bag.Count - 1]; bag.RemoveAt(bag.Count - 1);
            last = idx;
            return Expand(lines[idx]);
        }

        void Refill() {
            bag.Clear();
            for (int i = helloFirst ? 1 : 0; i < lines.Count; i++) bag.Add(i);
            for (int i = bag.Count - 1; i > 0; i--) { int j = rng.Next(i + 1); int t = bag[i]; bag[i] = bag[j]; bag[j] = t; }
            // evita repetir a mesma linha logo na virada do saco
            if (bag.Count > 1 && bag[bag.Count - 1] == last) { int t = bag[0]; bag[0] = bag[bag.Count - 1]; bag[bag.Count - 1] = t; }
        }

        string Expand(string line) {
            if (line.IndexOf("{{", StringComparison.Ordinal) < 0) return line;
            StringBuilder sb = new StringBuilder();
            int i = 0;
            while (i < line.Length) {
                int a = line.IndexOf("{{", i, StringComparison.Ordinal);
                if (a < 0) { sb.Append(line, i, line.Length - i); break; }
                int b = line.IndexOf("}}", a + 2, StringComparison.Ordinal);
                if (b < 0) { sb.Append(line, i, line.Length - i); break; }
                sb.Append(line, i, a - i);
                sb.Append(Token(line.Substring(a + 2, b - a - 2)));
                i = b + 2;
            }
            return sb.ToString();
        }

        static string Cap(string s) { return s.Length == 0 ? s : Char.ToUpperInvariant(s[0]) + s.Substring(1); }

        string Token(string t) {
            switch (t) {
                case "n": return rng.Next(100).ToString();
                case "N": return rng.Next(100, 1000).ToString();
                case "id": return Ids[rng.Next(Ids.Length)];
                case "Id": return Cap(Ids[rng.Next(Ids.Length)]);
                case "ID": return Ids[rng.Next(Ids.Length)].ToUpperInvariant();
                case "str": return Strs[rng.Next(Strs.Length)];
                case "hex": return rng.Next(256).ToString("x2");
                case "bin": { char[] c = new char[8]; for (int k = 0; k < 8; k++) c[k] = rng.Next(2) == 0 ? '0' : '1'; return new string(c); }
                case "bf": { const string s = "+-<>[].,"; char[] c = new char[10]; for (int k = 0; k < 10; k++) c[k] = s[rng.Next(s.Length)]; return new string(c); }
            }
            if (t.IndexOf('|') >= 0) { string[] o = t.Split('|'); return o[rng.Next(o.Length)]; }
            return "{{" + t + "}}";
        }
    }
}
