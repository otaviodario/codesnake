# CodeSnake // terminal

🌐 **[English](#-english)** · **[Português (BR)](#-português-br)** · **[Español](#-español)**

---

## 🇺🇸 English

A snake game where the snake **types real code** as it moves. The head is the terminal cursor, and the body shows the source code of a programming language, one character at a time. Eat `$` to grow, earn **bits**, and spend them on new **skins** (one per language: Python, Rust, C, COBOL, Brainf*ck and 36 more).

### Features
- Snake body "types" code from 42 languages, never repeating a line until the whole list has been used
- Every run starts with the language's *Hello, World!*
- Bits economy: earn them over time and by eating; they are kept in your bank even if you die
- 42 skins to unlock, with prices shown in the list
- Wrap-around borders, resizable window, always-on-top option (`F2`)
- Dark title bar and terminal look
- 3 languages: Português (BR), English and Español
- No installation: a single `.exe` that uses the .NET Framework already included in Windows 10/11. It opens only the game window (no PowerShell or console)

### Download and play
1. Go to the **[Releases](../../releases)** page and download `CodeSnake.exe` (together with the `skins` folder, if it is provided).
2. Keep the `skins` folder **next to** the `.exe`.
3. Double-click `CodeSnake.exe`. On the first launch, pick your language.

You can change the language later in **Menu → SETTINGS → LANGUAGE**.

### Controls
| Key | Action |
|---|---|
| `WASD` / arrows | Move (and navigate menus) |
| `SPACE` / `ENTER` | Confirm, pause / resume, buy / use skin |
| `ESC` | Pause (back in menus) |
| `R` | Restart |
| `M` | Menu (when paused or game over) |
| `F2` | Keep the window on top |

### How bits work
- **Time:** you earn bits every step. The faster the snake, the more bits per second.
- **Food (`$`):** a bonus per food, also bigger when the snake is fast.
- **Window size:** the smaller the window, the more bits per second. The default window (430×350) is the reference.
- Paused time earns nothing. Bits are shown as `bit`, `kb`, `mb`, `gb`, `tb`, `pb` (1 kb = 1000 bits).

### Skins (bought with bits)
Every skin has a price in bits, shown in the list on the SKINS screen.
- `ENTER` on a skin you don't own: buys it (if you have enough bits) and equips it.
- `ENTER` on a skin you already own: equips it.
- The first skin (BINARIO) is free.
- Legacy languages (BASIC, PASCAL, FORTRAN, LISP, FORTH, ADA) and modern ones (ELIXIR, JULIA, ZIG) are in the same list as the others.

### How the snake writes
The head is the cursor. On every step the neck receives the next character of the code and the letters slide toward the tail. **Read from the tail to the head** to see the text in order. Spaces appear as small dots.
- Every run starts with the language's *Hello, World!*.
- After that, lines are drawn at random and **never repeat** until the whole list has been used (then the list comes back shuffled).
- Names, numbers, strings and even the variable type change each time (e.g. `int snake = 42;` and then `long score = 7;`).

### Build from source
Requires only Windows (the .NET Framework 4 compiler is already included). Run:

```
Compilar.bat
```

It generates `CodeSnake.exe` in the project folder.

### Project structure
```
CodeSnake.exe       the game (compiled, shipped in Releases)
skins/              one .skin text file per language
src/
  Program.cs        entry point
  GameForm.cs       game logic, bits, keyboard, state
  GameForm.Draw.cs  screen drawing
  Skin.cs           .skin loader and bit formatting
  Typer.cs          picks and "types" the code on the snake's body
  Loc.cs            all game texts in the 3 languages
assets/icon.ico     icon
Compilar.bat        build script
```

### Creating your own skins
Skins are plain text files in `skins/`:

```
name=PYTHON
price=675
head=P
color=90,165,255
error=message shown on GAME OVER
---
print("Hello, World!")
for i in range({{n}}):
```

The first line after `---` is the *Hello, World!*; the other lines are drawn at random. Placeholders replaced by random values:

| Placeholder | Becomes |
|---|---|
| `{{n}}` | number 0–99 |
| `{{N}}` | number 100–999 |
| `{{id}}` / `{{Id}}` / `{{ID}}` | a name / Name / NAME |
| `{{str}}` | a word |
| `{{bin}}` | 8 bits |
| `{{hex}}` | 2 hex digits |
| `{{bf}}` | Brainf*ck symbols |
| `{{a\|b\|c}}` | picks one of the options |

`price=` is optional. Without it, the price comes from the default price ladder (each skin costs ~35% more than the previous one, following the old `unlock=` order; `unlock=` no longer unlocks anything, it only sorts). To adjust the price of any skin, just add `price=` to its file.

### Save data
Stored in `%LocalAppData%\CodeSnake\save.txt` (bank, best run, active skin, purchased skins and language). Delete it to reset everything.

---

## 🇧🇷 Português (BR)

Um jogo da cobrinha em que a cobra **digita código de verdade** enquanto anda. A cabeça é o cursor do terminal e o corpo mostra o código-fonte de uma linguagem de programação, uma letra por vez. Pegue o `$` para crescer, ganhe **bits** e use-os para comprar novas **skins** (uma por linguagem: Python, Rust, C, COBOL, Brainf*ck e mais 36).

### Recursos
- O corpo da cobra "digita" código de 42 linguagens, sem repetir linhas até a lista inteira ser usada
- Toda partida começa com o *Hello, World!* da linguagem
- Economia de bits: ganhe com o tempo e comendo; ficam guardados no banco mesmo se você morrer
- 42 skins para liberar, com os preços na própria lista
- Bordas que se conectam, janela redimensionável, opção de fixar por cima (`F2`)
- Barra de título escura e visual de terminal
- 3 idiomas: Português (BR), English e Español
- Sem instalação: um único `.exe` que usa o .NET Framework que já vem no Windows 10/11. Abre só a janela do jogo (sem PowerShell nem console)

### Baixar e jogar
1. Abra a página de **[Releases](../../releases)** e baixe o `CodeSnake.exe` (junto com a pasta `skins`, se estiver disponível).
2. Mantenha a pasta `skins` **ao lado** do `.exe`.
3. Dê dois cliques em `CodeSnake.exe`. Na primeira abertura, escolha o idioma.

Para trocar o idioma depois: **Menu → CONFIGURAÇÕES → IDIOMA**.

### Teclas
| Tecla | Ação |
|---|---|
| `WASD` / setas | Mover (e navegar nos menus) |
| `ESPAÇO` / `ENTER` | Confirmar, pausar / continuar, comprar / usar skin |
| `ESC` | Pausar (voltar nos menus) |
| `R` | Reiniciar |
| `M` | Menu (com o jogo pausado ou terminado) |
| `F2` | Fixar a janela por cima das outras |

### Como funcionam os bits
- **Tempo:** você ganha bits a cada passo. Quanto mais rápida a cobra, mais bits por segundo.
- **Comida (`$`):** bônus por comida, também maior quando a cobra está rápida.
- **Tamanho da janela:** quanto menor a janela, mais bits por segundo. A janela padrão (430×350) é a referência.
- Pausado não rende. Os bits aparecem como `bit`, `kb`, `mb`, `gb`, `tb`, `pb` (1 kb = 1000 bits).

### Skins (compradas com bits)
Cada skin tem um preço em bits, mostrado na lista da tela SKINS.
- `ENTER` numa skin que você não tem: compra (se tiver bits suficientes) e ativa.
- `ENTER` numa skin que você já tem: ativa.
- A primeira skin (BINARIO) é gratuita.
- Linguagens legadas (BASIC, PASCAL, FORTRAN, LISP, FORTH, ADA) e modernas (ELIXIR, JULIA, ZIG) entram na lista junto com as demais.

### Como a cobra escreve
A cabeça é o cursor. A cada passo, o pescoço recebe o próximo caractere do código e as letras escorregam em direção ao rabo. **Leia do rabo até a cabeça** para ver o texto em ordem. Espaços aparecem como pontinhos.
- Toda partida começa com o *Hello, World!* da linguagem.
- Depois, as linhas são sorteadas e **não se repetem** até a lista inteira ser usada (e a lista volta embaralhada).
- Nomes, números, textos e até o tipo de variável mudam a cada vez (ex.: `int snake = 42;` e depois `long score = 7;`).

### Compilar pelo código-fonte
Precisa apenas do Windows (o compilador do .NET Framework 4 já vem nele). Execute:

```
Compilar.bat
```

Ele gera o `CodeSnake.exe` na pasta do projeto.

### Estrutura do projeto
```
CodeSnake.exe       o jogo (compilado, distribuído nas Releases)
skins/              um arquivo .skin de texto por linguagem
src/
  Program.cs        ponto de entrada
  GameForm.cs       lógica do jogo, bits, teclado, estado
  GameForm.Draw.cs  desenho das telas
  Skin.cs           leitor dos .skin e formatação dos bits
  Typer.cs          sorteia e "digita" o código no corpo da cobra
  Loc.cs            todos os textos do jogo nos 3 idiomas
assets/icon.ico     ícone
Compilar.bat        script de compilação
```

### Criando suas próprias skins
As skins são arquivos de texto simples em `skins/`:

```
name=PYTHON
price=675
head=P
color=90,165,255
error=mensagem do GAME OVER
---
print("Hello, World!")
for i in range({{n}}):
```

A primeira linha depois de `---` é o *Hello, World!*; as demais são sorteadas. Marcadores trocados por valores aleatórios:

| Marcador | Vira |
|---|---|
| `{{n}}` | número 0–99 |
| `{{N}}` | número 100–999 |
| `{{id}}` / `{{Id}}` / `{{ID}}` | um nome / Nome / NOME |
| `{{str}}` | uma palavra |
| `{{bin}}` | 8 bits |
| `{{hex}}` | 2 dígitos hex |
| `{{bf}}` | símbolos de Brainf*ck |
| `{{a\|b\|c}}` | escolhe uma das opções |

O `price=` é opcional. Sem ele, o preço vem da escada padrão (cada skin custa ~35% a mais que a anterior, seguindo a ordem antiga do `unlock=`; o `unlock=` não libera mais nada, só serve para ordenar). Para ajustar o preço de qualquer skin, basta colocar `price=` no arquivo.

### Salvamento
Fica em `%LocalAppData%\CodeSnake\save.txt` (banco, melhor partida, skin ativa, skins compradas e idioma). Apague o arquivo para zerar tudo.

---

## 🇪🇸 Español

Un juego de la serpiente en el que la serpiente **escribe código de verdad** mientras se mueve. La cabeza es el cursor de la terminal y el cuerpo muestra el código fuente de un lenguaje de programación, una letra a la vez. Toma el `$` para crecer, gana **bits** y úsalos para comprar nuevas **skins** (una por lenguaje: Python, Rust, C, COBOL, Brainf*ck y 36 más).

### Características
- El cuerpo de la serpiente "escribe" código de 42 lenguajes, sin repetir líneas hasta usar toda la lista
- Cada partida empieza con el *Hello, World!* del lenguaje
- Economía de bits: se ganan con el tiempo y comiendo; quedan guardados en el banco aunque mueras
- 42 skins para desbloquear, con los precios en la propia lista
- Bordes que se conectan, ventana redimensionable, opción de fijar encima (`F2`)
- Barra de título oscura y estilo de terminal
- 3 idiomas: Português (BR), English y Español
- Sin instalación: un único `.exe` que usa el .NET Framework que ya viene en Windows 10/11. Abre solo la ventana del juego (sin PowerShell ni consola)

### Descargar y jugar
1. Abre la página de **[Releases](../../releases)** y descarga `CodeSnake.exe` (junto con la carpeta `skins`, si está disponible).
2. Mantén la carpeta `skins` **junto al** `.exe`.
3. Haz doble clic en `CodeSnake.exe`. En el primer inicio, elige el idioma.

Para cambiar el idioma después: **Menú → AJUSTES → IDIOMA**.

### Controles
| Tecla | Acción |
|---|---|
| `WASD` / flechas | Mover (y navegar por los menús) |
| `ESPACIO` / `ENTER` | Confirmar, pausar / continuar, comprar / usar skin |
| `ESC` | Pausar (volver en los menús) |
| `R` | Reiniciar |
| `M` | Menú (con el juego en pausa o terminado) |
| `F2` | Mantener la ventana encima de las demás |

### Cómo funcionan los bits
- **Tiempo:** ganas bits en cada paso. Cuanto más rápida la serpiente, más bits por segundo.
- **Comida (`$`):** bonus por comida, también mayor cuando la serpiente va rápido.
- **Tamaño de la ventana:** cuanto menor la ventana, más bits por segundo. La ventana estándar (430×350) es la referencia.
- En pausa no rinde. Los bits se muestran como `bit`, `kb`, `mb`, `gb`, `tb`, `pb` (1 kb = 1000 bits).

### Skins (compradas con bits)
Cada skin tiene un precio en bits, que aparece en la lista de la pantalla SKINS.
- `ENTER` en una skin que no tienes: la compra (si tienes bits suficientes) y la activa.
- `ENTER` en una skin que ya tienes: la activa.
- La primera skin (BINARIO) es gratuita.
- Los lenguajes clásicos (BASIC, PASCAL, FORTRAN, LISP, FORTH, ADA) y modernos (ELIXIR, JULIA, ZIG) están en la misma lista que los demás.

### Cómo escribe la serpiente
La cabeza es el cursor. En cada paso, el cuello recibe el siguiente carácter del código y las letras se deslizan hacia la cola. **Lee de la cola a la cabeza** para ver el texto en orden. Los espacios aparecen como puntitos.
- Cada partida empieza con el *Hello, World!* del lenguaje.
- Después, las líneas se sortean y **no se repiten** hasta usar toda la lista (y la lista vuelve mezclada).
- Nombres, números, textos e incluso el tipo de variable cambian cada vez (p. ej.: `int snake = 42;` y luego `long score = 7;`).

### Compilar desde el código fuente
Solo necesita Windows (el compilador del .NET Framework 4 ya viene incluido). Ejecuta:

```
Compilar.bat
```

Genera `CodeSnake.exe` en la carpeta del proyecto.

### Estructura del proyecto
```
CodeSnake.exe       el juego (compilado, distribuido en Releases)
skins/              un archivo .skin de texto por lenguaje
src/
  Program.cs        punto de entrada
  GameForm.cs       lógica del juego, bits, teclado, estado
  GameForm.Draw.cs  dibujo de las pantallas
  Skin.cs           lector de .skin y formato de los bits
  Typer.cs          sortea y "escribe" el código en el cuerpo de la serpiente
  Loc.cs            todos los textos del juego en los 3 idiomas
assets/icon.ico     icono
Compilar.bat        script de compilación
```

### Crear tus propias skins
Las skins son archivos de texto simples en `skins/`:

```
name=PYTHON
price=675
head=P
color=90,165,255
error=mensaje del GAME OVER
---
print("Hello, World!")
for i in range({{n}}):
```

La primera línea después de `---` es el *Hello, World!*; las demás se sortean. Marcadores reemplazados por valores aleatorios:

| Marcador | Se convierte en |
|---|---|
| `{{n}}` | número 0–99 |
| `{{N}}` | número 100–999 |
| `{{id}}` / `{{Id}}` / `{{ID}}` | un nombre / Nombre / NOMBRE |
| `{{str}}` | una palabra |
| `{{bin}}` | 8 bits |
| `{{hex}}` | 2 dígitos hex |
| `{{bf}}` | símbolos de Brainf*ck |
| `{{a\|b\|c}}` | elige una de las opciones |

`price=` es opcional. Sin él, el precio sale de la escala estándar (cada skin cuesta ~35% más que la anterior, siguiendo el antiguo orden de `unlock=`; `unlock=` ya no desbloquea nada, solo sirve para ordenar). Para ajustar el precio de cualquier skin, basta con poner `price=` en su archivo.

### Guardado
Se guarda en `%LocalAppData%\CodeSnake\save.txt` (banco, mejor partida, skin activa, skins compradas e idioma). Bórralo para reiniciar todo.
