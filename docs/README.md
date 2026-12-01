# Projektübersicht und Dokumentationswegweiser

Stand: 1. Dezember 2026. Diese Übersicht basiert auf dem Repository und den mitgelieferten Unterlagen. Sie ist eine Orientierung, kein vollständiger Code-Review. Nach den Backend-Ergänzungen wurden 21 Unit- und 33 Integrationstests erfolgreich ausgeführt; Details stehen unter [Backend-Anbindung für das Frontend](BACKEND-FRONTEND.md).

## Gezielt lesen

Für neue Arbeitsschritte zuerst diese Übersicht lesen, danach nur die zum Thema gehörenden Quellen und Implementierungen. Nicht bei jeder Aufgabe alle PDFs oder beide BookShop-Projekte einlesen. Bei Detailfragen und Abnahmekriterien gilt die Originalangabe; diese Zusammenfassung ersetzt sie nicht.

1. Anforderungen: [Projektangabe](Angabe-Projekt-SWK4-WEA4.pdf), besonders Seiten 1–9 und 11–14.
2. Angular-Konzepte schnell nachschlagen: [BookShop-Konzepte](Uebungen/Angular-BookShop-Konzepte.pdf).
3. Implementierungsbeispiele: gezielt die betroffenen Komponenten und Services in `Uebungen/BookShop-Template/src/app/` öffnen.
4. Schrittweise Erklärungen: die passende Angular-Übung verwenden.
5. Vorlesungsfolien nur bei konkretem Grundlagenbedarf lesen.

## Bestehendes Projekt

BITE vermittelt Essensbestellungen zwischen Kunden und Restaurants. Der zentrale Ablauf ist: Restaurants suchen, Speisekarte anzeigen, Speisen auswählen, Preis inklusive Lieferung abfragen, bestellen und Bestellstatus verfolgen. Restaurants verwalten ihre Daten und Speisekarten und ändern Bestellzustände.

| Bereich | Ort | Inhalt |
| --- | --- | --- |
| Web-API | `BITE/` | ASP.NET Core/.NET 10, Controller, DTOs, Mapper, API-Key-Filter, OpenAPI und Webhook-Worker |
| Geschäftslogik | `BITE.Application/` | Validierung, Restaurant-/Menüverwaltung, Bestellungen, Preis- und Distanzberechnung |
| Datenmodell | `BITE.Core/` | Restaurants, Adressen, Menüs, Speisen, Kategorien, Zutaten, Öffnungszeiten, Lieferbedingungen, Bestellungen und Tokens |
| Datenzugriff | `Bite.Infrastructure/` | ADO.NET, DAO-Interfaces und Implementierungen für SQL Server; kein Entity Framework |
| Datenbank | `compose.yaml`, `scripts/` | SQL Server 2022 per Docker, Schema und Seed-Daten, separater Initialisierungscontainer |
| Tests | `BITE.UnitTests/`, `BITE.IntegrationTests/` | xUnit; unter anderem Koordinaten, Restaurants, Bestellpreise, Öffnungszeiten, Kategoriebeziehungen und Webhooks |
| API-Beispiele | `bruno/` | Requests inklusive Umgebungsdefinition für manuelle API-Abläufe |
| Historie | Root-`README.md`, `team-meetings/`, `Bite.puml`, `images/` | Backend-Entscheidungen, alte Demonstrationsabläufe und Modelle |
| Frontend | `Bite.Frontend/` | Angular-Grundgerüst mit Routing und CSS; fachliche BITE-Seiten folgen. Beide BookShop-Verzeichnisse bleiben Lehrbeispiele. |

Die Solution liegt unter `BITE/BITE.slnx`; `global.json` verlangt .NET SDK 10.0.100 mit `latestFeature`-Rollforward. Lokale API-Profile verwenden HTTP-Port 5073 beziehungsweise HTTPS-Port 7145. Die Datenbank benötigt `MSSQL_SA_PASSWORD`; Anwendung und Datenbank müssen passend konfiguriert werden. Die Backend-Ergänzungen wurden gegen einen separaten SQL-Server-Testcontainer geprüft.

### Für das Frontend relevante Schnittstellen

| Aufgabe | Vorhandene API |
| --- | --- |
| Restaurants anzeigen/registrieren | `GET` / `POST /api/restaurants` |
| Liefernde Restaurants suchen | `POST /api/restaurants/search` mit Koordinaten, optional `onlyOpen` und `limit`; Antwort nach Entfernung sortiert |
| Restaurantdetail | `GET /api/restaurants/{restaurantId}` |
| Speisekarten lesen | `GET /api/restaurants/{restaurantId}/menus` und `.../menus/{menuId}` |
| Preisvorschau | `POST /api/restaurants/{restaurantId}/orders/quote` |
| Bestellen | `POST /api/restaurants/{restaurantId}/orders` |
| Kundenstatus | `GET /api/orders/status/{token}` |
| Restaurantbestellungen | `GET /api/restaurants/{restaurantId}/orders` mit API-Key |
| Bestellstatus ändern | `PATCH /api/restaurants/{restaurantId}/orders/{orderId}` mit API-Key |
| Bestellstatistik | `GET /api/restaurants/{restaurantId}/orders/statistics?from=2026-01-01&to=2026-12-31` mit API-Key |

Weitere Controller verwalten Kategorien, Zutaten, Speisen, Öffnungszeiten und Lieferbedingungen. Für genaue Bodies, Antworten und Zugriffsregeln die jeweiligen Controller, DTOs und Bruno-Requests lesen.

Restaurant-API-Keys werden bei Registrierung einmalig ausgegeben und als SHA256-Hash gespeichert; geschützte Aufrufe verwenden `X-Api-Key`. Kunden benötigen für die Statusabfrage den Bestelltoken. Preise und Lieferkosten berechnet das Backend; der Client übermittelt Artikel-IDs und Mengen. Bestellungen speichern Preis-/Artikeldaten als Momentaufnahme. Webhooks werden persistent vorgemerkt und mit maximal fünf Versuchen versendet; der Worker pausiert zwischen Durchläufen 30 Sekunden.

### Stand der Frontend-Vorbereitung und verbleibende Punkte

- Browserzugriff: CORS ist konfigurierbar; die lokalen Launch-Profile erlauben `http://localhost:4200`. Produktionsursprünge müssen explizit konfiguriert werden. Angular soll lokal die HTTPS-API oder einen Entwicklungsproxy verwenden.
- Login: Die API verwendet Restaurant-API-Keys; OAuth/OIDC und die Zuordnung eines angemeldeten Benutzers zu einem Restaurant sind noch nicht integriert. Laut Angabe darf die Zuordnung für die Übung simuliert werden. Ein Frontend-Guard ersetzt keine API-Zugriffskontrolle.
- Suche: Liefergebiet, Entfernungssortierung, Filter „derzeit geöffnet“ und optionale Ergebnisbegrenzung sind implementiert. Die Antwort enthält Entfernung und Öffnungsstatus. Sonderöffnungszeiten haben Vorrang; die gemeinsame Restaurantzeitzone ist konfigurierbar.
- Statistik: Der API-Key-geschützte Endpunkt liefert Bestellanzahl und Bestellwert, gruppiert nach aktuellem Status beziehungsweise UTC-Bestelltag, für einen gewählten Zeitraum.
- Restaurantbestellungen enthalten jetzt ihre `id`, damit das Frontend den Statusänderungs-Endpunkt aufrufen kann.
- Zugriffe: Einzelne Speisen-/Zutaten-Leseendpunkte sind API-Key-geschützt, die Menü-Leseendpunkte dagegen öffentlich. Den Kundenablauf auf die tatsächlichen DTOs abstimmen.
- CI: `.github/workflows/` enthält benutzergebundene Jobs und selbst gehostete Runner aus der bisherigen Zusammenarbeit. Für das eigene Repository später prüfen und anpassen.
- Altbestand: Einige DAO-Dateien und ein DTO sind per `Compile Remove` vom Build ausgeschlossen. Sie wurden bei dieser Dokumentationsbereinigung nicht entfernt.

## Unterlagen nach Zweck

| Unterlage | Seiten | Verwendung |
| --- | ---: | --- |
| `Angabe-Projekt-SWK4-WEA4.pdf` | 14 | Verbindliche fachliche und technische Projektanforderungen, Dokumentation und Bewertung |
| `Uebungen/Angular-BookShop-Konzepte.pdf` | 13 | Kompakter Einstieg: Routing, Komponentenkommunikation, Signals, Services, HTTP, Formulare, Storage, OAuth |
| `Uebungen/Übung-Angular-1.pdf` | 18 | Grundlagen und erster BookShop-Aufbau; bei Grundlagenfragen heranziehen |
| `Uebungen/Übung-Angular-2.pdf` | 25 | Erweiterungen wie Formulare, Suche, Bilder, Warenkorb und Login |
| `Uebungen/ue2-keycloak Setup.pdf` | 5 | Konfiguration des Identity Providers für den Login-Schritt |
| `Uebungen/Angular Projekt.pdf` | 1 | Übersicht über Dateien und Verzeichnisse eines Angular-Projekts |
| `Uebungen/Screenshots.pdf` | 9 | Visuelle Referenz zu verschiedenen BookShop-Ausbaustufen |
| `Vorlesung/03 Angular - 5.8.pdf` | 147 | Umfangreiches Angular-Nachschlagewerk; nur passende Abschnitte |
| `Vorlesung/04 TypeScript - 5.8.pdf` | 26 | Sprachgrundlagen bei Bedarf |
| `Vorlesung/05 OAuth u. OpenID - 5.8.pdf` | 40 | Grundlagen für Authentifizierung und Autorisierung |
| `Vorlesung/01 Einführung - 5.8.pdf` | 11 | Allgemeiner Vorlesungskontext; kein Standardlesestoff für die Implementierung |
| `Vorlesung/02 WebSockets, HTTP2-3 - 5.8.pdf` | 68 | Vertiefung zu Protokollen; für den ersten REST-Frontend-Ausbau nicht erforderlich |
| `Vorlesung/06 Progressive Web Applications - 5.8.pdf` | 50 | Optionales PWA-/Offline-/Push-Thema; derzeit kein geplanter Arbeitsschritt |
| `Vorlesung/07 SSL - 5.8.pdf` | 48 | TLS-Hintergrundwissen; bei Transport-/Deploymentfragen |

Die Beispiele enthalten eigene BookShop-Serveradressen und Auth-Konfigurationen. Diese nicht unverändert in BITE übernehmen. Die Paketversionen der beiden Beispiele unterscheiden sich: `BookShop` verwendet laut `package.json` Angular `^22.2.0`, `BookShop-Template` `^22.0.0` und zusätzlich `angular-oauth2-oidc`. Das ist eine Bestandsbeschreibung, keine Festlegung der späteren BITE-Version.

### Warum zwei BookShop-Projekte bleiben

- `Uebungen/BookShop/`: kleinerer Übungsstand mit Home, Liste, Details, Bewertung, Routing und HTTP-Anbindung; hilfreich zum schrittweisen Lernen.
- `Uebungen/BookShop-Template/`: trotz des Namens der umfangreichere Stand mit mehreren Formularvarianten, Suche, Warenkorb, Login und Guard; primäre Implementierungsreferenz.

Die Projekte sind nicht austauschbar. Gemeinsame Konfigurationsdateien, Lockfiles und Assets bleiben erhalten, damit jedes Beispiel eigenständig installierbar bleibt. Die Lauf- und Buildfähigkeit der Beispiele wurde nicht geprüft.

## Ergebnis der Bereinigung

- Entfernt: `Uebungen/BookShop-Template/.angular/` mit 38 generierten Cache-Dateien (5.758.707 Bytes). Diese enthalten keine eigenständigen Lehrinhalte und werden bei Bedarf neu erzeugt.
- Ergänzt: `.angular/` in der zentralen `.gitignore`, damit solche Cache-Dateien künftig nicht eingecheckt werden.
- PDF-Dateien: keine byteidentischen Duplikate gefunden. Thematische Überschneidungen zwischen Folien, Anleitung, Kurzfassung und Screenshots erfüllen unterschiedliche Lernzwecke; deshalb erhalten und hier priorisiert.
- Ein identisches Favicon in beiden eigenständigen Beispielen bleibt absichtlich erhalten.
- Root-README: Classroom-Badge durch aktuellen Projekteinstieg ersetzt; die gemeinsame Backend-Dokumentation bleibt erhalten.
- Beim Beginn dieser Bestandsaufnahme war der gesamte `docs/`-Ordner unversioniert.

## Vorgeschlagene Reihenfolge für die gemeinsame Weiterentwicklung

1. Anforderungen und gewünschten Umfang festlegen; Seiten, Navigationswege und Datenbedarf skizzieren.
2. Backend lokal starten und die benötigten Requests prüfen; Frontend-Version, UI-Bibliothek und API-Verbindung festlegen.
3. Das inzwischen angelegte Angular-Grundgerüst um Navigation und eine erste Restaurantliste erweitern.
4. Restaurantsuche, Restaurantdetails und Speisekarten umsetzen.
5. Warenkorb, Lieferadresse, Preisvorschau, Bestellung und Statusanzeige ergänzen.
6. Restaurantregistrierung, OAuth-Login und geschützte Verwaltungsseiten aufbauen.
7. Speisekartenverwaltung, Bestellbearbeitung und gegebenenfalls Statistik ergänzen.
8. Fehlerzustände, Validierung, Bedienbarkeit und Dokumentation abschließen.

Die Angabe verlangt Angular ab Version 21, REST-Anbindung mit selbst geschriebenen Backend-Services, eine geeignete UI-/CSS-Bibliothek und OAuth. Für die spätere Abgabe sind unter anderem Architektur, Navigation, bebilderte Szenarien und Fehlerbehandlung zu dokumentieren. Auf Seite 13 stehen außerdem Vorgaben zur Kennzeichnung und zum zulässigen Modus der KI-Nutzung; diese bei einer weiterhin benoteten Abgabe berücksichtigen.

Diese Reihenfolge ist ein Vorschlag. Die Umsetzung erfolgt in einzeln besprochenen Schritten. Das anschließend mit Angular CLI angelegte Frontend-Grundgerüst lässt sich mit `npm run build` erfolgreich bauen.
