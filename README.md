# The Hut - Family Organizer

An open-source, local-first, tablet-first responsive family command center built with **C#**, **.NET 10**, and **Blazor WebAssembly (PWA)**.

## Live PWA Preview (GitHub Pages)
👉 **https://mattkaydev.github.io/The-Hut---Family-Organizer/**

Installable directly to your iPad, Android tablet, iPhone, or desktop via **"Add to Home Screen"**.

## Highlights
- **Tablet-First, Fully Responsive**: Built for a wall-mounted or countertop kitchen tablet first (with **Keep Screen Awake** Wake Lock + idle **Photo Frame Screensaver**), adapting cleanly to mobile phones and desktop monitors.
- **Family Calendar**: Week, Month, and Agenda views with color-coded family profiles, one-tap profile filters, recurring events, and upcoming event countdowns.
- **Hybrid Chore Engine (Skylight + Burrow)**: Daily kids' routines with **Star Rewards** + **Burrow-inspired Room Progress Gauges**, Recurring/One-Time/On-Demand tasks, Guilt-Free Overdues, and **Vacation Mode**.
- **Meals, Lists, Corkboard & Kitchen Timers**: Weekly meal planner with 1-tap push to shared Grocery/To-Do/Packing lists, sticky-note + finger-drawing Corkboard, and quick Kitchen Timers.
- **Photos & Weather**: Live Open-Meteo weather (no API key needed), direct photo uploads, Immich album connector, and full-screen Ken Burns photo frame.
- **Home-First Upgrade Path**: Start in Standalone PWA mode with 1-click JSON export/backup, then migrate seamlessly to `TheHut.Server` on **CasaOS / Raspberry Pi** for multi-device SignalR live sync and 2-way Google + Apple iCloud calendars.

## Local Development
```bash
dotnet run --project src/TheHut.Client
```
