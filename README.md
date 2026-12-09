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

## Sicherheit

- Keine Passwörter oder Tokens im Code – die `.env` wird bei der Installation erzeugt und ist per `.gitignore` ausgeschlossen
- Telegram-Token und Gemini-Schlüssel werden nur lokal in n8n gespeichert

## Status

In Arbeit – Version 1.0. Aufgaben und Plan werden in Linear verwaltet.
