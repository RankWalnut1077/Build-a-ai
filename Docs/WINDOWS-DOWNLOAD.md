# Windows-Version herunterladen und starten

Diese Anleitung beschreibt den Windows-Build des aktuellen Unity-Prototyps. Ein fertiger Build wurde durch das Anlegen dieser Dateien **noch nicht** erzeugt.

## Was dein Freund benötigt

- Windows 10 oder Windows 11, 64-Bit.
- Die heruntergeladene ZIP-Datei.
- Genug freien Speicherplatz zum Entpacken.

**Unity Hub und der Unity Editor sind zum Spielen nicht erforderlich.** Die Unity-Laufzeitdateien werden zusammen mit dem Spiel ausgeliefert. Eine Internetverbindung ist nur für den Download nötig; der aktuelle Prototyp braucht danach keine Anmeldung.

## So bekommt ihr die ZIP-Datei

1. Ein Repository-Administrator öffnet auf GitHub den Tab **Actions**.
2. Er wählt den Workflow **Windows Build** und klickt auf **Run workflow**.
3. Der Workflow erstellt den Windows-x86_64-Build und packt den kompletten Windows-Ordner in `Build-a-Ai-Windows.zip`.
4. Nach erfolgreichem Lauf den Workflow-Lauf öffnen und unter **Artifacts** die Datei **Build-a-Ai-Windows** herunterladen.
5. Die ZIP-Datei an den Freund weitergeben.

Der Workflow verwendet Unity 6.0.38f1 und benötigt für eine Unity-Personal-Lizenz drei GitHub Actions Secrets: `UNITY_LICENSE` (vollständiger Inhalt der `Unity_lic.ulf`), `UNITY_EMAIL` (Unity-Konto-E-Mail) und `UNITY_PASSWORD` (Unity-Konto-Passwort). Diese trägt der Repository-Administrator einzeln unter **Settings → Secrets and variables → Actions → New repository secret** ein. Niemals Lizenzinhalt oder Zugangsdaten in den Quellcode, in Issues oder in Chat-Nachrichten schreiben. Die genaue Einrichtung und abweichende Schritte für bezahlte Lizenzen stehen in der [GameCI-Anleitung](https://game.ci/docs/github/activation/). Die kombinierte Windows-/Linux-Anleitung liegt in [WINDOWS-LINUX-STEAM.md](WINDOWS-LINUX-STEAM.md).

## So startet dein Freund das Spiel

1. ZIP-Datei vollständig entpacken (nicht direkt in der ZIP starten).
2. Den Ordner `Windows` öffnen.
3. `Build a Ai.exe` doppelt anklicken.
4. Falls Windows SmartScreen bei einem nicht signierten privaten Testbuild warnt, nur fortfahren, wenn die Datei direkt von dir stammt und ihr der Quelle vertraut. Nicht wahllos Schutzfunktionen deaktivieren.

Wichtig: Die EXE muss im selben Ordner wie der Ordner `Build a Ai_Data` und die mitgelieferten Unity-Dateien bleiben. Nicht nur die EXE einzeln verschicken.

## Alternative: lokal in Unity bauen

1. Unity Hub mit Unity 6.0.38f1 installieren.
2. Das Repository klonen und in Unity Hub den Projektordner `Build-a-ai/` hinzufügen.
3. Windows Build Support (Mono oder IL2CPP passend zur Projektkonfiguration) installieren.
4. Projekt öffnen und warten, bis Import und Kompilierung fertig sind.
5. Menü **Build a Ai → Build Windows 64-bit** wählen.
6. Den gesamten Ordner `Build-a-ai/Builds/Steam/Windows/` zippen und weitergeben.

## Status und Einschränkungen

- Der Build enthält derzeit die vorhandene Prototyp-Szene und den aktuellen Entwicklungsstand, nicht das vollständige geplante Spiel.
- Der Windows-Build muss nach dem ersten Erzeugen auf einem separaten Windows-PC getestet werden.
- Ein erfolgreicher CI-Lauf ist ein Build-Ergebnis, aber noch kein vollständiger Kompatibilitäts- oder Sicherheitstest.
- Dieser Workflow lädt ein GitHub Actions Artifact hoch, veröffentlicht aber keine Steam-Version.
