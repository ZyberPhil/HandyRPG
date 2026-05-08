# HandyRPG — Detaillierter Entwicklungsplan

Kurz: Schritt-für-Schritt Plan zur Umsetzung des Handyspiels basierend auf `Todo.jsx`.

## Übersicht
- Ziel: Laufbares Mobile-Action-Roguelite (Android, AAB, IL2CPP, ARM64)
- Zeitraum: MVP in 6–12 Wochen (einzelner Entwickler, Teilzeit)
- Branch-Strategy: `main` (stable) / `dev` (daily) / feature-branches

---

## 1. Projekt & Repo Setup
Ziel: Sauberes Repository, CI-Ready, Unity-Projekt konfiguriert.

- Aufgaben:
  - Git-Repo initialisieren, `.gitignore` (Unity), `README.md`, Lizenz.
  - Branch-Strategie dokumentieren.
  - Unity-Projekt mit URP (Mobile) anlegen oder konfigurieren.
- Wichtige Dateien: `README.md`, `ProjectSettings/`, `Packages/manifest.json`
- Zeit: 1–3 Stunden
- Abnahme: Repo enthält initialen Commit, `README.md` und `.gitignore`.

---

## 2. Unity Projektstruktur anlegen
Ziel: Ordnerstruktur wie in `Todo.jsx` erstellen, Standardschablonen anlegen.

- Aufgaben:
  - Legen: `Assets/_Game/{Scripts,ScriptableObjects,Prefabs,Scenes,Art,Audio}`
  - Platzhalter-Scene `Boot.unity` mit `ServiceLocator`-GameObject.
  - Commit der Struktur.
- Dateien: keine Code-Änderungen außer Boot-Scene placeholder
- Zeit: 1–2 Stunden
- Abnahme: Struktur vorhanden, Boot-Scene öffnet ohne Fehler.

---

## 3. ScriptableObjects implementieren
Ziel: Datenmodelle fertig (Character, Enemy, Item, Skill, SaveData).

- Aufgaben:
  - `CharacterData.cs`, `EnemyData.cs`, `ItemData.cs`, `SkillData.cs`, `SaveData.cs` (siehe `Todo.jsx`).
  - Erstelle 1 Beispiel-Asset pro Typ in `Assets/_Game/ScriptableObjects/`.
  - Unit/Runtime-Test: In einer Test-Scene die Werte anzeigen.
- Dateien: `Assets/_Game/Scripts/Data/CharacterData.cs` usw.
- Zeit: 4–8 Stunden
- Abnahme: Assets können im Editor erstellt und referenziert werden.

---

## 4. Core-Manager implementieren
Ziel: GameManager, SaveSystem, ServiceLocator, SceneLoader.

- Aufgaben:
  - `GameManager.cs` als Singleton mit States (MainMenu, InRun, Dead).
  - `SaveSystem.cs`: JSON + einfache XOR-Verschlüsselung, Backup-Datei.
  - `ServiceLocator.cs` für Manager-Lookups.
  - AutoSave Coroutine aus `GameManager` starten.
- Dateien: `Assets/_Game/Scripts/Core/GameManager.cs`, `SaveSystem.cs`, `ServiceLocator.cs`
- Zeit: 8–12 Stunden
- Abnahme: Save/Load roundtrip funktioniert, GameManager startet AutoSave.

---

## 5. Kampfsystem implementieren
Ziel: Funktionsfähige Player/Enemy-Kern-Mechaniken.

- Aufgaben:
  - `HealthComponent.cs`, `DamageSystem.cs` (Formeln & Crits), `PlayerStats.cs`.
  - `PlayerCombat.cs` mit BasicAttack, Skills; `EnemyBase.cs` & `EnemyAI.cs`.
  - Debug-Scene: Player + Dummy-Enemy, Visualisiere DamageNumbers.
- Dateien: `Assets/_Game/Scripts/Combat/*`
- Zeit: 10–20 Stunden
- Tests: Play-Mode Tests: Angreifen, Schaden, Tod, Loot-Drop-Aufruf.
- Abnahme: Player kann Gegner schlagen; Gegner kann sterben und LootDropper aufrufen.

---

## 6. Dungeon-Generator bauen
Ziel: Prozedurale Level-Layouts mit Room-Templates.

- Aufgaben:
  - `RoomTemplate.cs`, `GeneratedRoom.cs`, `DungeonGenerator.cs` (siehe `Todo.jsx`).
  - Erstelle 6–10 Test-Room-Prefabs (Platzhalter). 
  - Door/Exit-Verbindungen, Teleport-to-Start.
- Dateien: `Assets/_Game/Scripts/Dungeon/*`
- Zeit: 12–24 Stunden
- Tests: Generiere Floor, bewege Player durch Räume, check Connectivity.

---

## 7. UI & HUD erstellen
Ziel: Mobile-freundliches HUD, DeathScreen, Skill-Buttons.

- Aufgaben:
  - Canvas-Hierarchie wie in `Todo.jsx` umsetzen.
  - `HUDController.cs`, `DeathScreenUI.cs`, SkillSlotUI Components.
  - Animationen via DOTween für Feedback.
- Dateien: `Assets/_Game/Scripts/UI/*`, Prefabs unter `Assets/_Game/Prefabs/UI`
- Zeit: 8–16 Stunden
- Tests: UI skaliert auf 1080x1920, Buttons lösen Methoden aus.

---

## 8. Loot, Ökonomie & IAP
Ziel: Drop-, Pickup- und Währungssystem plus IAP-Stubs.

- Aufgaben:
  - `LootDropper`, `LootPickup`, `CurrencyManager` (Events + Save Integration).
  - Implementiere `IAPManager` mit Sandbox-Handling (Unity IAP).
  - Test: Loot-Drops geben Gold, Gold-UI updatet.
- Dateien: `Assets/_Game/Scripts/Economy/*`, `Monetization/*`
- Zeit: 10–18 Stunden
- Abnahme: Währung persistiert; Test-Käufe funktionieren in Sandbox.

---

## 9. Battle Pass & Progression
Ziel: BattlePass-Logik + UI mit Claim-Status.

- Aufgaben:
  - `BattlePassManager` (XP, Tiers, Claim-Logik), persist via `SaveData`.
  - BattlePass UI: ScrollView mit 30 Einträgen, Claim-Buttons.
- Dateien: `Assets/_Game/Scripts/Progression/*`, `Assets/_Game/Prefabs/UI/BattlePass` 
- Zeit: 8–14 Stunden
- Abnahme: XP erhöht Tier; Rewards können geclaimed und persistiert werden.

---

## 10. Firebase & GDPR integrieren
Ziel: Analytics + Remote Config nur nach Consent, Debugging möglich.

- Aufgaben:
  - Firebase SDK importieren, `FirebaseManager.cs` implementieren.
  - `GDPRConsentManager` + ConsentUI vor Ads/Analytics.
  - RemoteConfig-Parameter definieren (siehe `Todo.jsx`).
- Dateien: `Assets/_Game/Scripts/Data/FirebaseManager.cs`, `GDPRConsentManager.cs`
- Zeit: 6–12 Stunden (inkl. Firebase-Konsole Setup)
- Abnahme: Events senden nach Consent, Remote Config Werte werden geladen.

---

## 11. Art- und Audio-Pipeline
Ziel: Repeatable workflow für Sprites, Tilesets, SFX & Musik.

- Aufgaben:
  - Asset-Prompts from `Todo.jsx`, generiere/iteriere Assets, finalisiere in Aseprite.
  - Importiere und erstelle Sprite-Atlases, AudioClips, Music Loops.
- Dateien: `Assets/Art/*`, `Assets/Audio/*`
- Zeit: variabel (extern) — initial 1–2 Tage für core assets
- Abnahme: Player & 5 Enemy Sprites + Tileset + 5 SFX vorhanden.

---

## 12. Testing auf Geräten
Ziel: Stabilität, Performance, FTUE und Compliance testen.

- Aufgaben:
  - Test-Plan abarbeiten: FTUE, Controls, Ads Consent, IAP, Memory, Battery.
  - Test auf min 3 Android-Geräten (versch. API/SoCs).
  - Sammle Crash-Logs, Performance-Traces.
- Zeit: 1–3 Tage iterativ
- Abnahme: Crash-Rate < 1% in internen Tests; FTUE funktioniert.

---

## 13. Build & Play-Store Release
Ziel: Release-fähiger AAB, rechtliche Texte, Screenshots.

- Aufgaben:
  - Keystore erstellen, Target API 34, IL2CPP, ARM64, Build AAB.
  - Play Store Eintrag (DE), Datenschutzerklärung, Screenshots, Content Rating.
- Zeit: 1–2 Tage
- Abnahme: AAB hochladbar, Store-Listing komplett.

---

## 14. Monitoring & Iteration
Ziel: KPIs tracken, schneller Hotfix-Zyklus

- Aufgaben:
  - Firebase KPIs (D1, D7, IAP Conversion), Crash-Reporting konfigurieren.
  - Plane 1st-week hotfixes + telemetry-driven improvements.
- Zeit: laufend

---

## Nächste Schritte (konkret)
1. Review: Willst du, dass ich die Datei commite und einen ersten Feature-Branch `feature/data-models` anlege?  
2. Ich kann sofort `CharacterData.cs` und `EnemyData.cs` in `Assets/_Game/Scripts/Data/` anlegen (Beispielimplementierung).

---
Datei: [DEVELOPMENT_PLAN.md](DEVELOPMENT_PLAN.md)
