# Windows + Linux, Steam und Crossplay

## Zielplattformen

Build a Ai soll als 64-Bit-Desktop-Spiel für Windows und Linux erscheinen. Beide Plattformen sollen dieselbe Spielversion und dieselben Multiplayer-Regeln verwenden. Ein Windows-Spieler soll einer Steam-Lobby eines Linux-Spielers beitreten können und umgekehrt.

Unity unterstützt eigenständige Linux-Player. Für einen Linux-Build wird in diesem Projekt `StandaloneLinux64` verwendet. Siehe die [Unity-Linux-Dokumentation](https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/linux).

## Automatische Test-Builds

Der GitHub-Workflow `.github/workflows/desktop-build.yml` baut Windows und Linux getrennt und lädt zwei ZIP-Artefakte hoch:

- `Build-a-Ai-Windows`
- `Build-a-Ai-Linux`

So startest du ihn:

1. Öffne das Repository auf GitHub.
2. Tippe auf **Actions**.
3. Wähle **Desktop Builds (Windows + Linux)**.
4. Tippe auf **Run workflow**.
5. Warte, bis beide Jobs grün abgeschlossen sind.
6. Öffne den Lauf und lade unter **Artifacts** die beiden ZIP-Dateien herunter.

Die ZIPs sind Test-Builds des aktuellen Prototyps. Sie wurden durch das Anlegen des Workflows nicht automatisch erstellt oder auf echten Windows-/Linux-Geräten getestet.

## Benötigte GitHub Secrets für Unity Personal

GameCI verlangt bei einer Personal-Lizenz diese drei Repository Secrets:

- `UNITY_LICENSE`: vollständiger Inhalt der Unity-Datei `Unity_lic.ulf`
- `UNITY_EMAIL`: E-Mail-Adresse des Unity-Kontos
- `UNITY_PASSWORD`: Passwort des Unity-Kontos

**Diese Werte niemals in den Quellcode, in Issues, in Screenshots oder in Chat-Nachrichten schreiben.** Nur in GitHub unter **Settings → Secrets and variables → Actions → New repository secret** eintragen. Das Passwort nicht an andere Personen weitergeben.

### Lizenzdatei erzeugen

Die Lizenzdatei muss einmal mit Unity Hub auf einem Computer erzeugt werden. Nur mit dem Handy lässt sich die Datei normalerweise nicht aus Unity Hub exportieren.

1. Auf einem Windows-PC, Mac oder Linux-PC Unity Hub installieren und mit dem eigenen Unity-Konto anmelden.
2. In Unity Hub **Settings/Preferences → Licenses → Add → Get a free Personal License** wählen und den Vorgang abschließen.
3. Prüfen, dass die Datei `Unity_lic.ulf` tatsächlich erstellt wurde:
   - Windows: `C:\\ProgramData\\Unity\\Unity_lic.ulf`
   - macOS: `/Library/Application Support/Unity/Unity_lic.ulf`
   - Linux: `~/.local/share/unity3d/Unity/Unity_lic.ulf`
4. Die Datei mit einem Texteditor öffnen und ihren vollständigen Inhalt kopieren.
5. In GitHub als Secret `UNITY_LICENSE` speichern.
6. Unity-Konto-E-Mail als `UNITY_EMAIL` und das Unity-Konto-Passwort als `UNITY_PASSWORD` jeweils als getrennte Secrets speichern.

Die Lizenzdatei ist nicht das Unity-Passwort. Nutze die Anleitung von [GameCI – Activation](https://game.ci/docs/github/activation/) und beachte dort die Hinweise zu deiner Lizenzart. Wenn du eine bezahlte Lizenz hast, gelten andere Schritte; verwende dann nicht blind die Personal-Anleitung.

## Steam-Veröffentlichung

Die GitHub-Artefakte sind noch keine Steam-Veröffentlichung. Vor einem Release werden zusätzlich benötigt:

- ein Steamworks-Partnerkonto und eine konfigurierte Steam-App,
- Store-Seite, Alters-/Inhaltsangaben, Screenshots, Trailer und Build-Metadaten,
- SteamPipe-Depots für Windows und Linux,
- Upload und Tests über Steamworks,
- funktionierende Startoptionen, Cloud-Speicher und Steam-Overlay, sofern diese Funktionen angeboten werden.

SteamPipe-Zugangsdaten oder Partnerkonto-Schlüssel gehören nicht ins öffentliche Repository und nicht in den Chat.

## Windows-/Linux-Crossplay: notwendige Umsetzung

**Status: noch nicht implementiert.** Im aktuellen Projekt sind Steamworks und Multiplayer nicht integriert. Zwei separate Plattform-Builds allein ermöglichen noch kein gemeinsames Spielen.

Vor dem Crossplay-Release müssen folgende Systeme entwickelt und getestet werden:

1. Steamworks-Initialisierung und Steam-Lobby-Erstellung/-Beitritt auf Windows und Linux.
2. Gemeinsamer, plattformneutraler Netzwerkcode und kompatibler Netzwerk-Transport (Steam Networking Sockets/P2P ist eine zu prüfende Option).
3. Host-/Client-Sitzungen mit klarer Zuständigkeit für Spielzustand und Speichern.
4. Gemeinsame Protokoll- und Spielversionsprüfung, damit inkompatible Builds keine Sitzung starten.
5. Synchronisierung von Spielern, Bauen, Inventar, Ressourcen, Servern, Wasser und Terraforming.
6. Verbindungsabbrüche, erneuter Beitritt, Einladungen und private Lobbys.
7. Tests: Windows-Host mit Linux-Client sowie Linux-Host mit Windows-Client; zusätzlich Tests auf unterstützten Linux-Distributionen und Steam Deck.

Für die erste Multiplayer-Version sollte der Host gleichzeitig Server und Spieler sein (Listen-Server), wie im bisherigen Spieldesign vorgesehen. Ein dedizierter Server ist dafür nicht nötig.

## Release-Freigabe

Erst wenn beide Plattform-Builds auf echter Hardware starten, die Crossplay-Testfälle erfolgreich sind und die Steamworks-/SteamPipe-Checks bestanden wurden, darf die Version als Windows-/Linux-Crossplay-Release beworben werden.
