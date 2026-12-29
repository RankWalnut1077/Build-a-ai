# Manuelle Einrichtung, Test-Builds und SteamPipe

Diese Anleitung ergänzt die GitHub-Actions-Workflows. Sie ist eine Checkliste für den Projektbesitzer. Die Steam-Veröffentlichung wird erst möglich, wenn Steamworks-App und Depot-IDs angelegt und die Platzhalter in den VDF-Dateien ersetzt wurden.

## A. Einmalige Unity-Einrichtung

1. Installiere Unity Hub auf einem Windows-PC oder Linux-PC.
2. Melde dich mit deinem Unity-Konto an.
3. Installiere exakt Unity Editor **6000.0.38f1**.
4. Wähle bei den Modulen mindestens **Windows Build Support** und **Linux Build Support** (Mono für die vorhandene Pipeline; falls später IL2CPP gewählt wird, müssen passende IL2CPP-Module installiert sein).
5. Öffne in Unity Hub den Ordner `Build-a-ai/Build-a-ai` aus diesem Repository.
6. Warte, bis Unity alle Pakete importiert und C# kompiliert hat. Prüfe das Console-Fenster auf Fehler.
7. Öffne die Szene `Assets/_Game/Scenes/Game/Prototype.unity` und drücke Play.

## B. GitHub Secrets für Test-Builds

Öffne im Repository **Settings → Secrets and variables → Actions** und lege die drei Secrets an, die GameCI für den verwendeten Unity-Personal-Lizenzweg benötigt:

- `UNITY_LICENSE` – vollständiger Inhalt deiner Unity-Lizenzdatei `Unity_lic.ulf`
- `UNITY_EMAIL` – E-Mail des Unity-Kontos
- `UNITY_PASSWORD` – Passwort des Unity-Kontos

Die Lizenzdatei wird in Unity Hub auf einem Computer erzeugt. Die genauen Schritte hängen von deiner Lizenzart ab; folge der offiziellen [GameCI Activation-Anleitung](https://game.ci/docs/github/activation/). Zugangsdaten ausschließlich in GitHub Secrets eingeben. Niemals in Quellcode, Screenshots, Issues oder Chatnachrichten einfügen.

## C. Windows- und Linux-Test-ZIPs erzeugen

1. Öffne den Tab **Actions**.
2. Wähle **Desktop Builds (Windows + Linux)**.
3. Tippe auf **Run workflow**.
4. Warte, bis beide Jobs erfolgreich (grün) beendet wurden.
5. Öffne den Lauf und lade beide Artefakte herunter:
   - `Build-a-Ai-Windows`
   - `Build-a-Ai-Linux`
6. Windows-ZIP auf einem echten Windows-10/11-x64-PC entpacken und starten.
7. Linux-ZIP auf einer unterstützten x86_64-Linux-Distribution entpacken. Falls das Spiel-Binary nicht ausführbar ist, im Terminal im Spielordner `chmod +x "Build a Ai.x86_64"` ausführen und danach starten.
8. Beide Tests dokumentieren: Start, Auflösung, Audio, Speichern/Laden, Beenden, Logs und Abstürze.

Ein erfolgreicher CI-Build beweist nicht, dass die Programme auf jedem Rechner funktionieren. Die ZIP-Dateien sind Test-Builds des aktuellen Prototyps, keine fertige Steam-Version.

## D. Steamworks und SteamPipe manuell vorbereiten

Steam-Veröffentlichung setzt ein Steamworks-Partnerkonto und eine konfigurierte App voraus. Konto-/Vertrags-, Identitäts-, Steuer- und Zahlungsangaben müssen vom rechtlich zuständigen Erwachsenen bzw. Publisher korrekt erledigt werden. Verwende keine fremden Konten und teile keine Zugangsdaten.

1. Im Steamworks-Partnerportal eine App für **Build a Ai** anlegen.
2. Die App-ID notieren.
3. Unter **SteamPipe → Depots** zwei Depots anlegen:
   - Windows 64-bit
   - Linux 64-bit
4. Die erzeugten Depot-IDs in die drei VDF-Vorlagen unter `Steam/Config/` eintragen.
5. In Steamworks unter **Installation → Launch Options** je eine Startoption einrichten:
   - Windows: `Windows/Build a Ai.exe`
   - Linux: `Linux/Build a Ai.x86_64`
6. Unter Associated Packages sicherstellen, dass beide Depots im passenden Paket enthalten sind.
7. Steamworks SDK auf einem Upload-Rechner herunterladen und den Ordner `tools/ContentBuilder` verwenden.
8. Die Windows- und Linux-Build-Inhalte in die passenden Depot-Content-Ordner kopieren.
9. Die App- und Depot-VDF-Dateien in `ContentBuilder/scripts` ablegen und die IDs eintragen.
10. Mit SteamCMD einen privaten Test-Build hochladen und in Steamworks einer Passwort-geschützten Beta-Branch zuweisen.
11. Installieren und testen, ob Steam die richtige Plattformversion startet.
12. Erst nach QA, Store-Freigabe und allen Valve-Prüfschritten veröffentlichen.

Offizielle Dokumentation: [SteamPipe – Hochladen auf Steam](https://partner.steamgames.com/doc/sdk/uploading?l=german).

## E. VDF-Vorlagen in diesem Repository

Die Vorlagen liegen unter `Steam/Config/`:

- `app_build.vdf.example`
- `depot_build_windows.vdf.example`
- `depot_build_linux.vdf.example`

Sie enthalten absichtlich Platzhalter wie `<STEAM_APP_ID>` und `<WINDOWS_DEPOT_ID>`. Diese müssen durch die tatsächlichen IDs aus deinem Steamworks-Partnerportal ersetzt werden. Die Vorlagen sind noch keine uploadfertige Konfiguration.

## F. Crossplay-Freigabe

Der aktuelle Code enthält noch keine Steam-Lobby- oder Netzwerk-Implementierung. Vor dem gemeinsamen Spielen müssen Steam-Authentifizierung, Lobbys, Transport, Host/Client, Synchronisierung von Welt/Inventar/Bauten, Versionsprüfung und Wiederverbindung entwickelt werden.

Pflichttests:
- Windows-Host + Linux-Client
- Linux-Host + Windows-Client
- zwei Windows-Spieler
- zwei Linux-Spieler
- Beitritt per Einladung und Lobby
- Host verlässt die Sitzung
- Verbindungsabbruch und erneuter Beitritt
- Speichern/Laden einer gemeinsam veränderten Welt

Erst wenn diese Tests erfolgreich sind, darf Windows/Linux-Crossplay als verfügbar bezeichnet werden.
