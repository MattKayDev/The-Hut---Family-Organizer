# 🏡 The Hut — Family Organizer

An open-source, self-hostable, **tablet-first** family command center built with **C#**, **.NET 10**, **Blazor WebAssembly (PWA)**, **ASP.NET Core + SQLite + SignalR**, and **.NET MAUI Blazor Hybrid (Android Tablet Kiosk)**.

Designed as a subscription-free, privacy-respecting alternative to commercial wall calendars (like Skylight), combining the best ideas from **Skylight**, **Burrow**, **NetworkChuck's *The Burrow***, and **OpenSky** — all in one unified responsive app that scales from a wall-mounted tablet to your iPhone/Android phone and desktop PC.

---

## 🚀 Try It or Install It Now

| Platform | How to Get Started |
| :--- | :--- |
| **🌐 Live Web PWA (GitHub Pages)** | **[Open The Hut PWA →](https://mattkaydev.github.io/The-Hut---Family-Organizer/)** *(Tap "Add to Home Screen" on iPad/iPhone/Android)* |
| **📱 Android Tablet App (APK + Immersive Kiosk Mode)** | **[Download Latest Android APK →](https://github.com/MattKayDev/The-Hut---Family-Organizer/releases/latest)** |
| **🏠 CasaOS / Docker Home Server (Live Multi-Device Sync)** | Import [`docker/docker-compose.casaos.yml`](docker/docker-compose.casaos.yml) — auto-updates via Watchtower from `ghcr.io/mattkaydev/the-hut:latest` |

---

## 📸 Screenshots

### Today Dashboard (Tablet-First — Warm Hut)
![Today Dashboard — Warm Hut](docs/screenshots/dashboard-warm.png)

### Full Themes — 🎄 Christmas & 🦉 Wizarding (Harry Potter)
| 🎄 Christmas (Pixel Snow, Garland & Winter Village) | 🦉 Wizarding (Floating Candles, Parchment & Marauder's Map) |
| :---: | :---: |
| ![Christmas Theme](docs/screenshots/dashboard-christmas.png) | ![Wizarding Theme](docs/screenshots/dashboard-wizarding.png) |

### 🧒 Toddler & Kids Mode (Picture Chores, Voice Praise & Drawing Pad) & 💡 Smart Home (Tapo + Home Assistant)
| 🧒 Kids Mode | 💡 Smart Home (Tapo & Home Assistant) |
| :---: | :---: |
| ![Kids Mode](docs/screenshots/kids-mode.png) | ![Smart Home](docs/screenshots/smarthome.png) |

### 📱 Responsive Mobile Phone View
<p align="center">
  <img src="docs/screenshots/mobile-view.png" alt="Mobile View" width="320" />
</p>

---

## ✨ Key Features

* **📅 Family Calendar & Countdowns:** Week, Month, and Agenda views with color-coded family profiles, one-tap profile filters, recurring events, and upcoming countdown cards.
* **✅ Hybrid Chore Engine (Skylight + Burrow):**
  * **By Person** daily routines + **⭐ Reward Shop** (with Parent-PIN-protected reward creation & "Not Enough Points" popups).
  * **By Room** progress gauges, **Recurring / One-Time / On-Demand** cadences, guilt-free overdues, and **✈️ Vacation Mode**.
  * Smooth **slide-away & collapse** animations when ticking off chores and list items.
* **🧒 Toddler & Kids Mode:** Giant picture chore cards (no reading required!), happy chime + spoken voice praise, visual reward progress bars, **🎨 Draw & Play** finger-drawing pad (pin artwork straight to the Corkboard!), and **Parent-PIN-locked exit**.
* **🍽️ Meals, Dinner Spinner & Live Shared Lists:** 7-day meal planner, **🎰 Spin for Dinner** family favorite wheel, 1-tap push ingredients → Grocery List, plus To-Do & Packing lists.
* **📌 Family Corkboard & Kitchen Timers:** Sticky notes, finger-drawing doodle pad, and multi-timer kitchen bar.
* **💡 Smart Home (TP-Link Tapo & Home Assistant):** Room-grouped lights, dimmers, switches, plugs, security cameras (tap to fullscreen), and a 30-second **🚪 Doorbell / Person-Alert Pop-Up**.
* **🖼️ Photo Frame & Living Screensaver:** Direct mobile photo uploads, **Immich** album sync, idle Ken Burns screensaver with clock/weather/Up Next, and **🌙 Quiet Hours Night Clock**.
* **✨ AI Family Assistant ("Ask Hut") & Magic Import:** Powered by **Google Gemini** (no Google sign-in required — just a free API key from Google AI Studio, supporting chat, voice input, and **📷 flyer/shopping list photo scanning**) or optional **Local Ollama** / Built-In Offline Helper.
* **🎨 8 Color Schemes + 7 Full Themes:** Warm Hut, Nordic Light, Cozy Dark, Pine Forest, Coastal Ocean, Calm Lavender, OLED Midnight, Golden Sunset + **🎄 Christmas**, **🦉 Wizarding**, **🎃 Halloween**, **🐣 Easter**, **💘 Valentine's**, **☀️ Summer**, and **🍂 Autumn**.
* **🔒 Privacy & Ownership:** **👑 Hut Owner** PIN protection for Settings, **Per-Person PINs** so adults can keep **🎁 Private Gift Ideas** hidden from each other, **Home Screen Member Filter & Widget Customizer**, and **🧩 Optional Features** toggles.
* **🔄 First-Time Onboarding & 1-Tap Updates:** Choose **Demo Mode** (with 1-tap Exit Demo) or **Start My Own Hut** (with Quick Guide), plus **🔄 Check for Updates** in Settings.

---

## 🏠 Deploying to CasaOS (With Automatic Updates)

1. In **CasaOS**, open **App Store → Custom Install → Import** (top-right).
2. Paste [`docker/docker-compose.casaos.yml`](docker/docker-compose.casaos.yml) and click **Submit**.
3. Open **`http://<your-casaos-ip>:8088`** on your wall tablet, iPhone, and desktop — all devices stay in sync live via **SQLite + SignalR**.
4. **Automatic Updates:** Watchtower is included in the Compose file and checks `ghcr.io/mattkaydev/the-hut:latest` every 5 minutes, updating the container automatically while keeping `/DATA/AppData/the-hut/thehut.db` intact.

### Connecting the Android Tablet APK to Your CasaOS Server
1. Download **`TheHut-Android-Latest.apk`** from [GitHub Releases](https://github.com/MattKayDev/The-Hut---Family-Organizer/releases/latest) on your Android tablet and install it.
2. Open **The Hut** — **Android Immersive Kiosk Mode** (hides Home, Back & Notification bars + keeps the screen awake) turns on automatically.
3. Go to **Settings → 💾 Updates & Backup → 🏠 CasaOS / Home Server Connection**, enter `http://<your-casaos-ip>:8088`, and tap **Save & Connect** for live multi-device sync!

---

## 💻 Local Development & E2E Testing

```bash
# Run the full ASP.NET Core Server (SQLite + SignalR + Blazor WASM)
dotnet run --project src/TheHut.Server

# Or run the Standalone Blazor WASM PWA directly
dotnet run --project src/TheHut.Client

# Run Playwright E2E test suite
cd tests/e2e && npm install && npm test
```

## Architecture
```text
TheHut.slnx
├── src/
│   ├── TheHut.Shared/   # Domain models (HouseholdId-scoped), abstractions, demo data
│   ├── TheHut.UI/       # Shared Razor Class Library (used by Web PWA & Android MAUI)
│   ├── TheHut.Client/   # Blazor WebAssembly PWA host (GitHub Pages & CasaOS frontend)
│   ├── TheHut.Server/   # ASP.NET Core host, SQLite WAL DB, SignalR live sync hub
│   └── TheHut.Maui/     # .NET 10 MAUI Blazor Hybrid Android app + Immersive Kiosk Mode
├── docker/              # Multi-arch Dockerfile (amd64 + arm64), CasaOS & standard Compose
├── tests/e2e/           # Playwright E2E test suite & screenshot generator
└── .github/workflows/   # Automated GitHub Pages, GHCR Multi-Arch Docker & Android APK Releases
```
