# BITE – Bestell- und Informationssystem für Takeaway-Essen

Das gemeinsam entwickelte Backend wird in diesem Repository um ein Angular-Frontend erweitert. Die weitere Entwicklung erfolgt außerhalb von GitHub Classroom.

Einstieg: [Projektübersicht und Dokumentationswegweiser](docs/README.md). Dort stehen der aktuelle technische Stand, die Einordnung der Angular-Unterlagen und die nächsten Entwicklungsschritte. Die folgenden Abschnitte enthalten die bisherige Backend-Dokumentation und die Antworten zur ursprünglichen Projektarbeit.

# Projektstruktur

## BITE.Api

`BITE.Api` enthält die Web-API-Schicht des Projekts. Dazu gehören `Program.cs`, die Controller, DTOs, Mapper, Filter, Status-Informationen und die BackgroundServices.

## BITE.Application

`BITE.Application` enthält die Geschäftslogik der Anwendung.

Die API ruft die Application-Services auf. Diese prüfen Eingaben, koordinieren DAO-Aufrufe und entscheiden, welches Ergebnis an die API zurückgegeben wird.

## BITE.Core

`BITE.Core` enthält die zentralen Domain-Klassen und Enums des Projekts.

## BITE.Infrastructure

`BITE.Infrastructure` enthält die Datenzugriffsschicht -> Ist zuständig für Kommunikation mit der Datenbank. Implementiert die DAO-Klassen.

## BITE.IntegrationTests

`BITE.IntegrationTests` enthält Tests, die mehrere Schichten gemeinsam prüfen.

Dazu gehören Controller-Tests, DAO-Tests und Webhook-Tests.

Beispiele:

- `OpeningTimesControllerTests`
- `OrdersControllerTests`
- `RestaurantControllerTests`
- `WebhookDeliveryProcessorTests`

Wir haben uns gegen eigene Tests für `AdoTemplate` entschieden, weil dessen Funktionalität ohnehin durch die ADO-DAO-Klassen indirekt mitgetestet wird.

---

## BITE.UnitTests

`BITE.UnitTests` enthält Tests für kleinere, isolierte Bestandteile des Projekts.

Beispiele:

- Tests für Controllerlogik
- Tests für Core-Entities
- Tests für Infrastructure-Komponenten

Ein Beispiel ist `CoordinatesEntityTests`, wo die Validierung der Koordinaten geprüft wird.


# Beantwortung der Fragen

## 1. Für welches Datenmodell haben Sie sich entschieden?

![ER-Diagramm](images/ER-Diagramm.png)

### Menus, MenuItems, Ingredients und Categories

Jedes Restaurant führt seine eigenen Categories. Diese funktionieren wie Tags und können MenuItems zugeordnet werden. Categories können daher auch eigenständig existieren.

MenuItems werden einem Restaurant zugeordnet, damit ein Kunde bei einem Restaurant nur jene MenuItems bestellen kann, die auch tatsächlich zu diesem Restaurant gehören.

MenuItems können nicht ohne ein Menu existieren. Jedes Menu hat also seine eigenen MenuItems. Das führt allerdings zu Duplikaten, wenn ein MenuItem in mehreren Menus vorkommen soll.

Wir haben uns ursprünglich dafür entschieden, weil wir dachten, dass dadurch das Löschen von MenuItems bzw. Menus einfacher wird. Rückblickend wäre es besser gewesen, wenn wir auch MenuItems von Menus entkoppelt hätten, ähnlich wie bei Categories. Dasselbe gilt für Ingredients, die wir ebenfalls fix mit MenuItems verheiratet haben.

### OpeningTimes

Ein Restaurant kann für jeden Wochentag mehrere OpeningTimes erstellen. Dadurch lassen sich z. B. Mittagspausen abbilden.

Zusätzlich können Restaurants Special Opening Times festlegen. Diese sind daran erkennbar, dass das Datumsfeld gesetzt ist. Außerdem gibt es ein Boolean-Feld `IsClosed`. Dadurch lassen sich spezielle Öffnungszeiten, wie verkürzte Öffnungszeiten an Feiertagen oder Abwesenheiten während des Betriebsurlaubs, abbilden.

Sobald das Datumsfeld gesetzt ist, übertrumpft dieser Datensatz die regulären Öffnungszeiten.

### DeliveryTerms

Ein Restaurant kann mehrere DeliveryTerms für unterschiedlich große Lieferumkreise angeben. Jeder Lieferumkreis besitzt eine `MaxDistance` und die dazugehörigen Lieferkosten.

Liegt die Lieferadresse außerhalb der äußersten `MaxDistance`, wird dorthin nicht geliefert.

### OrderItems

OrderItems referenzieren immer ein MenuItem und enthalten zusätzlich eine Quantity, um den Preis zu bestimmen.

Die Referenz auf MenuItems erfolgt über deren Id. Diese ist nullable, damit MenuItems gelöscht werden können, ohne dass bestehende OrderItems gelöscht werden oder das Löschen verhindern.

### OrderStatusToken

Wir wollten einfach nur mitteilen, dass das ziemlich cool zu implementieren war ;-)

Tokens werden nicht gehashed. Stattdessen wird ein zufälliger String generiert. Hashing wird dadurch überflüssig.

### Customers

Die Abwesenheit einer Customer-Klasse ist Absicht.

Wir dachten uns zu Beginn, dass wir eine super coole App schreiben, bei der so wenige Daten wie möglich gesammelt werden. Damit wollten wir die große Zielgruppe der privacy-affinen Menschen ansprechen.

Heute sammelt ja jeder immer überall Daten. NUR NICHT WIR! Das wird auch unser Slogan.

### WebhookDelivery

Für WebhookDelivery wurde eine eigene Tabelle in der Datenbank angelegt. Beim Erstellen einer Order wird dort ein Eintrag zur Bestellung hinterlegt.

Zusätzlich speichern wir Daten zur Überprüfung, ob die Benachrichtigung über eine eingegangene Bestellung tatsächlich an die angegebene URL geschickt wurde. Das geschieht über einen BackgroundService, der ähnlich wie ein Singleton läuft und alle 30 Sekunden prüft, ob neue Einträge vorhanden sind oder ob noch nicht gesendete Einträge verarbeitet werden müssen.

---

## 2. Workflow auf Request-Ebene

Der Workflow wird anhand eines durchgängigen Beispiels dokumentiert, von der Registrierung eines Restaurants bis zur Abfrage des Bestellstatus.

Geplanter Ablauf:

```text
getAllRestaurants
-> createRestaurant
-> updateRestaurant
-> getRestaurantById -->later getNearbyRestaurants
-> getAllMenus
1) mit 4er Restaurant -> leere liste zeigen
2) mit Pitzi flitzi
-> createMenuWithItems
1) für Restaurant 4 --> unauthorized herzeigen
2) für Restaurant 1 --> jetzt funktionierts -> ID is 6
->GetMenuById -> ID = 6
-> createMenuWithItems
1) für Restaurant 4 --> zeigen: nicht mehr unauthorized
-> createMenu --> erklären: das ist dafür, wenn man nur mal ein Menü erstellen möchte
1) für Restaurant 1
-> updateMenuTitle
1) für Restaurant 4 --> Menu-ID 7
-> getMenuById -> für Restaurant 4 zeigen, dass umbenennung funktioniert hat
1) für Restaurant 4 -> Menu-ID 7 
-> updateMenu
1) für Restaurant 4 --> Menu-ID 7
-> getMenuById
1) für Restaurant 4 --> Menu-ID 7


-> getAllMenuItems
1) für Restaurant 4 -> Menu 7

-> createMenuItem
1) für Restaurant 4 -> Menu 7

-> updateMenuItem
1) für Restaurant 4 -> Menu 7 -> MenuItem 53

-> getAllMenuItems
1) für Restaurant 4 -> Menu 7



-> getAllCategories
1) für Restaurant 1

->getCategoriesForMenuItems
1) Restaurant 1, Menu 1, MenuItem 1

-> replaceCategoriesForMenuItemAsync
1) für Restaurant 1 -> Menu-ID 1 -> MenuItem-ID 1

->getCategoriesForMenuItems
1) Restaurant 1, Menu 1, MenuItem 1

-> createCategory
1) für Restaurant 4

-> getAllCategories
1) für Restaurant 4

->updateCategory
1) für Restaurant 4 -> Category 10

-> getAllCategories
1) für Restaurant 4

-> getAllIngredients
1) für Restaurant 1, 1, 1

-> createIngredient
1) für Restaurant 4 -> menu 7 -> menuItem 52
--> wir sagen dazu, dass wir Duplikate zulassen

-> getIngredientById
1) für Restaurant 4 -> menu 7 -> menuItem 52 -> Ingredient 55

-> updateIngredient
1) für Restaurant 4 -> menu 7 -> menuItem 52 -> ingredient 55


-> getAllOpeningTimes
1) für Restaurant 1

-> getEffectiveOpeningTimes
1) für Restaurant 1 --> mit value date -> wir zeigen, dass zu Weihnachten laut normaler öffnungszeit offen wäre,

-> createSpecialOpeningTimes
1) für Restaurant 1 --> special opening time für weihnachten -> geschlossen

-> getEffectiveOpeningTimes
1) zegen -> jetzt wird die Special Opening time angezeigt

-> createOpeningTimes
1) für Restaurant 4

-> getAllOpeningTimes
1) für Restaurant 4

-> updateOpeningTimes
1) für Restaurant 4

-> getAllOpeningTimes
1) für Restaurant 4

-> getAllDeliveryTerms
1) für Restaurant 1

-> getAllDeliveryTerms
1) für Restaurant 4

-> createDeliveryTerms
1) für Restaurant 4

-> getAllDeliveryTerms
1) für Restaurant 4

-> updateDeliveryTerms 
1) für Restaurant 4 -> DeliverTerms-ID 6

-> getAllDeliveryTerms
1) für Restaurant 4

-> getNearbyRestaurants
--> zeigen, dass das neue Restaurant jetzt angezeigt wird

-> getAllOrders
1) für Restaurant 4

-> get Quote
1) für Restaurant 4
--> customerOrderToken ist leer -> das bedeutet, dass kein Eintrag in der Orders Tabelle vorgenommen wurde

-> getAllOrders
1) für Restaurant 4

-> createOrder
1) für Restaurant 4 
--> dann customerOrderToken in EnvironmentVariable einsetzen

-> getOrderByToken
--> wir verweisen auf Zustand: Pending

-> updateOrder
1) für Restaurant 4 -> Order ID 4 -> auf Status: "InDelivery"

-> getOrderById
1) für Restaurant 4 -> Order ID 4 -> statuswechsel zeigen
--> erklären, dass der Statuswechsel auch mittels Token funktioniert
--> Token für vorherigen Zustand in Environmentvariable eintragen

-> updateOrderStatusViaToken
1) für Restaurant 4 -> Order ID 4 -> zeigen, dass Token invalid, weil vorheriger Status

-> updateOrderStatusViaToken
1) wiederholen, aber mit Token für "Delivered"

-> getOrderById
1) für Restaurant 4 -> Order ID 4 -> statuswechsel zeigen

-> Webhook checken bzw. DB in Visual Studio herzeigen

```
Jetzt wird gelöscht:

```text
NACH JEDEM SCHRITT: getALL

-> delete Ingredient
1) für Restaurant 4, Menu 7, MenuItem 52

-> delete Category
1) für Restaurant 4, Category 10

-> delete Menu
1) für Restaurant 4 -> menu 7
-> zeigen, dass MenuItems auch verschwinden
-> mit getAllOrders zeigen, dass MenuItemId bei OrderItem NULL geworden ist

delete Restaurant
-> verschwinden dann DeliveryTerms und OpeningTimes?
-> prüfen, wie es sich mit Orders verhält
```

---

## 3. Wie stellen Sie sicher, dass manche Requests nur mit einem gültigen API-Key aufgerufen werden können?

Wir haben einen `Microsoft.AspNetCore.Mvc.Filter` angelegt.

Dieser schützt restaurant-spezifische Endpunkte, indem er die `restaurantId` aus der Route und den API-Key aus dem Header `X-Api-Key` liest. Der Request wird nur dann weitergelassen, wenn der API-Key zum jeweiligen Restaurant passt.

Die API-Keys werden beim Erstellen eines Restaurants zufällig generiert. Dem Restaurant wird der API-Key einmalig im Klartext zurückgegeben. In der Datenbank speichern wir nur den SHA256-Hash.

Bei späteren Requests wird der mitgeschickte API-Key erneut gehasht und mit dem gespeicherten Hash des Restaurants verglichen.

---

## 4. Bei welchen Teilen Ihres Systems ist eine korrekte Funktionsweise aus Sicht von BITE am wichtigsten?

### Bestellservice

Am wichtigsten ist, dass Bestellungen mit allen dazugehörigen Datensätzen korrekt in die Tabellen der Datenbank eingetragen werden.

Dafür verwenden wir DAO-Workflows mit Transactions. Zusätzlich haben wir dafür Tests erstellt.

Wichtig ist außerdem die Weiterleitung bzw. Aufteilung der Bestellinformationen an Restaurant und Kunden. Dafür verwenden wir unterschiedliche DTOs. Für Kunden und Restaurant werden unterschiedliche Tokens erstellt, über die die jeweiligen Akteure die Datensätze abrufen können.

Ein weiterer kritischer Punkt ist, dass Tokens korrekt entwertet werden. Wenn ein Token verwendet wurde, muss er in der Datenbank als `Used` gekennzeichnet werden.

---

## 5. Wie stellen Sie sicher, dass die API bei der Berechnung des Gesamtpreises korrekt arbeitet?

Wir stellen das sicher, indem der Gesamtpreis nicht vom Client übernommen, sondern serverseitig in der Application-Logic berechnet wird.

Der Client sendet bei einer Bestellung nur die `MenuItemId` und die `Quantity`. Die API lädt anschließend die aktuellen Menüartikel aus der Datenbank, validiert, ob diese zum angegebenen Restaurant gehören, und verwendet ausschließlich die dort gespeicherten Preise.

OrderItems sind von MenuItems entkoppelt. Vor dem Eintragen in die Datenbank holen wir einmalig die aktuellen Preise der MenuItems und übernehmen diese in die OrderItems. Danach sind die Preise in den OrderItems fixiert. Wenn sich MenuItem-Preise später ändern, betrifft das bestehende Bestellungen nicht mehr. Zukünftige Bestellungen verwenden dann wieder die aktuell eingetragenen Preise.

Für die Berechnung der Lieferkosten wird zusätzlich die Distanz berücksichtigt.

Wir haben Tests geschrieben, die überprüfen, ob sich die Preise ändern, wenn sich die Distanz zwischen Lieferadresse und Restaurantadresse ändert.

---

## 6. Wie stellen Sie sicher, dass alle Bestellungen tatsächlich beim Restaurant ankommen?

Wir speichern jede ausgehende Webhook-Benachrichtigung zuerst persistent in der Tabelle `WebhookDelivery`.

Ein BackgroundService verarbeitet diese Einträge anschließend unabhängig vom eigentlichen Bestell-Request. Wenn die Restaurant-API kurzfristig nicht erreichbar ist, wird der Fehler in `LastError` gespeichert, `Attempts` wird erhöht und der Versand später erneut versucht.

Erst bei erfolgreicher Zustellung wird `SentAt` gesetzt.

Dadurch gehen Bestellungen nicht verloren, wenn die Restaurant-API vorübergehend ausfällt oder die Anwendung neu gestartet wird.

---

## 7. Ein Restaurant behauptet, keine Bestellungen übermittelt zu bekommen. Wie analysieren Sie das Problem?

Zuerst würden wir in der Datenbank prüfen, ob für das Restaurant überhaupt Orders vorhanden sind und ob dazu Einträge in `WebhookDelivery` erstellt wurden.

Danach kontrollieren wir bei den WebhookDelivery-Einträgen die Felder `SentAt`, `Attempts` und `LastError`.

Wenn `SentAt` gesetzt ist, wurde der Webhook erfolgreich versendet. Wenn `SentAt` leer ist und `Attempts` größer als 0 ist, gab es Fehler bei der Versendung. Die Ursache sollte dann in `LastError` stehen.

Außerdem prüfen wir ob die `WebhookUrl` vom Restaurant korrekt ist und ob der BackgroundService läuft.

Falls nötig, könnten wir auch die Payload aus `WebhookDelivery.Payload` kontrollieren und den Webhook noch einmal manuell testen.

---

## 8. Wie haben Sie sichergestellt, dass die Lieferbedingungen möglichst einfach erweiterbar sind?

Wir haben das nicht mit Postleitzahlen, sondern mit Lieferumkreisen gelöst.

Ein Restaurant kann einfach neue Lieferumkreise hinzufügen und die Kosten für bestehende Lieferumkreise ändern.

Die relevanten Stellen im Design sind die DeliveryTerms. Dort werden Mindestwert, maximale Distanz und Lieferkosten pro Restaurant gespeichert.

---

## 9. Skalierbarkeit: Was macht Ihnen am meisten Kopfzerbrechen?

Bei starker Nutzung machen uns vor allem DB-Last, Webhooks und parallele Zugriffe Kopfzerbrechen.

Beim Erstellen einer Bestellung werden mehrere Tabellen in einer Transaction beschrieben. Wenn viele Bestellungen gleichzeitig eingehen, könnten diese vielen Schreibaktionen zur Überlastung führen.

Der BackgroundService für Webhooks könnte auch Probleme machen. Wenn viele Webhooks gleichzeitig verschickt werden müssen oder Restaurant-APIs langsam reagieren, kann sich die Tabelle WebhookDelivery schnell aufstauen.
Aktuell bearbeitet unser Backgroundservice einen Webhook nach dem anderen. Wie kann man das besser gestalten? Aktuell wartet der Service auch immer 30 Sekunden bevor er neue Webhooks bearbeitet. Dieses Intervall müsste man dann wahrscheinlich noch anpassen. (Reicht ein Backgroundservice aus?)

Zusätzlich müssen parallele Zugriffe sauber behandelt werden. Besonders bei Tokens muss verhindert werden, dass ein Token mehrfach verwendet wird.

## 10. Erfahrungen mit KI-Agenten zur Generierung von Sourcecode

Wir haben mit ChatGPT gearbeitet, nicht mit Codex.

Besonders bei Konzepten, die wir nicht in der Übung durchgemacht haben, war die KI eine große Hilfe. Bei diesen Teilen können wir im Source Code allerdings nicht immer gut beurteilen, ob die vorgeschlagenen Ansätze wirklich gut sind oder ob es bessere Lösungen gegeben hätte.

Ein Problem war, dass der Kontext bei so einem Projekt schnell zu groß wird. Die KI konnte dann oft die Zusammenhänge nicht mehr sauber erkennen.

---

## 11. Was würden Sie anders machen, wenn Sie das Projekt neu anfangen würden?

Wir würden nicht zuerst hunderte ADO-Methoden schreiben, sondern eher von den Controller-Endpunkten ausgehen und daraus ableiten, welche ADO-Methoden wirklich benötigt werden.

Dasselbe gilt für DB-Entities. Wir würden nur jene erstellen und seeden, die für den aktuellen Controller benötigt werden.

Außerdem würden wir von Anfang an GUIDs verwenden und nicht IDs.

Zusätzlich würden wir keine Extra-Ideen umsetzen wollen, wie PaymentMethods, mehrere Adressen pro Restaurant oder Allergene. Stattdessen würden wir die Requirements genauer lesen und nur das umsetzen, wofür man bezahlt wird.
