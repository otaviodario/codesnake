using System;

namespace CodeSnake {
    // Textos do jogo em 3 idiomas: 0 = Português (BR), 1 = English, 2 = Español.
    static class Loc {
        public static int Lang = 0;
        public static readonly string[] Names = { "PORTUGUÊS (BR)", "ENGLISH", "ESPAÑOL" };
        public static readonly string[] Codes = { "pt", "en", "es" };

        public static string Pick(string pt, string en, string es) { return Lang == 1 ? en : Lang == 2 ? es : pt; }

        public static int FromCode(string code) {
            for (int i = 0; i < Codes.Length; i++) if (String.Equals(Codes[i], code, StringComparison.OrdinalIgnoreCase)) return i;
            return -1;
        }

        public static string[] MenuItems() {
            return Lang == 1 ? new string[] { "PLAY", "SKINS", "HOW TO PLAY", "SETTINGS" }
                 : Lang == 2 ? new string[] { "JUGAR", "SKINS", "CONSEJOS PARA JUGAR", "AJUSTES" }
                 : new string[] { "JOGAR", "SKINS", "DICAS PARA JOGAR", "CONFIGURAÇÕES" };
        }

        public static string[][] Tips() {
            if (Lang == 1) return new string[][] {
                new string[] { "MOVE", "WASD or ARROWS" },
                new string[] { "EAT", "grab the $ to grow and earn bits" },
                new string[] { "CODE", "the snake types new code, no repeats" },
                new string[] { "READ", "tail to head: the text in order" },
                new string[] { "SPEED", "the snake speeds up with each $" },
                new string[] { "BITS", "over time; faster earns more" },
                new string[] { "SCREEN", "smaller window earns more bits per time" },
                new string[] { "EDGES", "exit one side, come back the other" },
                new string[] { "CAREFUL", "don't hit your own body" },
                new string[] { "PAUSE", "SPACE or ESC (paused earns nothing)" },
                new string[] { "RESTART", "R   (menu: M, when paused)" },
                new string[] { "SKINS", "buy with bits on the SKINS screen" },
                new string[] { "PIN", "F2 keeps the window on top" }
            };
            if (Lang == 2) return new string[][] {
                new string[] { "MOVER", "WASD o FLECHAS" },
                new string[] { "COMER", "toma el $ para crecer y ganar bits" },
                new string[] { "CÓDIGO", "la serpiente escribe código nuevo, sin repetir" },
                new string[] { "LEER", "de la cola a la cabeza: el texto en orden" },
                new string[] { "VELOCIDAD", "la serpiente acelera con cada $" },
                new string[] { "BITS", "por tiempo; más rápido rinde más" },
                new string[] { "PANTALLA", "ventana menor rinde más bits por tiempo" },
                new string[] { "BORDES", "sal por un lado, vuelve por el otro" },
                new string[] { "CUIDADO", "no toques tu propio cuerpo" },
                new string[] { "PAUSA", "ESPACIO o ESC (en pausa no rinde)" },
                new string[] { "REINICIAR", "R   (menú: M, en pausa)" },
                new string[] { "SKINS", "compra con bits en la pantalla SKINS" },
                new string[] { "FIJAR", "F2 mantiene la ventana encima" }
            };
            return new string[][] {
                new string[] { "MOVER", "WASD ou SETAS" },
                new string[] { "COMER", "pegue o $ para crescer e ganhar bits" },
                new string[] { "CÓDIGO", "a cobra digita código novo, sem repetir" },
                new string[] { "LER", "do rabo até a cabeça: o texto em ordem" },
                new string[] { "VELOCIDADE", "a cobra acelera a cada $" },
                new string[] { "BITS", "por tempo; mais rápido rende mais" },
                new string[] { "TELA", "janela menor rende mais bits por tempo" },
                new string[] { "BORDAS", "saia por um lado, volte pelo outro" },
                new string[] { "CUIDADO", "não encoste no próprio corpo" },
                new string[] { "PAUSAR", "ESPAÇO ou ESC (pausado não rende)" },
                new string[] { "REINICIAR", "R   (menu: M, quando pausado)" },
                new string[] { "SKINS", "compre com bits na tela SKINS" },
                new string[] { "FIXAR", "F2 mantém a janela por cima" }
            };
        }

        // ---- cabecalho ----
        public static string Bank() { return Pick("BANCO", "BANK", "BANCO"); }
        public static string Best() { return Pick("BEST", "BEST", "MEJOR"); }
        public static string Seg() { return Pick("SEG", "LEN", "SEG"); }

        // ---- rodape ----
        public static string FooterMenu() { return Pick("SETAS: escolher  |  ENTER: confirmar", "ARROWS: choose  |  ENTER: confirm", "FLECHAS: elegir  |  ENTER: confirmar"); }
        public static string FooterSkins() { return Pick("SETAS: navegar  |  ENTER: comprar/usar  |  ESC: voltar", "ARROWS: browse  |  ENTER: buy/use  |  ESC: back", "FLECHAS: navegar  |  ENTER: comprar/usar  |  ESC: volver"); }
        public static string FooterBack() { return Pick("ESC ou ENTER: voltar", "ESC or ENTER: back", "ESC o ENTER: volver"); }
        public static string FooterSettings() { return Pick("SETAS: escolher  |  ENTER: confirmar  |  ESC: voltar", "ARROWS: choose  |  ENTER: confirm  |  ESC: back", "FLECHAS: elegir  |  ENTER: confirmar  |  ESC: volver"); }
        public static string FooterLang(bool first) {
            if (first) return "↑↓  |  ENTER  |  1 2 3";
            return Pick("SETAS: escolher  |  ENTER: confirmar  |  ESC: voltar", "ARROWS: choose  |  ENTER: confirm  |  ESC: back", "FLECHAS: elegir  |  ENTER: confirmar  |  ESC: volver");
        }
        public static string FooterGame() { return Pick("ESPAÇO: pausa  |  R: reiniciar  |  M: menu  |  F2: fixar", "SPACE: pause  |  R: restart  |  M: menu  |  F2: pin", "ESPACIO: pausa  |  R: reiniciar  |  M: menú  |  F2: fijar"); }

        // ---- mensagens do jogo ----
        public static string CrowdedTitle() { return Pick("// CAMPO REDUZIDO", "// FIELD TOO SMALL", "// CAMPO REDUCIDO"); }
        public static string CrowdedSub() { return Pick("Amplie a janela ou pressione R", "Enlarge the window or press R", "Amplía la ventana o presiona R"); }
        public static string WonSub() { return Pick("Campo completo!  R: reiniciar  |  M: menu", "Field complete!  R: restart  |  M: menu", "¡Campo completo!  R: reiniciar  |  M: menú"); }
        public static string DeadSub() { return Pick("GAME OVER  |  R ou Espaço: reiniciar  |  M: menu", "GAME OVER  |  R or Space: restart  |  M: menu", "GAME OVER  |  R o Espacio: reiniciar  |  M: menú"); }
        public static string ReadySub() { return Pick("Espaço ou setas para jogar", "Space or arrows to play", "Espacio o flechas para jugar"); }
        public static string PausedTitle() { return Pick("// PAUSADO", "// PAUSED", "// PAUSADO"); }
        public static string PausedSub() { return Pick("Espaço ou setas para voltar", "Space or arrows to resume", "Espacio o flechas para volver"); }

        // ---- skins ----
        public static string Unlocked() { return Pick("liberadas", "unlocked", "desbloqueadas"); }
        public static string InUse() { return Pick("[EM USO]", "[IN USE]", "[EN USO]"); }
        public static string ToastMissing(string money, string name) { return Pick("FALTAM " + money + " PARA " + name, "NEED " + money + " MORE FOR " + name, "FALTAN " + money + " PARA " + name); }
        public static string ToastBought(string name) { return Pick("COMPRADA: ", "PURCHASED: ", "COMPRADA: ") + name; }
        public static string ToastActive(string name) { return Pick("SKIN ATIVA: ", "SKIN ACTIVE: ", "SKIN ACTIVA: ") + name; }
        public static string ToastNoSkinsDir() { return Pick("pasta 'skins' não encontrada", "'skins' folder not found", "carpeta 'skins' no encontrada"); }

        // ---- telas ----
        public static string TipsTitle() { return Pick("// DICAS PARA JOGAR", "// HOW TO PLAY", "// CONSEJOS PARA JUGAR"); }
        public static string SettingsTitle() { return Pick("// CONFIGURAÇÕES", "// SETTINGS", "// AJUSTES"); }
        public static string LanguageItem() { return Pick("IDIOMA: ", "LANGUAGE: ", "IDIOMA: ") + Names[Lang]; }
        public static string Back() { return Pick("VOLTAR", "BACK", "VOLVER"); }
        public static string LangTitle() { return "// IDIOMA / LANGUAGE"; }
    }
}
