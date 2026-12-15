# Use cases

## Oversigt

| Nr. | Titel/Navn | Aktør |
|-----|------------|-------|
| UC1 | Vis vagtplanen | Medarbejder/Ejer |
| UC2 | Byt vagt med en anden medarbejder | Medarbejder |
| UC3 | Tildel vagter | Ejer |
| UC4 | Afmeld vagt | Medarbejder |
| UC5 | Log ind | Medarbejder/Ejer |
| UC6 | Log ud | Medarbejder/Ejer |
| UC7 | Se tilgængelige vagter | Medarbejder/Ejer |
| UC8 | Tilføj ny medarbejder til vagtplanen | Ejer |
| UC9 | Fjern eksisterende medarbejder fra vagtplanen | Ejer |
| UC10 | Log ind som admin bruger | Ejer |
| UC11 | Redigerer information om medarbejder | Ejer |
| UC12 | Opret login til medarbejder | Ejer |

---

## UC1 “Vis vagtplanen”

**Titel/Navn:** UC1 “Vis vagtplanen”

**Aktør:** Medarbejder/Ejer

**Forudsætninger:**

- De har en computer, hvor programmet kan køre på.
- De har et login til programmet, (sikkerhed)

**Hovedscenarier:**

- Medarbejder logger ind
- Systemet validerer login på medarbejder
- Medarbejder ser sin vagtplan
- Medarbejder kan logge ud

**Alternative Scenarier:**

**Efter-betingelser:** Vagtplanen bliver vist

---

## UC2 “Byt vagt med en anden medarbejder”

**Titel/Navn:** UC2 “Byt vagt med en anden medarbejder”

**Aktør:** Medarbejder

**Forudsætninger:**

- Medarbejderen har et login til computeren
- Medarbejderen har en bruger til systemet
- Medarbejderen kan se vagtplanen

**Hovedscenarier:**

- Medarbejder logger ind
- Systemet validerer login på medarbejder
- Medarbejder ser sin vagtplan
- Medarbejder anmoder om at bytte vagt med en anden medarbejder
- Systemet validerer byttet er sendt
- Systemet viser den ændrede vagtplan
- Medarbejder logger ud

**Efter-betingelser:**

- Systemet viser den ændrede vagtplan, når vagtplanen vises til medarbejderne.

---

## UC3 “Tildel vagter”

**Title:** UC3 “Tildel vagter”

**Scope:** Vagtplanlægningssystem

**Level:** User-goal

**Primary Actor:** Ejer

**Stakeholders and Interests:**

- Ejer: Vil hurtigt og uden fejl få bemandet alle vagter
- Medarbejder: Vil have en korrekt vagtplan uden overlappende vagter

**Preconditions:**

- Ejer er logget ind som admin
- Mindst en medarbejder er oprettet i systemet

**Success Gurantee:**

- De tildelte vagter er gemt
- De tildelte vagter vises ikke længere som ledige
- Medarbejdernes vagtplaner er opdateret

**Main Success Scenario:**

- Ejer vælger at tildele vagter
- Systemet viser mulige medarbejdere
- Ejer opretter en vagt
- Systemet opretter vagten
- Ejer putter en medarbejder på vagten
- Systemet gemmer tildelingen og viser den opdaterede vagtplan

**Extensions:**

- a. Ejer afbryder:
1. Systemet bevarer de gemte tildelinger og kasserer det igangværende valg.
- 2a Vagten kan ikke tildeles:
1. Systemet giver besked
2. Ejer vælger en anden vagt

**Special Requirements:**

- Vagtplanen vises inden for 3 sekunder
- Kun brugere med admin-rettigheder kan tildele vagter

---

## UC4 “Afmeld vagt”

**Titel/Navn:** UC4 “Afmeld vagt”

**Aktør:** Medarbejder

**Forudsætninger:**

- Medarbejderen er logget ind
- Medarbejderen kan se vagtplanen

**Hovedscenarier:**

- Medarbejderen logger ind på systemet
- Systemet validerer om login er korrekt
- Medarbejderen kan se vagtplanen
- Medarbejderen lægger sin vagt op i systemet
- Medarbejderen logger ud

**Alternative Scenarier:**

- Medarbejderen har ikke tid
- Medarbejderen bliver syg
- Medarbejderen beholder sin nuværende vagt (pga. manglende mulighed for at afmelde)

**Efter-betingelser:**

- Medarbejderen har smidt sin vagt op i systemet

---

## UC5 “Log ind”

**Titel/Navn:** UC5 “Log ind”

**Aktør:** Medarbejder/Ejer

**Forudsætninger:**

- Medarbejderen/Ejer har adgang til en pc

**Hovedscenarier:**

- Medarbejder/Ejer åbner programmet
- Medarbejder/Ejer vælger log ind
- Medarbejder/Ejer skriver sit brugernavn og kode ind
- Systemet viser bruger logget ind

**Alternative Scenarier:**

- Forskellige startsider (Vagtplan, Noter, Mapper, Reservedele)

**Efter-betingelser:**

- Medarbejderen er logget ind.

---

## UC6 “Log ud”

**Titel/Navn:** UC6 “Log ud”

**Aktør:** Medarbejder/Ejer

**Forudsætninger:**

- Medarbejderen/Ejer er logget ind

**Hovedscenarier:**

- Medarbejder/Ejer kan se et overblik over funktioner
- Medarbejder/Ejer trykker på konto ikonet
- Medarbejder/Ejer Trykker på log af
- Medarbejder/Ejer kommer til en login skærm

**Alternative Scenarier:**

- Når man lukker programmet ned bliver man automatisk logget ud af systemet

**Efter-betingelser:**

- Medarbejder/ejer er logget ud

---

## UC7 “Se tilgængelige vagter”

**Titel/Navn:** UC7 “Se tilgængelige vagter”

**Aktør:** Medarbejder/Ejer

**Forudsætninger:**

- At man er logget ind
- At man i systemet kan se tilgængelige vagter

**Hovedscenarier:**

- Medarbejder logger ind
- Medarbejder kan klikke på en fane
- Fanen viser Tilgængelige vagter

**Alternative Scenarier:**

- Medarbejder logger ind
- Medarbejder kan ikke se tilgængelige vagter

**Efter-betingelser:**

- Medarbejder kan se tilgængelige vagter

---

## UC8 “Tilføj ny medarbejder til vagtplanen”

**Titel/Navn:** UC8  “Tilføj ny medarbejder til vagtplanen”

**Aktør:** Ejer

**Forudsætninger:**

- Ejer er logget ind
- At systemet viser oversigt over nuværende vagtplan
- At der er mulighed for at tilføje en ny medarbejder til den eksisterende vagtplan og gemme medarbejderen i systemet

**Hovedscenarier:**

- Ejer logger ind
- Systemet validerer login information
- Ejer trykker på vagtplanen
- Systemet viser vagtplanen
- Ejer trykker på tilføj ny vagt
- Systemet viser "tilføj ny vagt"
- Ejer tilføjer en medarbejder til en vagt
- Systemet validerer at informationen er korrekt og viser den nye vagtplan

**Alternative Scenarier:**

- Forkerte informationer indtastet og gemt
- Ny medarbejder er ikke gemt i systemet

**Efter-betingelser:**

- En ny medarbejder er gemt i vagtplanssystemet

---

## UC9 "fjerne eksisterende medarbejder fra vagtplanen”

**Titel/Navn:** UC9 "fjerne eksisterende medarbejder fra vagtplanen”

**Aktør:** Ejer

**Forudsætninger:**

- Ejeren logger ind
- systemet viser oversigt over nuværende vagtplaner/medarbejder på vagt

**Hovedscenarier:**

- Ejeren logger ind på systemet
- Systemet viser vagtplanen med de tildelte medarbejdere.
- Lederen vælger en medarbejder, som skal fjernes fra vagtplanen og trykker på fjern fra vagtplanen
- Lederen bekræfter fjernelsen.
- Systemet opdaterer vagtplanen og bekræfter fjernelsen.

**Alternative Scenarier:**

- Systemet kan ikke oprette forbindelse til serveren. Systemet informerer lederen om fejlen og bevarer medarbejderen på vagtplanen

**Efter-betingelser:**

- En medarbejder er blevet fjernet fra vagtplanen (Det kan være i forbindelse med opsigelse/ fyring osv) og kan ikke længere log ind på vagtplanen og se/tage vagter.

---

## UC10 “Log ind som admin bruger”

**Titel/Navn:** UC10 “Log ind som admin bruger”

**Aktør:** Ejer

**Forudsætninger:**

- At systemet har lavet en admin login
- Ejer har admin login

**Hovedscenarier:**

- Ejer logger ind som admin
- Systemet viser admins muligheder

**Alternative Scenarier:**

- Admin bruger findes ikke
- Forkert login med admin login

**Efter-betingelser:**

- Man er logget ind som admin bruger
- Har flere beføjelser end en normal bruger

---

## UC11 “Redigerer information om medarbejder”

**Titel/Navn:** UC11 “Redigerer information om medarbejder”

**Aktør:** Ejer

**Forudsætninger:**

- Er logget ind som admin bruger.
- Har de rigtige rettigheder
- Kan ændre i medarbejdernes information

**Hovedscenarier:**

- Ejer logger ind som admin.
- Systemet viser forskellige muligheder.
- Ejer vælger at redigere medarbejder.
- Systemet viser liste over medarbejdere
- Ejer vælger en “bestemt” medarbejder
- Systemet viser medarbejderinformation.
- Ejer ændre dataen og trykker gem.
- Systemet gemmer den nye data.
- Ejer logger ud.

**Alternative Scenarier:**

- Forkerte rettigheder som admin.
- Taster forkert information ind.

**Efter-betingelser:**

- Dataen er blevet ændret på medarbejderen

---

## UC12 “Opret login til medarbejder”

**Titel/Navn:** UC12 “Opret login til medarbejder”

**Aktør:** Ejer

**Forudsætninger:**

- Ejer er logget ind som admin.
- Systemet viser mulighederne for admin bruger.

**Hovedscenarier:**

- Ejer logger ind som admin
- Systemet viser mulighederne for admin bruger
- Admin bruger vælger oprettelse af ny bruger-login
- Admin bruger opretter medarbejder med fuld navn mm.
- Ejer opretter medarbejder i systemet

**Alternative Scenarier:**

- Medarbejder har ikke eget login og giver informationer mundtligt videre til leder og øvrige medarbejdere

**Efter-betingelser:**

- Medarbejder er oprettet med eget login
