# Console Chess in C#

[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

A two-player chess game that runs in the terminal, written in C# / .NET 10.
It started as the capstone project of an object-oriented programming course and
was then refactored on my own, applying *Clean Code* principles and adding an
automated test suite.

> **About the names:** the course was in Portuguese, so classes and methods use
> Portuguese names (`Tabuleiro` = board, `Peca` = piece, `PartidaDeXadrez` =
> chess match). I kept them so the history stays readable against the original
> course code. A short glossary is at the end.

![Gameplay: Scholar's Mate played move by move in the terminal, ending in checkmate](docs/media/gameplay.gif)

## Running

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project src/xadrez-console   # play
dotnet test                               # run the test suite
```

Moves are typed as two squares, origin and then destination (`e2`, then `e4`).
After choosing the origin, the board highlights the legal destinations.

Supported rules: all piece movements, check, checkmate, castling (both sides),
en passant and pawn promotion.

## Architecture

```
src/xadrez-console/
├── tabuleiro/   generic board engine: Board, Position, Piece, BoardException
├── xadrez/      chess rules: pieces, ChessMatch, SpecialMoves, ChessPosition
├── Tela.cs      console rendering and input
└── Program.cs   game loop
tests/xadrez-console.Tests/
```

**`tabuleiro` knows nothing about chess.** It is a grid of pieces with
placement and removal rules. `Peca` is an abstract class with an abstract
`MovimentosPossiveis()` (possible moves), and each chess piece overrides it.
The board could host another grid game without changes.

**`xadrez` holds the rules.** `PartidaDeXadrez` (the match) orchestrates a turn:
execute the move, reject it if it leaves your own king in check, detect check
and checkmate, switch players.

**Special moves live in their own class.** In the original course code,
castling, en passant and promotion were inlined in the match class next to
everything else. I extracted them to `JogadasEspeciais` (special moves) as
paired `Execute…` / `Undo…` methods. The match decides *when* a special move
happens, and `JogadasEspeciais` knows *how* to apply and revert it. The
"is this a castling / an en passant?" rules are `static` methods, so they can
be unit tested without building a whole game.

## Design decision: identifying en passant by the target square

The most interesting bug I found while refactoring
([issue #1](https://github.com/PedroAze/xadrez-console/issues/1)):

Every move is executed tentatively and **undone** if it leaves your own king in
check. The checkmate test does the same for every possible defence. So undoing
a move has to be exact.

The original code recognised en passant in two different ways:

- **when executing:** "the pawn moved diagonally to an *empty* square". This is correct.
- **when undoing:** "the captured piece *is the pawn that can be taken en passant*". This is wrong.

A pawn that just advanced two squares can be captured in two ways: en passant,
or a normal diagonal capture on its own square. The undo rule matched both, so
undoing a normal capture also ran the en passant undo and moved the pawn one
square off its place.

**Fix:** like the [FEN notation](https://en.wikipedia.org/wiki/Forsyth%E2%80%93Edwards_Notation),
the match now also stores the **en passant target square** (the square the
pawn skipped). A single rule is used both when executing and when undoing:

> it is en passant if a pawn of the *opponent's* colour moves to the target square.

The colour check is needed because the checkmate test simulates the
defending side's moves while the target square still belongs to the previous
turn.

The fix followed a test-first workflow: open the issue, commit a test that
fails because of the bug, and then commit the fix.

## Design decision: attacked squares are not possible moves

Castling is illegal if the king passes through an attacked square
([issue #2](https://github.com/PedroAze/xadrez-console/issues/2)). To check
that, the match needs to ask "is this square attacked?", and a piece's
*possible moves* are not the same as the squares it *attacks*:

- a **pawn** moves straight ahead but attacks diagonally, even an empty square;
- a **king** can castle, but castling never attacks anything. Counting it as an
  attack would also make the two kings ask about each other's moves without end.

So `Peca` has a `CasasAtacadas()` (attacked squares) method that defaults to the
possible moves, and the pawn and the king override it. Both the check detection
and the castling rule use it.

## Tests

42 xUnit tests:

| File | Tests | What it covers |
|---|---:|---|
| `MovimentosPossiveisTests` | 16 | each piece's possible moves: sliding pieces stop at the first blocker, knight jumps, king steps, pawn advances, captures and en passant |
| `PartidaDeXadrezTests` | 14 | real move sequences: en passant, castling (executed, rejected, and every case where it must not be offered), checkmate (Fool's Mate, Scholar's Mate) and a check that is *not* mate |
| `JogadasEspeciaisTests` | 9 | the "is castling?" / "is en passant?" rules in isolation |
| `CasasAtacadasTests` | 3 | attacked squares vs. possible moves for pawns and kings |

**Bugs found in the course code** were fixed test-first: open an issue, commit
a test that reproduces it and fails, then commit the fix that makes it pass.

| Issue | Bug |
|---|---|
| #1 | undoing a normal capture of the pawn vulnerable to en passant put it back on the wrong square |
| #2 | the king could castle through a square attacked by the opponent |
| #3 | a pawn could jump over a piece on its first two-square move |

**Refactorings were protected by characterization tests**: tests written
before changing the code, passing on both the old and the new version.

Each test was validated by breaking the production code on purpose and checking
that the test fails.

## Clean Code refactoring

What changed compared to the course version, step by step in the commit
history:

- **Encapsulation:** a piece's position and colour can no longer be set from
  outside (`protected set`). The board moves pieces through a dedicated method.
- **Comments replaced by names:** blocks marked `// #SpecialMove castling` became
  methods whose names say what they do, such as `PodeFazerRoque` (can castle)
  and `CasasAteATorreVazias` (squares up to the rook are empty). One comment
  is left in the whole project, explaining a design choice that a name cannot.
- **No duplication:**
  - Kingside and queenside castling share one method. Only the rook's squares
    differ.
  - Rook, bishop and queen share one sliding loop (`MovimentosDeslizando`) and
    differ only in the directions they receive.
  - Knight and king share a one-step method (`MovimentosDeUmPasso`) and are
    described by their list of steps.
  - The "empty or enemy square" check lived in five identical copies; it is now
    one method in the base class.
- **Small functions:** the pawn's single long method was split into advances,
  captures and en passant, each a few lines long.
- **Single responsibility:** special moves extracted from the match class.
- **Value object:** `Posicao` is a `record`, so two positions with the same row
  and column are equal and a position cannot be changed after it is created.
- **Nullable reference types with zero warnings:** a type is marked nullable
  only where absence is part of the game (an empty square, no capture, a
  captured piece). Where absence would be a bug, methods such as
  `PecaExistente` throw an exception with a clear message instead of hiding the
  warning with the `!` operator.
- **Formatting:** methods ordered top-down (the *stepdown rule*), and C# naming
  conventions applied throughout (PascalCase members, `_camelCase` fields). The
  course code used Java-style camelCase.

## Known limitations

- Promotion is always to a queen.
- No draw rules (stalemate, threefold repetition, 50-move rule).

## Credits

Based on the chess project from Nelio Alves' C# object-oriented programming
course ([original code](https://github.com/acenelio/xadrez-console)). The
refactoring, the fixes for the three bugs listed under [Tests](#tests) and the
test suite are my own work.

## Glossary

| Portuguese | English |
|---|---|
| tabuleiro / `Tabuleiro` | board |
| peça / `Peca` | piece |
| posição / `Posicao` | position |
| cor (Branca / Preta) | colour (white / black) |
| partida de xadrez | chess match |
| jogadas especiais | special moves |
| roque | castling |
| en passant | en passant |
| xeque / xeque-mate | check / checkmate |
| rei, dama, torre, bispo, cavalo, peão | king, queen, rook, bishop, knight, pawn |

## License

[MIT](LICENSE) — the refactor, fixes and tests are free to reuse; see
[Credits](#credits) for the original course code this project is based on.
