# Epic Seven · Secret Shop Automation

> 🇺🇸 **English** | 🇧🇷 [Leia em Português (PT-BR)](README.pt-BR.md)

A lightweight, native Windows desktop application (**C# / WPF**) that automates refreshing Garo's **Secret Shop** in **Epic Seven** (PC Client) and automatically purchases **Covenant Bookmarks** and **Mystic Medals** — with full support for both **English (`EN`)** and **Portuguese (`PT-BR`)** game clients.

<p align="center">
  <img src="assets/preview.png" alt="Epic Seven Secret Shop Automation Preview (EN)" width="440" />
</p>

## Features

- **Bilingual UI (`PT` / `EN`) + Auto Game Language Detection:** switch the app interface between English and Portuguese with one click, and the engine automatically detects whether Epic Seven is running in English (`Secret Shop`) or Portuguese (`Loja Secreta`).
- **Single Standalone `.exe` (Dark UI):** modern C# WPF desktop app with zero external dependencies or installers required.
- **100% In-Memory Native Windows OCR:** uses Windows' built-in WinRT OCR (`en-US` / `pt-BR`) directly in memory — no temporary screenshot files written to disk.
- **Strict Anti-Gear Safety Checks:**
  - Never buys by price alone (since Level 55/70 gear can also cost `280,000` Gold).
  - Requires **exact item name + exact price** (`184,000` for Covenant Bookmarks, `280,000` for Mystic Medals) or **Summon category + exact price**.
  - Double-checks the confirmation popup text before clicking Buy and automatically clicks **Cancel** if any equipment/hero attributes appear.
  - Accurately distinguishes active (`1/1`) vs. already-purchased (`0/1`) dimmed buttons by brightness and color ratio.
- **Flexible Limits:** set any Skystone budget, use quick presets (`30`, `300`, `900`, `3000`), or run in **Continuous Mode** until stopped.
- **Live Dashboard:** tracks Refreshes, Skystones spent, Covenant Bookmarks (`+5`), Mystic Medals (`+50`), progress bar, real-time color-coded log, and an **Always on Top (`📌`)** toggle.
- **Built-in Safeguards:**
  - Startup scroll check stops immediately with zero retries if input appears blocked (e.g., STOVE Shield).
  - Instant emergency stop by holding **`ESC`** or clicking outside the game window.
  - Automatically stops when Gold or Skystones run low.

## Download

Download the ready-to-run executable (`EpicSeven_LojaSecreta.exe`) from the **[Releases](../../releases)** page.

## Requirements

- Windows 10 or Windows 11 (64-bit)
- Windows OCR language pack matching your game language (`English (United States)` or `Português (Brasil)`)
- **Epic Seven** PC Client in **English** or **Portuguese**, open on the **Secret Shop** screen

## How to Use

1. Open **Epic Seven** and navigate to the **Secret Shop**.
2. Run `EpicSeven_LojaSecreta.exe` (Windows will prompt for Administrator permission via UAC so the app can interact with the elevated game window).
3. Choose your Skystone limit (or check **Continuous mode**) and select the items to buy.
4. Click **▶ Start Automation** and avoid moving the mouse while it runs.
5. To stop at any time, hold **`ESC`** or click outside the Epic Seven window.

## Building from Source

No Visual Studio or external SDK is required — Windows already includes the .NET Framework 4.x `csc.exe` compiler:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

The compiled executable will be created at `dist\EpicSeven_LojaSecreta.exe`.

## Disclaimer

This project is provided for educational and personal convenience purposes only. Using automation tools or macros may violate the game's Terms of Service — use at your own risk.
