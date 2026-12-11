# DokumentPilot

Persönliches KI-Dokumentenarchiv für Zuhause und kleine Büros.
Post und Scans werden automatisch erfasst, per OCR durchsuchbar gemacht,
von einer KI eingeordnet und über einen Telegram-Bot per Text oder Sprache wiedergefunden.

## Wie es funktioniert

```
Scanner / E-Mail ──▶ Paperless-ngx ──▶ n8n ──▶ KI (Gemini) ──▶ Telegram-Bot
                     (OCR, Ablage)     (Ablauf)  (Einordnung)    (Suche per Text/Sprache)
```

Alles läuft lokal in **Docker** auf einem Windows-PC (WSL2).

## Aufbau des Repos

| Ordner | Inhalt |
|---|---|
| `app/` | Windows-App (C# / WPF, .NET 8): Einrichtung per Klick, Telegram-Bot verbinden, Workflow importieren |
| `app/Templates/` | `docker-compose.yml` und n8n-Workflow, die die App ausrollt |
| `installer/` | Skript-Variante: `install.ps1`, `backup.ps1`, `docker-compose.yml`, Workflow |

## Schnellstart (Skript-Variante)

1. Docker Desktop installieren und starten
2. Im Ordner `installer/` PowerShell öffnen und `./install.ps1` ausführen
   – das Skript erzeugt eine `.env` mit zufälligen Passwörtern
3. In n8n `workflows/documentpilot.json` importieren und Telegram-/Gemini-Zugang eintragen

## Testing without risk (for testers)

> DokumentPilot is an early test version. Thank you for trying it! Please test only with the sample documents, never with your real papers.

**You need:** Windows 10/11 with [Docker Desktop](https://www.docker.com/products/docker-desktop/) running (Linux containers), about 4 GB of free RAM.

1. Download this repository (**Code → Download ZIP**) and unpack it into an empty folder.
2. Open PowerShell in the `installer/` folder and run:
   ```powershell
   powershell -NoProfile -ExecutionPolicy Bypass -File .\install.ps1
   ```
   The script creates a local `.env` with random passwords and starts everything as a separate Docker project called `documentpilot-lab`.
3. Open Paperless at http://localhost:18000 and n8n at http://localhost:15678 and create local accounts.
4. Copy a file from [`samples/`](samples/) into `installer/consume/` and wait until it shows up in Paperless.
5. Optional (Telegram search): follow the steps in [`installer/README.md`](installer/README.md). Use a **new test bot**, not your personal one.

### Why it's safe

- Everything runs in isolated Docker containers on your own PC. Your system and your existing Docker projects are not changed.
- [`samples/`](samples/) contains five **fictional** German documents (electricity bill, phone bill, car insurance, utility statement, receipt with warranty). All names and numbers are invented.
- **Privacy note:** the AI classification uses **Google Gemini**. The text of a document is sent to Google for classification. That's another reason to test only with the samples.

### Remove everything

In the `installer/` folder:
```powershell
docker compose -p documentpilot-lab down -v
```
This deletes the containers and all test data. Then delete the folder.

### Feedback

Please open an [Issue](../../issues) or comment on the post. Most helpful:
- where the installation got stuck (screenshot of the error)
- how well the documents were classified
- what you would actually use, and what's missing

## Sicherheit

- Keine Passwörter oder Tokens im Code – die `.env` wird bei der Installation erzeugt und ist per `.gitignore` ausgeschlossen
- Telegram-Token und Gemini-Schlüssel werden nur lokal in n8n gespeichert

## Status

In Arbeit – Version 1.0. Aufgaben und Plan werden in Linear verwaltet.
