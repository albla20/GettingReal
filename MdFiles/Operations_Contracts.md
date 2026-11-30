# Operationskontrakter – Vekto

Kontrakterne er skrevet efter Larman. De er knyttet til **systemoperationer** og bygger på **domænemodellen** (`Bruger`, `Admin`, `Vagt`, `VagtBytteAnmodning`, `VagtFrigivelse`) og ikke på DCD'et. Postbetingelserne er deklarative og i datid. De bruger kun Larmans tre kategorier: **instans oprettet/slettet**, **attribut ændret** og **association dannet/brudt**. Der bruges kun koncepter, attributter og associationer, som findes i domænemodellen.

I kontrakterne er `u` den bruger, der udfører operationen.

---

## OK1: requestSwap

**Operation:** `requestSwap(vagt : Vagt, medarbejder : Bruger)`

**Krydsreferencer:** UC2

**Præbetingelser:**
- `u` er associeret med `vagt` (tildeles).
- `medarbejder` er ikke den samme som `u`.

**Postbetingelser:**
- En instans `anmodning` af `VagtBytteAnmodning` blev oprettet.
- `anmodning` blev associeret med `vagt`.
- `anmodning` blev associeret med `u` som anmoder.
- `anmodning` blev associeret med `bruger` som medarbejder.
- `anmodning.anmodetDato` blev sat til det aktuelle tidspunkt.
- `anmodning.status` blev sat til `SENT`.

---

## OK2: releaseShift

**Operation:** `releaseShift(vagt : Vagt, årsag : String)`

**Krydsreferencer:** UC4

**Præbetingelser:**
- `u` er associeret med `vagt` (tildeles).

**Postbetingelser:**
- En instans `frigivelse` af `VagtFrigivelse` blev oprettet.
- `frigivelse.årsag` blev sat til `årsag`.
- `frigivelse.frigivetDato` blev sat til det aktuelle tidspunkt.
- `frigivelse.status` blev sat til `RELEASED`.
- `frigivelse` blev associeret med `vagt` (vedrører).
- `frigivelse` blev associeret med `u` (foretager).
- Associationen mellem `vagt` og `u` (tildeles) blev brudt.
- `vagt.status` blev sat til `LEDIG`.

---

## OK3: takeShift

**Operation:** `takeShift(vagt : Vagt)`

**Krydsreferencer:** UC7

**Præbetingelser:**
- `vagt.status` er `LEDIG`.

**Postbetingelser:**
- `vagt` blev associeret med `u` (tildeles).
- `vagt.status` blev sat til `TILDELT`.
- Hvis der fandtes en `VagtFrigivelse` `frigivelse` for `vagt` med status `RELEASED`, blev `frigivelse.status` sat til `TAKEN_OVER`.

---

## OK4: assignUserToShift

**Operation:** `assignUserToShift(bruger : Bruger, vagt : Vagt)`

**Krydsreferencer:** UC3

**Præbetingelser:**
- `u` er en `Admin`.
- `vagt.status` er `LEDIG`.

**Postbetingelser:**
- `vagt` blev associeret med `bruger` (tildeles).
- `vagt.status` blev sat til `TILDELT`.
- Hvis der fandtes en `VagtFrigivelse` `frigivelse` for `vagt` med status `RELEASED`, blev `frigivelse.status` sat til `TAKEN_OVER`.

---

## OK5: createShift

**Operation:** `createShift(dato : Date, planlagtStart : Time, planlagtSlut : Time)`

**Krydsreferencer:** (angiv UC)

**Præbetingelser:**
- `u` er en `Admin`.

**Postbetingelser:**
- En instans `vagt` af `Vagt` blev oprettet.
- `vagt.dato` blev sat til `dato`.
- `vagt.planlagtStart` blev sat til `planlagtStart`.
- `vagt.planlagtSlut` blev sat til `planlagtSlut`.
- `vagt.status` blev sat til `LEDIG`.

---

## OK6: deleteShift

**Operation:** `deleteShift(vagt : Vagt)`

**Krydsreferencer:** (angiv UC)

**Præbetingelser:**
- `u` er en `Admin`.

**Postbetingelser:**
- Associationen mellem `vagt` og en eventuel `Bruger` (tildeles) blev brudt.
- Alle `VagtFrigivelse`- og `VagtBytteAnmodning`-instanser, der var associeret med `vagt`, blev slettet.
- Instansen `vagt` blev slettet.

---

## OK7: createUser

**Operation:** `createUser(fornavn : String, efternavn : String, brugernavn : String, kodeord : String, rolle : String)`

**Krydsreferencer:** UC8, UC12

**Præbetingelser:**
- `u` er en `Admin`.
- Der findes ikke allerede en `Bruger` med samme `brugernavn`.

**Postbetingelser:**
- En instans `bruger` af `Bruger` blev oprettet.
- `bruger.fornavn`, `bruger.efternavn`, `bruger.brugernavn`, `bruger.kodeord` og `bruger.rolle` blev sat til de tilsvarende parametre.
- Hvis `rolle` er admin, blev `bruger` oprettet som en instans af `Admin`.

---

## OK8: editUser

**Operation:** `editUser(bruger : Bruger, fornavn : String, efternavn : String, brugernavn : String, kodeord : String, rolle : String)`

**Krydsreferencer:** UC11

**Præbetingelser:**
- `u` er en `Admin`.
- Hvis `brugernavn` er ændret, findes der ikke allerede en anden `Bruger` med det `brugernavn`.

**Postbetingelser:**
- `bruger.fornavn`, `bruger.efternavn`, `bruger.brugernavn`, `bruger.kodeord` og `bruger.rolle` blev sat til de tilsvarende parametre.

---

## OK9: deleteUser

**Operation:** `deleteUser(bruger : Bruger)`

**Krydsreferencer:** UC9

**Præbetingelser:**
- `u` er en `Admin`.

**Postbetingelser:**
- Associationerne mellem `bruger` og de `Vagt`, som `bruger` var tildelt, blev brudt.
- `status` blev sat til `LEDIG` på de `Vagt`, som `bruger` var tildelt.
- Alle `VagtFrigivelse`- og `VagtBytteAnmodning`-instanser, der var associeret med `bruger`, blev slettet.
- Instansen `bruger` blev slettet.

---

## Uden kontrakt

- **logIn og logOut (UC1):** Domænemodellen har intet koncept eller attribut for, at en bruger er logget ind. En postbetingelse som "bruger blev logget ind" ændrer ikke noget i domænemodellen og kan derfor ikke skrives som en Larman-postbetingelse. Se forbehold.
- **UC10:** Er adgang til admin-funktioner, ikke en tilstandsændring.
- **Læseoperationer** (se vagtplan, se ledige vagter): ændrer ikke tilstand.

## Forbehold

- **Multiplicitet Bruger–Vagt:** Domænemodellen har `1` på `Bruger`-siden af "tildeles", så en `Vagt` skal altid have præcis én `Bruger`. Det er i strid med OK2, OK5, OK6 og OK9, hvor en vagt er ledig, og med at en ny vagt oprettes uden bruger. Kontrakterne forudsætter `0..1`. Ret multipliciteten i domænemodellen.
- **Login:** Hvis I vil have en kontrakt til `logIn`, skal domænemodellen have et koncept for det, fx en `Session`, som oprettes ved login og slettes ved logout. Ellers skal I lade `logIn` og `logOut` være uden kontrakt.
- **Brugernavn:** I har sagt, at login sker med initialer + password. Domænemodellen har `brugernavn` og ikke `initials`. Jeg har brugt `brugernavn` og forudsat, at det er initialerne. Skal `brugernavn` være unikt, er det en præbetingelse i OK7 og OK8.
- **Anmoder og medarbejder (OK1):** Domænemodellen har kun én ikke-navngiven association mellem `VagtBytteAnmodning` og `Bruger`. Den kan ikke skelne mellem anmoder og medarbejder. Giv den to associationer med rollenavne.
- **Multiplicitet på VagtBytteAnmodning:** `0..*` på både `Bruger`- og `Vagt`-siden betyder, at en anmodning kan høre til mange vagter og mange brugere. Kontrakten forudsætter præcis én `Vagt`, én anmoder og én medarbejder.
- **Status-værdier:** Domænemodellen viser kun attributten `status`, ikke værdierne. Jeg har antaget `SENT` (anmodning), `RELEASED` og `TAKEN_OVER` (frigivelse) og `LEDIG` og `TILDELT` (vagt). Ret dem, så de passer til jer.
- **Admin og rolle:** `Bruger.rolle` og underklassen `Admin` siger det samme to gange. Vælg én måde, og ret "`u` er en `Admin`" og OK7 derefter. `Admin.adminRettigheder` sættes ikke i OK7, fordi værdien er ukendt.
- **OK6 og OK9:** At tilknyttede `VagtFrigivelse` og `VagtBytteAnmodning` slettes er et designvalg. `VagtFrigivelse` skal have præcis én `Bruger` og én `Vagt`, så de kan ikke blive stående uden dem.
- **Operationsnavne:** Navnene er engelske, men koncepterne er danske, som i domænemodellen. Navnene skal passe til jeres SSD'er.
- **Krydsreferencer:** Jeg kender ikke jeres UC for at oprette og slette vagter (OK5, OK6).
