<p align="center"><img src="docs/logo.png" width="120" alt="OmnInk logo"></p>

<h1 align="center">OmnInk</h1>

<p align="center">
Simple on-screen annotation for Windows. Portable, no installer, no extra dependencies.<br>
<a href="#español">Leer en español</a>
</p>

<p align="center">
<a href="../../releases/latest"><b>⬇ Download the latest version (Releases)</b></a>
</p>

> **Just want to use it?** Do **not** use the green *Code → Download ZIP* button: that only gives you the source code.
> Go to **[Releases](../../releases/latest)** and download `OmnInk-x.y.z-portable.zip`.

<!-- Add a screenshot of the toolbar in action:  ![OmnInk](docs/screenshot.png) -->

## What is OmnInk?

OmnInk lets you draw, write and highlight on top of anything on your screen: presentations, videos, classes, demos. It is built on top of [ppInk](https://github.com/pubpub-zz/ppInk) (itself a fork of [gInk](https://github.com/geovens/gInk)), with a new interface and a trimmed-down set of tools.

## Features

- **Vertical "Dark Telemetry" toolbar**, drawn with a custom renderer. Dark and light themes and a configurable outline color.
- **Pens**: 6 configurable pens, including highlighter and dotted pen. Right click a pen to change its color quickly.
- **Shapes**: arrows (several head/tail types), lines, rectangles, ellipses, numbered tags, text and a set of minimalist stickers.
- **Eraser** and **pointer mode** (the toolbar stays visible; you collapse it only when you want).
- **Collapsible bar** that can snap to a corner or an edge.
- **Magnifier**: a zoom box under the cursor. `Alt + wheel` changes the zoom, `Shift + Alt + wheel` changes its size. Rectangular or circular.
- **Whiteboard / blackboard**: fill the screen with white or black to teach or present.
- **Screenshots**: capture, save and open the folder from the menu of the Undo button (right click or long press).
- **English and Spanish**, selectable in Settings.
- **Portable**: the folder holds only `OmnInk.exe` and a `config` folder.

## Install (portable)

1. Download `OmnInk-x.y.z-portable.zip` from **[Releases](../../releases/latest)**.
2. **Before extracting**: right click the ZIP → *Properties* → check **Unblock** → OK.
   (Windows blocks files downloaded from the Internet and the program can't start otherwise. If you forgot, run in PowerShell: `Get-ChildItem -Path 'C:\path\to\OmnInk' -Recurse | Unblock-File`.)
3. Extract it anywhere (for example `D:\OmnInk`) and run `OmnInk.exe`.

**Requirements**: Windows 10 (version 2004 / build 19041 or newer recommended) and .NET Framework 4.8, which already ships with Windows 10 and 11.

## Quick start

- Start drawing: tray icon → *Draw*, or the global hotkey `Ctrl + Alt + G`.
- Left click on a tool to use it. Buttons with a submenu open it on right click or long press.
- Settings (language, theme, outline color, pens, hotkeys, magnifier): tray icon → *Settings…* or the gear in the Undo menu.
- All settings live in the `config` folder (`config.ini`, `pens.ini`, `hotkeys.ini`). Delete the folder contents to go back to defaults.

## Build from source

Open `ppInk.sln` in Visual Studio 2022 (with the .NET Framework 4.8 targeting pack), choose **Release | x64** and build. The project references `Microsoft.Ink.dll` and the Cyotek color picker from the `ppInk` folder.
The portable layout (exe + `config`) is assembled by hand: copy the contents of `ppInk/` (except the `.dll` that the exe doesn't need next to it) into a `config` folder next to the exe.

> The official releases are compiled with the Roslyn C# compiler against the .NET Framework 4.8 reference assemblies (`ppInkSmall` build, without the REST/OBS modules). Compiling with Visual Studio should give the same program, but if you hit a problem, please open an issue.

## Project layout

| Folder | Content |
|---|---|
| `src/` | C# source code (WinForms, .NET Framework 4.8) |
| `src/Telemetry/` | OmnInk's new interface: toolbar, settings window, icons, magnifier |
| `ppInk/` | Runtime files: default configuration, languages, images, libraries |
| `extra_doc/` | Original ppInk documentation |

## Credits and license

- **OmnInk** by [josekyubi](https://github.com/josekyubi).
- Based on **[ppInk](https://github.com/pubpub-zz/ppInk)** by pubpub-zz, which is a fork of **[gInk](https://github.com/geovens/gInk)** by Weizhi Nai. Thank you both.
- Released under the **MIT license** (see [`LICENSE`](LICENSE)). The original ppInk documentation is kept in [`extra_doc/README-ppInk-original.md`](extra_doc/README-ppInk-original.md).

---

<a id="español"></a>

# OmnInk (español)

Anotaciones en pantalla para Windows, simples y portátiles: sin instalador y sin dependencias extra.

> **¿Solo quieres usarlo?** No uses el botón verde *Code → Download ZIP*: solo descarga el código fuente.
> Entra a **[Releases](../../releases/latest)** y descarga `OmnInk-x.y.z-portable.zip`.

## Instalación (portátil)

1. Descarga `OmnInk-x.y.z-portable.zip` desde **[Releases](../../releases/latest)**.
2. **Antes de descomprimir**: clic derecho en el ZIP → *Propiedades* → marca **Desbloquear** → Aceptar.
   (Windows bloquea los archivos descargados de Internet y el programa no arranca. Si lo olvidaste, en PowerShell: `Get-ChildItem -Path 'C:\ruta\OmnInk' -Recurse | Unblock-File`.)
3. Descomprime en cualquier carpeta (por ejemplo `D:\OmnInk`) y ejecuta `OmnInk.exe`.

**Requisitos**: Windows 10 (se recomienda la versión 2004, compilación 19041, o superior) y .NET Framework 4.8, que ya viene con Windows 10 y 11.

## Uso rápido

- Empezar a dibujar: icono de la bandeja → *Draw*, o el atajo global `Ctrl + Alt + G`.
- Clic izquierdo para usar una herramienta. Los botones con submenú lo abren con clic derecho o manteniendo presionado.
- Lupa: `Alt + rueda` cambia el zoom y `Shift + Alt + rueda` cambia el tamaño.
- Ajustes (idioma, tema, color del contorno, lápices, atajos, lupa): icono de la bandeja → *Settings…* o el engrane del menú de Deshacer.
- Toda la configuración está en la carpeta `config`.

## Créditos y licencia

- **OmnInk** por [josekyubi](https://github.com/josekyubi).
- Basado en **[ppInk](https://github.com/pubpub-zz/ppInk)** de pubpub-zz, que a su vez es una bifurcación de **[gInk](https://github.com/geovens/gInk)** de Weizhi Nai.
- Licencia **MIT** (ver [`LICENSE`](LICENSE)).
