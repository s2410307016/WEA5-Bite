# Backend-Anbindung für das Frontend

Stand: 1. Dezember 2026.

## Projektaufteilung

Das Angular-Projekt liegt separat unter `Bite.Frontend/`. Dort entstehen Komponenten, Seiten, Routing, Formulare, Angular-Services, Warenkorb, OAuth-Login und Diagramme. Die BookShop-Projekte unter `docs/Uebungen/` bleiben Referenzen.

API-Endpunkte und DTOs bleiben in `BITE/`, Geschäftslogik in `BITE.Application/`, Datenmodelle in `BITE.Core/` und SQL-Zugriffe in `Bite.Infrastructure/`. Das Angular-Grundgerüst mit Routing, Standalone-Komponenten und CSS ist angelegt; sein Produktionsbuild wurde erfolgreich geprüft. OAuth/OIDC wird ausschließlich im Frontend umgesetzt. Das Backend bleibt bei Restaurant-API-Keys.

## Restaurantsuche

`POST /api/restaurants/search` benötigt keinen API-Key.

```json
{
  "coordinates": { "latitude": 48.3069, "longitude": 14.2858 },
  "onlyOpen": true,
  "limit": 10
}
```

- `coordinates` ist Pflicht. Breitengrad: -90 bis 90, Längengrad: -180 bis 180.
- `onlyOpen` ist optional, Standard `false`.
- `limit` ist optional; wenn angegeben, muss es zwischen 1 und 100 liegen. Ohne Limit werden alle passenden Restaurants geliefert.
- Der bisherige Body mit zusätzlicher Lieferadresse bleibt verwendbar. Die Adressfelder sind für die Suche nicht mehr erforderlich und werden ignoriert.
- Es werden nur Restaurants berücksichtigt, deren Liefergebiet die Suchposition einschließt.
- Ergebnisse sind aufsteigend nach Entfernung sortiert, bei gleicher Entfernung nach Restaurant-ID. Das Limit greift nach dem Öffnungsfilter.
- Die Antwort ist weiterhin ein Array mit den bisherigen Restaurantfeldern, ergänzt um `distanceInKm` und `isOpen`.
- Ungültige Anfragen liefern HTTP 400.

„Jetzt geöffnet“ verwendet die Serverzeit über `TimeProvider` und die gemeinsame Restaurantzeitzone `Restaurants:TimeZoneId` (Standard `Europe/Vienna`). Damit gilt die Prüfung auch auf einem Server mit anderer Systemzeitzone. Eine individuelle Zeitzone pro Restaurant ist derzeit nicht modelliert.

Ein datierter Eintrag ersetzt für diesen Tag die normalen Wochenregeln. Mehrere Zeitfenster erlauben Mittagspausen. Öffnungsbeginn ist eingeschlossen, Schließzeit ausgeschlossen. Ohne Öffnungszeiten gilt das Restaurant als geschlossen. Das bestehende Datenbankschema erlaubt keine Zeitfenster über Mitternacht.

Bruno-Beispiel: `bruno/Restaurants/getNearbyRestaurants.yml`.

## Bestellstatistik

`GET /api/restaurants/{restaurantId}/orders/statistics?from=2026-12-01&to=2026-12-31`

Header: `X-Api-Key` des Restaurants aus der URL. Fehlender oder fremder API-Key liefert HTTP 401.

Beide Datumsparameter sind Pflicht und verwenden `YYYY-MM-DD`. Der Zeitraum umfasst beide UTC-Kalendertage vollständig; technisch wird `[from 00:00 UTC, Tag nach to 00:00 UTC)` abgefragt. Es muss `from <= to < 9999-12-31` gelten. Fehlende, nicht lesbare oder ungültig angeordnete Daten liefern HTTP 400.

Die Antwort enthält:

| Feld | Bedeutung |
| --- | --- |
| `restaurantId`, `from`, `to` | Restaurant und ausgewählter Zeitraum |
| `totalOrders` | Anzahl aller im Zeitraum erstellten Bestellungen dieses Restaurants |
| `totalOrderValue` | Summe ihrer gespeicherten Gesamtpreise einschließlich Lieferkosten und stornierter Bestellungen; kein Umsatz und kein Zahlungsnachweis |
| `byStatus` | Anzahl je aktuellem Bestellstatus; auch nicht vorkommende Statuswerte mit Anzahl 0 |
| `byDay` | UTC-Bestelltag, Anzahl und Bestellwert; nur Tage mit Bestellungen, aufsteigend sortiert |

Bei einem leeren Zeitraum sind Anzahl und Wert 0, `byDay` ist leer. Der Status beschreibt den aktuellen Zustand der Bestellungen, nicht einen historischen Zustand am Ende des abgefragten Zeitraums. Die Statistik wird direkt in SQL aggregiert, ohne Adressen, Artikel oder Bestelltokens zu laden. Es sind weder neue Tabellen noch Migrationen erforderlich.

Bruno-Beispiel: `bruno/Orders/getOrderStatistics.yml`.

## Bestell-ID für Restaurantansichten

Die Antwort der Restaurant-Bestellendpunkte enthält zusätzlich `id`. Damit kann eine Zeile in der Bestellübersicht direkt auf `PATCH /api/restaurants/{restaurantId}/orders/{id}` verweisen. Die kundenbezogenen Antworten und deren Bestelltoken bleiben unverändert.

## Lokaler Browserzugriff

Die CORS-Policy erlaubt ausschließlich konfigurierte Ursprünge. In `appsettings.json` ist die Liste leer. Die Launch-Profile `http` und `https` setzen für lokale Entwicklung `Cors__AllowedOrigins__0=http://localhost:4200`.

```powershell
dotnet run --project BITE/BITE.Api.csproj --launch-profile https
```

Die API ist dann unter `https://localhost:7145` erreichbar. Das Entwicklungszertifikat muss lokal vertrauenswürdig sein. Für den Frontend-Zugriff HTTPS direkt oder später einen Angular-Entwicklungsproxy verwenden: Ein CORS-Preflight an den HTTP-Port kann an der HTTPS-Weiterleitung scheitern.

Für andere Umgebungen die erlaubten Ursprünge über Konfiguration setzen, etwa `Cors__AllowedOrigins__0=https://bite.example`. Ursprung ohne Pfad und ohne abschließenden Schrägstrich angeben.

Zugelassen sind GET, POST, PUT, PATCH und DELETE sowie die Request-Header `Content-Type` und `X-Api-Key`. Der Response-Header `Location` ist für Browsercode lesbar. CORS ersetzt weder API-Key-Prüfung noch den späteren Frontend-Login.

## Prüfung

Erfolgreicher vollständiger Testlauf: **21 Unit-Tests und 33 Integrationstests** mit .NET SDK 10.0.401 und einem separaten SQL Server 2022. Enthalten sind bestehende Regressionstests und neue Tests für Entfernung/Limit, Zeitgrenzen, Sonderöffnungszeiten, Abwärtskompatibilität, Validierung, Statistiken, Restaurantzuordnung, Bestell-IDs und CORS-Preflights.

Die Integrationstests benötigen eine dedizierte, mit `scripts/01-create-db.sql` bis `03-seed-data.sql` initialisierte Datenbank. `MSSQL_SA_PASSWORD` und gegebenenfalls `ConnectionStrings__BiteDb` müssen auf diese Testdatenbank zeigen. Nicht gegen eine produktive Datenbank ausführen; bestehende Tests verändern vorübergehend Seed-Daten.

```powershell
dotnet test BITE/BITE.slnx
```

`BiteWebApplicationFactory` entfernt den Webhook-Hintergrunddienst aus dem Testhost. Die vorhandenen Webhook-Processor-Tests arbeiten weiterhin mit ihren Fake-Empfängern. So verschickt der API-Testlauf keine echten Webhook-Nachrichten.

Die zuvor gemeldeten NuGet-Warnungen wurden durch ein separates Paketupdate behoben:

- `Microsoft.Data.SqlClient`: 7.0.0 → 7.0.4; lädt nun `System.Security.Cryptography.Pkcs` 9.0.21.
- `Microsoft.AspNetCore.OpenApi`: 10.0.5 → 10.0.15; lädt nun `Microsoft.OpenApi` 2.13.0.
- `Microsoft.AspNetCore.Mvc.Testing`: 10.0.9 → 10.0.15, passend zur ASP.NET-Core-Version.

Nach einem frischen Restore meldet `dotnet list BITE/BITE.slnx package --vulnerable --include-transitive --no-restore` am 1. Dezember 2026 für keines der sechs Backend-Projekte bekannte verwundbare Pakete. Die Prüfung umfasst auch indirekte Abhängigkeiten; Sicherheitswarnungen werden nicht unterdrückt. Die bisherigen 54 Tests wurden nach dem Update erneut erfolgreich ausgeführt.

OAuth-Login, Restaurantzuordnung im Frontend, Diagramme und die Anpassung der alten benutzergebundenen CI-Runner sind weiterhin offene Arbeitsschritte. Die Projektangabe erlaubt eine simulierte Restaurantzuordnung beim OAuth-Login; daraus folgt keine Pflicht zur Umstellung der gesamten API auf Bearer-Tokens.
