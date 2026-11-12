# Operationskontrakter – Vekto

Kontrakterne er lavet efter Larman og bygger på use casene og jeres DCD (`User`, `Shift`, `ShiftSwapRequest`, `ShiftRelease`).

Postbetingelser skrives i datid og beskriver kun ændringer i tilstanden: **instans oprettet/slettet**, **attribut ændret** og **association dannet/brudt**.

Operationer, der kun læser data (`User.getShiftSchedule()` i UC1 og `User.getAvailableShifts()` i UC7), ændrer ikke tilstand og har derfor ingen kontrakt.

---

## OK1: logIn

**Operation:** `User.logIn(username : String, password : String) : boolean`

**Krydsreferencer:** UC1, UC2, UC3, UC4, UC5, UC7, UC10

**Præbetingelser:**
- Brugeren er ikke logget ind.
- Der findes en `User` med det angivne `username`.

**Postbetingelser:**
- Brugeren blev logget ind, hvis `username` og `password` passede til en `User`.
- Hvis brugerens `role` er admin, får brugeren adgang til admin-funktioner (UC10).

---

## OK2: logOut

**Operation:** `User.logOut() : void`

**Krydsreferencer:** UC1, UC2, UC3, UC4, UC6

**Præbetingelser:**
- Brugeren er logget ind.

**Postbetingelser:**
- Brugeren blev logget ud.

---

## OK3: send (byt vagt)

**Operation:** `ShiftSwapRequest.send() : void`

**Krydsreferencer:** UC2

**Præbetingelser:**
- Der findes en `ShiftSwapRequest` `request`, som er associeret med en `shift`, en `requester` og en `colleague`.
- `requester` er den medarbejder, der er logget ind, og er knyttet til `shift`.
- `colleague` er ikke den samme som `requester`.

**Postbetingelser:**
- `request.requestedAt` blev sat til det aktuelle tidspunkt.
- `request.status` blev sat til `SENT`.

---

## OK4: assignUser (tildel vagt)

**Operation:** `Shift.assignUser(user : User) : void`

**Krydsreferencer:** UC3

**Præbetingelser:**
- Ejeren er logget ind (`role` er admin).
- `shift` er ledig, dvs. `shift.isAvailable()` er sand.

**Postbetingelser:**
- `shift` blev associeret med `user`.

---

## OK5: takeShift

**Operation:** `User.takeShift(shift : Shift) : void`

**Krydsreferencer:** UC3 (alternativt scenarie), UC7

**Præbetingelser:**
- Brugeren er logget ind.
- `shift` er ledig, dvs. `shift.isAvailable()` er sand.

**Postbetingelser:**
- `shift` blev associeret med brugeren.
- Hvis der fandtes en `ShiftRelease` for `shift`, blev dens `status` sat til `TAKEN_OVER`.

---

## OK6: release (afmeld vagt)

**Operation:** `Shift.release(reason : Reason) : ShiftRelease`

**Krydsreferencer:** UC4

**Præbetingelser:**
- Den medarbejder, der er logget ind, er knyttet til `shift`.

**Postbetingelser:**
- En instans `release` af `ShiftRelease` blev oprettet.
- `release.reason` blev sat til `reason` (`UNAVAILABLE` eller `SICK`).
- `release.releasedAt` blev sat til det aktuelle tidspunkt.
- `release.status` blev sat til `RELEASED`.
- `release` blev associeret med `shift`.
- `release.releasedBy` blev sat til den medarbejder, der var knyttet til `shift`.
- Associationen mellem `shift` og medarbejderen blev brudt, så `shift` er ledig.

---

## Use cases uden kontrakt

- **UC8, UC9, UC11 og UC12** (tilføj, fjern, rediger og opret medarbejder): DCD'et har ingen operationer eller klasser til at oprette, ændre eller slette brugere.
- **UC13 og UC14** (start og stop vagt): DCD'et har ingen klasse til de faktiske timer.

## Forbehold

- **OK3:** DCD'et har ingen operation, der opretter en `ShiftSwapRequest`. Kontrakten forudsætter derfor, at anmodningen allerede findes. Hvis I tilføjer en operation til at oprette den, skal den have en kontrakt med "instans oprettet".
- **OK3:** UC2 beskriver ikke, at kollegaen kan acceptere eller afvise, så `accept()` og `reject()` har ingen kontrakt.
- **OK6:** Jeg har valgt, at en frigivet vagt bliver ledig med det samme, så `ReleaseStatus.PENDING` ikke bruges. Hvis I hellere vil have, at vagten først bliver ledig, når nogen overtager den, skal postbetingelserne ændres.
- **OK1 og OK4:** Admin-adgang bygger på `User.role`, fordi DCD'et ikke har `Owner` og `Employee`.
- **`Reason`:** Enum'en bruges i OK6, men den er ikke defineret i jeres DCD-kode, så den vises ikke i diagrammet.
- Klassenavne og operationer er på engelsk, så de passer til DCD'et. Teksten er på dansk som jeres use cases.