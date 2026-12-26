# Haidar's Änderungsschneiderei

Website für maßgeschneiderte Kleidung. Kunden gestalten Hose, Mantel und Weste Schritt für Schritt, geben ihre Maße ein und sehen dabei einen ungefähren Preis. Bestellt und bezahlt wird im Geschäft, nicht online.

> Version 15 dieser Anleitung, Stand Phase 4a. Ordner, Projekt und Datenbank heißen intern `Masskonfektion`.

## Stand

| Phase | Inhalt | Status |
| --- | --- | --- |
| 1 | Planung und Architektur | fertig |
| 2a | Backend-Basis: Projektstruktur, Datenbankanbindung, Fehlerbehandlung, Health-Checks | fertig |
| 2b | Anmeldung, Tokens, Rollen, Profil, Passwort | fertig |
| 2c | Katalog mit Kategorien, Produkten, Stoffen und Preisen | fertig |
| 3a | Frontend-Basis: Designsystem, Startseite, Anmelden, Registrieren, Konto | fertig |
| 3b | Shop-Seiten: Startseite, Stoffvorschau, Produktseiten, Konto mit Profil und Passwort | fertig |
| 3c | Terminvereinbarung mit Anliegen, Tag und Uhrzeit | fertig |
| 3d | Neue Gestaltung mit Fotos und Bewegungen, ausgebaute Startseite, Standort mit Google Maps | fertig |
| 4a, Teil 1 | Konfigurator im Backend: Optionen, Regeln, Maße, Preisberechnung | fertig |
| 4a, Teil 2 | Entwürfe speichern und laden, auch ohne Konto | fertig |
| 4b | Konfigurator-Oberfläche | als Nächstes |
| 5 | Entwurf mit einem Termin verbinden, E-Mails | geplant |
| 6 | Administration | geplant |
| 7 | Sicherheitsprüfung und Deployment | geplant |

## Technik

- **Backend:** C#, ASP.NET Core 10 Web API, Entity Framework Core 10
- **Datenbank:** Microsoft SQL Server 2025, T-SQL
- **Anmeldung:** ASP.NET Core Identity, JWT und Refresh-Tokens
- **Tests:** xUnit
- **Frontend:** SvelteKit 3, Svelte 5, TypeScript, SCSS

## Voraussetzungen

- Windows 10 oder 11
- .NET 10 SDK
- Node.js ab Version 22.17
- SQL Server 2025 Express mit dem Instanznamen `SQLEXPRESS`
- SQL Server Management Studio (SSMS)
- Visual Studio 2026 mit der Workload „ASP.NET und Webentwicklung“, alternativ VS Code oder nur die Kommandozeile

## Datenbank einrichten

Einmalig nötig:

1. SSMS öffnen und mit `localhost\SQLEXPRESS` verbinden. Windows-Authentifizierung wählen und „Serverzertifikat vertrauen“ ankreuzen.
2. `database/init/01_create_database.sql` öffnen und mit F5 ausführen.

`02_create_logins.sql` wird lokal nicht gebraucht. Das Skript ist für Testumgebung und Produktion.

Heißt deine SQL-Server-Instanz anders, passe `Server=` in `backend/src/Shop.Api/appsettings.Development.json` an. Für eine Standardinstanz lautet der Wert `localhost`.

## JWT-Schlüssel

Einmalig je Rechner nötig, in **PowerShell** im Ordner `backend`:

```powershell
$bytes = New-Object byte[] 48
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($bytes)) --project src/Shop.Api
```

Der Schlüssel liegt danach im Windows-Benutzerprofil und nicht im Repository.

## Tabellen anlegen und ändern

Alle Befehle im Ordner `backend`. Vorhandene Migrationen in die Datenbank einspielen:

```powershell
dotnet tool restore
dotnet ef database update --project src/Shop.Infrastructure --startup-project src/Shop.Api
```

Nach einer Änderung an Entitäten eine neue Migration und das T-SQL-Skript erzeugen:

```powershell
dotnet ef migrations add NAME --project src/Shop.Infrastructure --startup-project src/Shop.Api --output-dir Persistence/Migrations
dotnet ef migrations script --idempotent --project src/Shop.Infrastructure --startup-project src/Shop.Api --output ../database/schema/schema.sql
```

Beispielprodukte, Stoffe und Konfigurator einspielen, im Hauptordner:

```powershell
sqlcmd -S localhost\SQLEXPRESS -d Masskonfektion -E -C -b -I -f 65001 -i database\seed\02_demo_catalog.sql
sqlcmd -S localhost\SQLEXPRESS -d Masskonfektion -E -C -b -I -f 65001 -i database\seed\03_demo_configurator.sql
```

Ein Konto wird mit `database/seed/01_assign_admin_role.sql` zum Administrator.

## Backend starten

### Visual Studio

1. `backend/Shop.slnx` öffnen und warten, bis die NuGet-Pakete geladen sind.
2. Im Projektmappen-Explorer mit der rechten Maustaste auf `Shop.Api` klicken und „Als Startprojekt festlegen“ wählen.
3. Neben dem grünen Startpfeil das Profil `http` auswählen.
4. Mit F5 starten, ohne Debugger mit Strg+F5.

Der Browser öffnet sich nicht von selbst. Die Adressen stehen unter „Prüfen“.

### Kommandozeile

```powershell
cd backend
dotnet run --project src/Shop.Api
```

Beenden mit Strg+C.

## Frontend starten

Das Backend muss laufen. Beim ersten Mal und nach Änderungen an `package.json` die Pakete installieren:

```powershell
cd frontend
npm.cmd ci
```

Einmalig die Fotos in hoher Auflösung laden:

```powershell
npm.cmd run photos
```

Danach starten:

```powershell
npm.cmd run dev
```

Der Shop steht dann unter http://localhost:5173. Beenden mit Strg+C.

`npm.cmd` statt `npm` vermeidet eine Sperre von PowerShell für Skripte.

| Befehl | Zweck |
| --- | --- |
| `npm.cmd run photos` | Fehlende Fotos nach `static/photos` laden |
| `npm.cmd run check` | Typen und Barrierefreiheit prüfen |
| `npm.cmd run build` | Version für den Server bauen |

Läuft die API unter einer anderen Adresse, die Datei `frontend/.env` mit `API_URL=http://localhost:5080` anlegen und anpassen. In Produktion sind `API_URL` und `ORIGIN` Pflicht.

Der Browser spricht nur mit dem SvelteKit-Server, dieser ruft die API auf. Die Tokens liegen in HttpOnly-Cookies und sind für JavaScript nicht lesbar.

## Texte und Fotos ändern

| Was | Datei |
| --- | --- |
| Änderungsarbeiten mit Preisen | `frontend/src/lib/alterations.ts` |
| Vorstellung, häufige Fragen, Reißverschlüsse | `frontend/src/lib/home.ts` |
| Texte und Fotos der Seite „Über uns“ | `frontend/src/lib/about.ts` |
| Adresse, Telefon, Öffnungszeiten, Anfahrt, Suchtext für Google Maps | `frontend/src/lib/site.ts` |
| Fotos mit Bildbeschreibung und Ausschnitt | `frontend/src/lib/photos.json` |

**Eigene Fotos:** im Format WebP unter demselben Namen in `frontend/static/photos` speichern, einmal in voller und einmal in halber Größe, z. B. `coat.webp` und `coat-small.webp`. Dazu `alt`, `width` und `height` in `photos.json` anpassen.

**Fotos für „Über uns“:** in `frontend/static/photos/ueber-uns` speichern und den Dateinamen in `about.ts` bei `file` eintragen, z. B. `file: 'werkstatt.webp'`. Solange dort `null` steht, zeigt die Seite einen Platzhalter.

Die Beispielfotos stammen von Unsplash. Deren Lizenz erlaubt die kostenlose Nutzung, auch geschäftlich und ohne Namensnennung. Die Quelle steht je Foto in `photos.json`.

**Tag und Nacht:** Die Seite startet immer in der Nachtansicht. Wer umschaltet, behält seine Wahl über das Cookie `theme`, bis der Browser geschlossen wird. Die Farben beider Ansichten stehen am Anfang von `frontend/src/styles/_tokens.scss`.

**Reißverschlüsse:** Auf der Startseite und bei „Änderungen“ lassen sich Reißverschlüsse aufziehen oder anklicken. Ihre Texte stehen in `frontend/src/lib/home.ts` (`MADE_TO_MEASURE`, `CARE_TIPS`, `FITTING_TIPS`, `ALTERATION_STEPS`).

## Preise

Alle Preise sind ungefähr und stehen auf der Website mit „ca.“. Zum Ändern `database/queries/set_prices.sql` in SSMS öffnen, die Zahlen anpassen und mit F5 ausführen. Danach die Website neu laden.

## Entwürfe

Kunden können eine angefangene Gestaltung speichern, auch unvollständig und ohne Konto.

- **Ohne Konto:** Beim ersten Speichern bekommt der Gast ein geheimes Token. Nur damit lässt sich der Entwurf öffnen, die Datenbank kennt nur den Hash.
- **Mit Konto:** Die Entwürfe gehören zum Konto. Nach der Anmeldung lassen sich Entwürfe aus der Zeit als Gast übernehmen.
- **Grenzen:** höchstens 20 Entwürfe je Kunde. Entwürfe ohne Konto werden nach 90 Tagen ohne Änderung gelöscht, weil sie Körpermaße enthalten. Aufgeräumt wird, sobald jemand einen neuen Entwurf anlegt.

## Termine

Kunden buchen unter http://localhost:5173/termin.

**Öffnungszeiten ändern:** buchbare Zeiten in `backend/src/Shop.Api/appsettings.json` im Abschnitt `Appointments`, danach das Backend neu starten. Die angezeigten Zeiten stehen in `frontend/src/lib/site.ts`.

| Einstellung | Bedeutung |
| --- | --- |
| `SlotMinutes` | Länge eines Termins in Minuten |
| `MinNoticeHours` | So viele Stunden vorher muss spätestens gebucht werden |
| `DaysAhead` | So viele Tage im Voraus ist der Kalender offen |
| `OpeningHours` | Wochentage auf Englisch mit Öffnungszeit. Eine Mittagspause ergibt zwei Einträge. |
| `ClosedDates` | Feiertage und Urlaub im Format `2027-01-06` |

**Gebuchte Termine ansehen oder absagen:** `database/queries/upcoming_appointments.sql` in SSMS öffnen und mit F5 ausführen. Eine Benachrichtigung per E-Mail kommt erst mit Phase 5.

## Prüfen

| Adresse | Erwartung |
| --- | --- |
| http://localhost:5080/health/live | `Healthy`: Die API läuft |
| http://localhost:5080/health/ready | `Healthy`: Auch die Datenbank ist erreichbar |
| http://localhost:5080/openapi/v1.json | API-Beschreibung |

Die Startadresse http://localhost:5080 selbst liefert Fehler 401. Das ist richtig so: Ohne Anmeldung ist alles gesperrt, was nicht ausdrücklich freigegeben wurde.

Beispielanfragen für alle Endpunkte stehen in `backend/src/Shop.Api/Shop.Api.http`.

## Tests

In Visual Studio über „Test“ und „Alle Tests ausführen“, sonst:

```powershell
cd backend
dotnet test Shop.slnx
```

- **Shop.UnitTests** prüft einzelne Regeln und braucht keine Datenbank.
- **Shop.IntegrationTests** startet die API und legt auf `localhost\SQLEXPRESS` die Datenbank `Masskonfektion_Tests` bei jedem Lauf neu an. Für einen anderen Server die Umgebungsvariable `SHOP_TEST_SERVER` setzen.

## Projektstruktur

```text
backend/
  src/
    Shop.Api/             Controller, Fehlerbehandlung, Health-Checks
    Shop.Application/     Anwendungslogik, DTOs, Schnittstellen
    Shop.Domain/          Entitäten und Geschäftsregeln
    Shop.Infrastructure/  EF Core und externe Dienste
  tests/
    Shop.UnitTests/
    Shop.IntegrationTests/
frontend/
  src/
    routes/               Seiten, je Ordner eine Adresse
    lib/components/       wiederverwendbare Bausteine
    lib/server/           API-Aufrufe und Sitzung, nie im Browser
    lib/site.ts           Name, Navigation, Kontakt, Öffnungszeiten
    lib/home.ts           Texte der Startseite
    lib/alterations.ts   Arbeiten und Preise der Seite „Änderungen“
    lib/about.ts          Texte und Fotos der Seite „Über uns“
    lib/photos.json       Fotos mit Bildbeschreibung und Quelle
    lib/catalog.ts        Fotos zu Kategorien und Stoffen
    styles/_tokens.scss   Farben, Abstände, Schriftgrößen, Radien
    styles/global.scss    Grundregeln und Schaltflächen
database/
  init/                   Datenbank und Logins
  schema/                 aus Migrationen erzeugtes T-SQL-Skript
  seed/                   Beispielkatalog, Konfigurator und Administrator
  queries/                Skripte für den Alltag, z. B. kommende Termine und Preise
```

`Shop.Domain` kennt keine andere Schicht. Paketversionen stehen zentral in `backend/Directory.Packages.props`.

## Häufige Probleme

| Problem | Lösung |
| --- | --- |
| `/health/ready` zeigt `Unhealthy` | Läuft der Dienst „SQL Server (SQLEXPRESS)“? Wurde `01_create_database.sql` ausgeführt? Stimmt der Servername in `appsettings.Development.json`? |
| „Der Connection String 'ShopDatabase' fehlt“ | Das Profil `http` verwenden. Nur damit läuft die API in der Umgebung `Development`. |
| „Jwt:Key fehlt“ beim Start | Den Abschnitt „JWT-Schlüssel“ ausführen. |
| `Invalid object name` bei Anmeldung, Registrierung oder Terminen | Die Tabellen fehlen: `dotnet ef database update` ausführen. |
| Backend startet nicht, Meldung `ErrorOnUnknownConfiguration` | Tippfehler im Abschnitt `Appointments` der `appsettings.json`. Uhrzeiten wie `09:00`, Tage wie `Monday`, Daten wie `2027-01-06` schreiben. |
| „Dieses Produkt lässt sich zurzeit nicht online gestalten“ | Das Skript `03_demo_configurator.sql` ausführen. |
| Fehler 429 bei der Anmeldung | Höchstens 10 Versuche je Minute. Kurz warten. |
| Port 5080 ist belegt | Die API läuft noch in einem anderen Fenster. Sonst den Port in `backend/src/Shop.Api/Properties/launchSettings.json` ändern. |
| Auf der Website fehlen die Fotos | Im Ordner `frontend` den Befehl `npm.cmd run photos` ausführen. |
| „Unsere Kleidung lässt sich gerade nicht laden“ | Das Backend läuft nicht. Erst die API starten, dann die Seite neu laden. |
| .NET 10 wird nicht gefunden | Mit `dotnet --list-sdks` prüfen, ob eine Version `10.0` installiert ist. |

## Vor dem Livegang

- `frontend/src/lib/site.ts`: E-Mail-Adresse und Anfahrt eintragen. Offene Angaben stehen in eckigen Klammern.
- `backend/src/Shop.Api/appsettings.json`: eigene Urlaubstage bei `ClosedDates` ergänzen, eingetragen sind bisher nur Feiertage.
- `frontend/src/lib/about.ts`: Texte und Fotos der Seite „Über uns“ eintragen.
- `frontend/src/lib/alterations.ts`: Arbeiten und Preise prüfen.
- `frontend/src/lib/home.ts`: Vorstellung und Antworten eintragen.
- Beispielfotos durch eigene ersetzen, damit Kunden echte Stücke sehen. Google Maps in den Datenschutztext aufnehmen.
- `frontend/src/routes/[legal]`: Texte für Impressum, Datenschutz und AGB ergänzen. Der Datenschutztext muss auch die gespeicherten Maße nennen. Danach `noindex` entfernen.
- `database/seed/02_demo_catalog.sql`: Beispielprodukte, Stoffdaten und Preise durch echte ersetzen.
- `database/queries/set_prices.sql`: ungefähre Preise prüfen und ausführen.
- `database/seed/03_demo_configurator.sql`: Optionen, Aufpreise und Grenzwerte der Maße fachlich prüfen und ersetzen.

## Sicherheit

Passwörter, API-Schlüssel und Tokens gehören nicht ins Repository. Lokal meldet sich die API mit dem Windows-Konto am SQL Server an und braucht kein Passwort.
