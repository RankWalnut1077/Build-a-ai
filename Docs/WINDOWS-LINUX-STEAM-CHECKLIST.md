# Build a Ai – Windows-, Linux- und Steam-Checkliste

Diese Liste ist der Release-Plan. Ein Haken bedeutet erst dann „fertig“, wenn der jeweilige Test dokumentiert und erfolgreich ist.

## A. Unity-Projekt

- [ ] Projekt mit exakt der Version aus `ProjectSettings/ProjectVersion.txt` öffnen.
- [ ] Alle C#-Compilerfehler beseitigen.
- [ ] Unity Console auf Fehler und wiederkehrende Warnungen prüfen.
- [ ] `Build a Ai/Validate Project` ausführen.
- [ ] URP-Assets und Render-Pipeline-Einstellungen prüfen.
- [ ] Input-System und Eingabebelegung testen.
- [ ] Szenen, Prefabs, Materialien, Texturen, Audio und ScriptableObjects vollständig einchecken.
- [ ] Alle verwendeten Asset-Lizenzen dokumentieren.
- [ ] Produktname exakt `Build a Ai`, eindeutige Company-/Publisher-Angabe und Versionsnummer setzen.
- [ ] Einstellungen für Auflösung, Vollbild/Fenster, VSync, Grafikqualität und Sprache testen.
- [ ] Speichern/Laden, Autosave, beschädigte Saves und Save-Migration testen.

## B. Windows x64

- [ ] Windows Build Support im Unity Hub installieren.
- [ ] Build Profile: Windows, x86_64.
- [ ] Grafik-API mindestens Direct3D 11; Vulkan optional testen.
- [ ] Build erstellen und gesamtes Build-Verzeichnis verpacken (nicht nur die EXE).
- [ ] Auf sauberem Windows-10/11-x64-System testen.
- [ ] Start, Beenden, Audio, Auflösung, Eingabe, Save/Load und Logs testen.
- [ ] Test ohne Unity Editor und ohne Entwicklungswerkzeuge durchführen.
- [ ] Virenschutz-/SmartScreen-Verhalten und Signierung vor Release prüfen.

## C. Linux x86_64

- [ ] Linux Build Support im Unity Hub installieren bzw. Unitys Linux-Toolchain bereitstellen.
- [ ] Build Profile: Linux, x86_64.
- [ ] Grafik-API Vulkan und OpenGL auf unterstützter Hardware testen.
- [ ] Gesamtes Build-Verzeichnis verpacken und ausführbares Startskript beilegen.
- [ ] Auf einer sauberen unterstützten Linux-Distribution testen.
- [ ] Ausführungsrechte, Audio, Controller, Fenster/Vollbild, Save/Load und Logs testen.
- [ ] Abhängigkeiten prüfen; keine Dateien aus dem Windows-Build in den Linux-Depot kopieren.

## D. Gleiche Spielversion auf Windows und Linux

- [ ] Gleiche Spielversion, Netzwerkprotokoll-Version und Datenformat verwenden.
- [ ] Keine plattformabhängigen Pfade oder Dateinamen im Save-Format.
- [ ] Alle Netzwerkdaten mit stabilen IDs statt Unity-Instanz-IDs übertragen.
- [ ] Windows-Host + Linux-Client testen.
- [ ] Linux-Host + Windows-Client testen.
- [ ] Join während des Spiels, Disconnect, Rejoin, Host-Verlust und Versionskonflikt testen.
- [ ] Latenz, Paketverlust, doppelte Aktionen und ungültige Client-Anfragen testen.
- [ ] Serverautorität für Ressourcen, Inventar, Bauen, Strom, Wasser und Terraforming erzwingen.

## E. Steamworks

- [ ] Steamworks-Partnerkonto und App-Einrichtung durch berechtigten Publisher abschließen.
- [ ] App-ID und getrennte Windows-/Linux-Depot-IDs in Steamworks anlegen.
- [ ] Steamworks SDK/Steamworks.NET und eine kompatible Multiplayer-Transportlösung festlegen.
- [ ] SteamAPI initialisieren, Callbacks pumpen und bei Spielende sauber herunterfahren.
- [ ] Lobby erstellen, privat/für Freunde/öffentlich setzen, Lobby finden und beitreten.
- [ ] Steam-Einladungen und Overlay testen.
- [ ] Steam-API-Namen für Achievements in Steamworks anlegen und mit dem Spielcode abgleichen.
- [ ] Steam Cloud-Dateimuster, Größenlimits, Konfliktlösung und Offline-Fallback konfigurieren.
- [ ] Steamworks-Features mit Steam-Client und Test-App testen; lokale Dummy-Tests reichen nicht.
- [ ] SteamPipe-Builds zuerst auf einer privaten Beta-Branch testen.
- [ ] Erst nach bestandenem QA auf die öffentliche Branch setzen.

## F. Steam Store und Veröffentlichung

- [ ] Store-Seite: Titel, Kurzbeschreibung, Beschreibung, Tags, Alters-/Inhaltsangaben.
- [ ] Kapselbilder, Bibliotheksgrafiken, Screenshots und ggf. Trailer in geforderten Formaten.
- [ ] Systemanforderungen und unterstützte Sprachen eintragen.
- [ ] Datenschutz-/Supportinformationen und Kontaktadresse bereitstellen.
- [ ] Build auf privater Branch hochladen und Steam-Installations-/Update-Prozess prüfen.
- [ ] Controller-Unterstützung, Steam Overlay, Cloud und Achievements prüfen.
- [ ] Release-Checkliste von Steamworks vollständig durchgehen.
- [ ] Publisher erledigt alle Steamworks-Vertrags-, Identitäts-, Steuer- und Zahlungsanforderungen.

## G. Mindest-Abnahmetest

Ein Release ist erst freigabefähig, wenn:
1. Windows startet und spielt ohne Editor.
2. Linux startet und spielt ohne Editor.
3. Beide Plattformen können in derselben Steam-Lobby zusammenspielen.
4. Welt, Inventar und Bauaktionen bleiben auf allen Clients konsistent.
5. Speichern/Laden und Steam Cloud funktionieren mit Konflikt- und Offline-Fällen.
6. Achievements werden korrekt freigeschaltet und im Steam-Profil angezeigt.
7. Keine kritischen Abstürze, Datenverluste oder Blocker in den Release-Logs stehen.

## Was aktuell im Repository vorhanden ist

- Windows-/Linux-Build-Workflow und Startskripte für Testpakete.
- Unity Build-Pipeline und Projekt-Preflight-Validator.
- Lokaler versionierter JSON-Spielstand und Prototyp-Migration.
- Lokaler Achievement-Fortschritt und Steam-Achievement-Hook.
- Plattformneutrale Multiplayer-Verträge, noch kein verbundenes Netzwerk.
- SteamPipe-Beispieldateien mit Platzhaltern.

## Was noch externe Einrichtung oder echte Tests braucht

- Unity-Lizenz als GitHub Actions Secret.
- Steam App-ID, Depot-IDs, Steamworks Partnerkonto und SteamPipe-Zugang.
- Steamworks.NET/SteamAPI-Integration und Multiplayer-Transport.
- Echte Steam-Lobby-/P2P-/Crossplay-Tests auf Windows und Linux.
- Unity-Kompilierung, Windows-/Linux-Builds und Laufzeittests.
- Vollständige Spielinhalte, Assets, Balancing, QA und Store-Material.
