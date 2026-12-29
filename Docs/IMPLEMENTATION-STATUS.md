# Build a Ai – Implementierungsstand

Diese Datei trennt vorhandenen Code von Funktionen, die erst nach Einbindung externer SDKs und Tests als fertig gelten dürfen.

## In diesem Schritt hinzugefügt
- `BuildAAiProjectValidator`: Unity-Menüpunkt **Build a Ai > Validate Project** und Pre-Build-Prüfung für Szene und Desktop-Einstellungen.
- Vollständige Windows-/Linux-/Steam-Abnahmecheckliste: `Docs/WINDOWS-LINUX-STEAM-CHECKLIST.md`.
- SteamPipe-Vorlagenerklärung: `Steam/Config/README.md`.

- `BuildAAiSaveService`: versionierte JSON-Saves, getrennte Slots, temporäre Datei und Backup-Kopie.
- `BuildAAiAchievementService`: lokale Achievement-Fortschritte, Ereignis und optionaler Steamworks.NET-Aufruf hinter Compile-Define.
- `BuildAAiNetworkContracts`: plattformneutrale Sitzungs-/Welt-Nachrichten und Versionsprüfung.
- `BuildAAiRecipe` / `BuildAAiInventory`: ScriptableObject-Rezepte und einfache Crafting-Logik.
- Diese Systeme sind Grundlagen. Sie sind noch nicht in allen UI-/Gameplay-Abläufen verdrahtet und wurden nicht durch Unity kompiliert.

## Noch nicht fertig

### Steamworks
- Steamworks.NET in Package Manager einbinden und Version pinnen.
- Steam App ID für lokale Tests konfigurieren (nicht als Release-Geheimnis behandeln).
- SteamAPI initialisieren, Callbacks pumpen und sauber herunterfahren.
- Lobby-Erstellung, Beitritt, Sichtbarkeit, Invite-Overlay und Fehlerfälle implementieren.
- Steam-API-Namen für Achievements in Steamworks anlegen.
- Cloud-Speicher über Steam Remote Storage mit Größen-/Versionsprüfung, Konfliktlösung und Offline-Fallback implementieren.

### Windows/Linux Crossplay
- Einheitliche Netcode-Version und Transport wählen.
- Steam Lobby/P2P Transport für beide Plattformen anbinden.
- NetworkManager, Player Prefabs und NetworkObject-Konfiguration anlegen.
- Autoritative Zuständigkeit für Inventar, Bauen, Ressourcen, Server, Wasser und Terraforming implementieren.
- Disconnect/Rejoin, Versionsabweichungen, Host-Verlust und Datenvalidierung testen.
- Windows-Host/Linux-Client und Linux-Host/Windows-Client auf echter Hardware testen.

### Vollständiges Spiel
- Vollständige Welt mit Biomen, Wasserflächen, Höhle, Mine, Wetter und Tageszyklus.
- Vollständiges Inventar, Werkbank, Rezepte, Baumenü, Stromnetz und Internet.
- Serverteile, Racks, Kühlung, KI-Training, Aufträge, Markt und Progression.
- UI/UX, Audio, Animationen, Controller-Unterstützung und Barrierefreiheit.
- Tutorial, mehrere Welten, robuste Save-Migration und QA.

## Manuelle Einrichtung

1. Unity 6000.0.38f1 öffnen und alle neuen C#-Dateien kompilieren lassen.
2. Fehler in der Console beheben, bevor Builds erstellt werden.
3. Steamworks.NET und Netcode/Transport erst nach Festlegung der konkreten Architektur integrieren.
4. Steamworks-Features mit einer eingerichteten Steam-App testen.
5. Beide Plattformen bauen und Crossplay mit zwei echten Geräten prüfen.

Keine Steam-Funktion darf als aktiv beworben werden, solange die Tests nicht erfolgreich sind.
