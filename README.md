# FaceTrack Splash Screen (VB.NET / WinForms)

A pixel-close recreation of the "FaceTrack – Attendance OS" biometric
loading screen, built with plain VB.NET + WinForms (no images needed —
everything is drawn with GDI+).

## Files
- `FaceTrackSplash.vbproj` — SDK-style project file (.NET 8, WinForms)
- `Program.vb` — application entry point
- `SplashForm.vb` — the splash screen itself (background grid, glowing
  teal face-scan icon, title/subtitle, animated progress bar, status
  text, version tag)

## Requirements
- Windows (WinForms only runs on Windows)
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- VS Code with the **C# Dev Kit** / **.NET install tool** extensions
  (they also drive VB.NET builds), or just the `dotnet` CLI

## Run it
1. Open the `FaceTrackSplash` folder in VS Code.
2. Open a terminal in that folder and run:
   ```
   dotnet run
   ```
3. A borderless full window will appear with the animated splash
   screen. Press **Esc** to close it.

## Customize
- Colors are defined as named constants near the top of `SplashForm.vb`
  (`ColorTeal`, `ColorBackTop`, `ColorTitle`, etc.) — tweak those to
  restyle the whole screen.
- `statusMessages` (array) controls the rotating "Loading..." captions.
- The progress bar fills automatically via a `Timer`; change
  `progressTimer.Interval` to speed up/slow down the animation.
- To use this as a real splash screen before your main app loads,
  show `SplashForm` first, do your startup work on a background task,
  then call `Application.Run(New MainForm())` once ready.
