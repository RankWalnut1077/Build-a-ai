# SteamPipe-Konfiguration

Die `.vdf.example`-Dateien sind Vorlagen, keine direkt ausführbaren Release-Konfigurationen.

Vor der Nutzung:
1. App-ID im Steamworks-Partnerportal anlegen.
2. Ein Windows-Depot und ein Linux-Depot anlegen.
3. Die Platzhalter in Kopien der Vorlagen durch die echten IDs ersetzen.
4. Build-Output-Pfade kontrollieren.
5. Zuerst auf eine private Steam-Beta-Branch hochladen und dort installieren/testen.

Windows und Linux müssen getrennte Depots erhalten. Jedes Depot enthält nur den jeweiligen Plattform-Build. SteamPipe-Anmeldedaten niemals committen oder in GitHub-Dateien speichern.

Die VDF-Vorlagen sind erst nutzbar, wenn IDs und lokale Content-Verzeichnisse eingetragen sind.
