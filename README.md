# Maßkonfektion

Online-Shop für maßgeschneiderte Kleidung. Kunden gestalten Hose, Mantel und Weste Schritt für Schritt, geben ihre Maße ein und sehen dabei immer den aktuellen Preis.

> Version 4 dieser Anleitung, Stand Phase 2c. „Maßkonfektion“ ist ein Arbeitstitel.

## Stand

| Phase | Inhalt | Status |
| --- | --- | --- |
| 1 | Planung und Architektur | fertig |
| 2a | Backend-Basis: Projektstruktur, Datenbankanbindung, Fehlerbehandlung, Health-Checks | fertig |
| 2b | Anmeldung, Tokens, Rollen, Profil, Passwort, Adressen | fertig |
| 2c | Katalog mit Kategorien, Produkten, Stoffen und Preisen | fertig |
| 3 | Frontend | als Nächstes |
| 4 | Konfigurator | geplant |
| 5 | Warenkorb, Checkout, Zahlung, E-Mails | geplant |
| 6 | Administration | geplant |
| 7 | Sicherheitsprüfung und Deployment | geplant |

Das Backend läuft, es gibt aber noch keine Oberfläche.

## Technik

- **Backend:** C#, ASP.NET Core 10 Web API, Entity Framework Core 10
- **Datenbank:** Microsoft SQL Server 2025, T-SQL
- **Anmeldung:** ASP.NET Core Identity, JWT und Refresh-Tokens
- **Tests:** xUnit
- **Frontend (geplant):** SvelteKit, TypeScript, SCSS

## Voraussetzungen

- Windows 10 oder 11
- .NET 10 SDK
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

Beispielprodukte und Stoffe einspielen, im Hauptordner:

```powershell
sqlcmd -S localhost\SQLEXPRESS -d Masskonfektion -E -C -b -I -f 65001 -i database\seed\02_demo_catalog.sql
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
database/
  init/                   Datenbank und Logins
  schema/                 aus Migrationen erzeugtes T-SQL-Skript
  seed/                   Beispielkatalog und Administrator
```

`Shop.Domain` kennt keine andere Schicht. Paketversionen stehen zentral in `backend/Directory.Packages.props`.

## Häufige Probleme

| Problem | Lösung |
| --- | --- |
| `/health/ready` zeigt `Unhealthy` | Läuft der Dienst „SQL Server (SQLEXPRESS)“? Wurde `01_create_database.sql` ausgeführt? Stimmt der Servername in `appsettings.Development.json`? |
| „Der Connection String 'ShopDatabase' fehlt“ | Das Profil `http` verwenden. Nur damit läuft die API in der Umgebung `Development`. |
| „Jwt:Key fehlt“ beim Start | Den Abschnitt „JWT-Schlüssel“ ausführen. |
| `Invalid object name` bei Anmeldung oder Registrierung | Die Tabellen fehlen: `dotnet ef database update` ausführen. |
| Fehler 429 bei der Anmeldung | Höchstens 10 Versuche je Minute. Kurz warten. |
| Port 5080 ist belegt | Die API läuft noch in einem anderen Fenster. Sonst den Port in `backend/src/Shop.Api/Properties/launchSettings.json` ändern. |
| .NET 10 wird nicht gefunden | Mit `dotnet --list-sdks` prüfen, ob eine Version `10.0` installiert ist. |

## Sicherheit

Passwörter, API-Schlüssel und Tokens gehören nicht ins Repository. Lokal meldet sich die API mit dem Windows-Konto am SQL Server an und braucht kein Passwort.
