# Renamer

A cross-platform bulk file renamer built with **.NET 10**, with an **Avalonia UI** desktop app and a **Terminal.Gui** terminal interface.

Add files or folders, stack up renaming rules, watch the live preview — and rename in one click. No .NET runtime installation required: grab a single-file build from [Releases](../../releases) and run it.

## Features

- **Rule pipeline** — combine multiple rules; they are applied to each file in order, top to bottom.
- **Live preview** — every change to the rule list instantly recomputes the resulting names before anything touches the disk.
- **Conflict detection** — internal (two files would end up with the same name) and external (the destination already exists on disk) conflicts are highlighted per row instead of silently failing.
- **Safe execution** — renames go through temporary paths so cycles (A→B, B→A) work correctly; the status of every file (renamed / skipped / failed) is reported individually.
- **Extension awareness** — most rules can optionally skip the file extension.

## Rule types

| Rule | What it does |
|---|---|
| **Replace** | Replace occurrences of a text fragment (all / first / last), with case-insensitive and whole-word options. |
| **Remove** | Remove characters by position + count, or between separators, or from a position to the end of the name. |
| **Insert** | Insert text at a position (from start or end), or relative to a separator (before / after). |
| **Case** | Title case, lowercase, uppercase, invert case, capitalize first letter, upper/lowercase the extension. |
| **Trim** | Trim the name and collapse repeated whitespace; optionally keep separators. |
| **Exclude** | Remove all / first / last occurrences of a text fragment. |
| **Date** | Find date-like fragments in the name and replace them with another format, a random text, or remove them. |

## Download & run

Go to the [latest release](../../releases/latest) and download the archive for your platform:

### Linux (x64)

```bash
tar -xzf Renamer-linux-x64.tar.gz
./Renamer.App
```

### Windows (x64)

Unzip `Renamer-win-x64.zip` and run `Renamer.App.exe`.

The builds are self-contained — the .NET runtime is bundled inside the executable, nothing else needs to be installed.

## Arch Linux packages

Two separate binary package recipes are provided and can be installed together:

- `PKGBUILD`: `renamer-bin`, the desktop GUI, launched with `renamer`.
- `packaging/renamer-tui-bin/PKGBUILD`: `renamer-tui-bin`, the terminal UI, launched with `renamer-tui`.

In the directory containing the desired recipe, run `makepkg -si`. These recipes download the x86-64 release archives rather than compiling from source. Before packaging, update `pkgver` to a release that includes the relevant archive and replace `SKIP` in `sha256sums` with its SHA-256 checksum. In particular, the existing v1.0.0 release predates the TUI archive; the TUI recipe needs a newer release before it can be built.

## Building from source

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
git clone https://github.com/Psintel/Renamer.git
cd Renamer
dotnet build
dotnet test          # run the test suite
dotnet run --project Renamer.App
```

Publishing a single-file build locally:

```bash
dotnet publish Renamer.App -c Release -r linux-x64 --self-contained true \
  -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true
```

(Use `-r win-x64` for Windows.)

## Terminal interface

The terminal and desktop interfaces are separate applications. The release page provides separate self-contained archives for each:

| Platform | Desktop (GUI) | Terminal (TUI) |
|---|---|---|
| Linux x64 | `Renamer-linux-x64.tar.gz` | `Renamer-Tui-linux-x64.tar.gz` |
| Windows x64 | `Renamer-win-x64.zip` | `Renamer-Tui-win-x64.zip` |

Extract the TUI archive and run `./Renamer.Tui` on Linux or `Renamer.Tui.exe` in a Windows terminal. These release builds do not require an installed .NET runtime.

To run the TUI from source with the .NET 10 SDK:

```bash
dotnet run --project Renamer.Tui
```

Use Tab/Shift+Tab to navigate and the arrow keys to select items. **Add path** accepts a file or a directory (directories are scanned recursively; inaccessible directories may be skipped). Add rules, select a rule to edit its options, enable/disable it, or change its order. In the rule editor select a field to change it, then select **Save rule**; Esc cancels the editor. Remove files from the preview list as needed. Review the full paths and statuses in the preview before choosing **Rename** and confirming. Preview errors and conflicts block execution. Results report failed paths; the file list is updated to the current paths after execution.

The random-text option in Insert can be configured, but renaming with it enabled is blocked in the TUI: the existing service recalculates names during execution, so random results would differ from the preview. The desktop application remains separate and unchanged.

## Project structure

Clean-architecture solution (`Renamer.slnx`):

```
Renamer.Domain          # rules, models, rename pipeline — no UI, no I/O
Renamer.Application     # use-case services: preview, planning, conflict detection, execution
Renamer.Infrastructure  # file system access
Renamer.App             # Avalonia UI: views, view models, rule editors
Renamer.Tui             # Terminal.Gui terminal interface
Renamer.Tests           # unit tests
```

## CI/CD

GitHub Actions workflows:

- **build** — runs on every push and pull request: build + tests.
- **release** — pushing a tag `v*.*.*` automatically publishes separate self-contained single-file GUI and TUI builds for `linux-x64` and `win-x64` and attaches all four archives to a GitHub Release.

## License

MIT
