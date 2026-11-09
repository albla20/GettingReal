# Use cases

## Oversigt

| Nr. | Titel/Navn | Aktør |
|-----|------------|-------|
| UC1 | Vis vagtplanen | Medarbejder |
| UC2 | Byt vagt med en anden medarbejder | Medarbejder |
| UC3 | Tildel vagter | Ejer |
| UC4 | Afmeld vagt | Medarbejder |
| UC5 | Log ind | Medarbejder/Ejer |
| UC6 | Log ud | Medarbejder/Ejer |
| UC7 | Se tilgængelige vagter | Medarbejder/Ejer |
| UC8 | Tilføj ny medarbejder til vagtplanen | Medarbejder/Ejer |
| UC9 | fjerne eksisterende medarbejder fra vagtplanen | Ejer |
| UC10 | Log ind som admin bruger | Ejer |
| UC11 | Redigerer information om medarbejder | Ejer |
| UC12 | Opret login til medarbejder | Ejer |
| UC13 | Start vagt | Medarbejder/Ejer |
| UC14 | Stop vagt | Medarbejder/Ejer |

---

## UC1 “Vis vagtplanen”

**Titel/Navn:** UC1 “Vis vagtplanen”

**Aktør:** Medarbejder

**Forudsætninger:**

- De har en computer, hvor programmet kan køre på.
- De har et login til programmet, (sikkerhed)
- De har den rigtige rolle (Medarbejder)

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

**Titel/Navn:** UC3 “Tildel vagter”

**Aktør:** Ejer

**Forudsætninger:**

- Du har en computer, hvor programmet kører
- Ejer kan se ledige vagter
- Ejer kan tildele vagter til medarbejdere

**Hovedscenarier:**

- Ejer logger ind
- Systemet validerer om login er korrekt
- Systemet viser et overblik over tilgængelige vagter
- Ejer vælger medarbejder
- Systemet viser mulige vagter
- Ejer vælger en vagt til den medarbejder
- systemet validerer at vagten er tildelt
- Ejer kan logge ud

**Alternative Scenarier:**

- Muligt at medarbejder selv kan tildele sig en vagt.

**Efter-betingelser:**

- Ejeren har tildelt vagter til medarbejdere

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

**Aktør:** Medarbejder/Ejer

**Forudsætninger:**

- Leder eller eksisterende medarbejder logger ind
- At systemet viser oversigt over nuværende vagtplan
- At der er mulighed for at tilføje en ny medarbejder til den eksisterende vagtplan og gemme medarbejderen i systemet

**Hovedscenarier:**

- Ny medarbejder bliver tilføjet og gemt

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

- At systemet har lavet en admin rolle
- Ejer har admin roller

**Hovedscenarier:**

- Ejer logger ind som admin
- Systemet viser admins muligheder

**Alternative Scenarier:**

- Admin bruger findes ikke
- Forkert rolle med admin login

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

---

## UC13 “Start vagt”

**Titel/Navn:** UC13 “Start vagt”

**Aktør:** Medarbejder/Ejer

**Forudsætninger:**

- Medarbejder/Ejer er logget ind
- Medarbejder/Ejer kan se oversigt over vagt

**Hovedscenarier:**

- Medarbejder/Ejer Logger ind på systemet
- Medarbejder/Ejer kan se sin vagt
- Medarbejder/Ejer trykker på start vagt

**Alternative Scenarier:**

- Vagten starter automatisk på det given tidspunkt

**Efter-betingelser:**

- Timerne bliver automatisk talt op

---

## UC14 “Stop vagt”

**Titel/Navn:** UC14 “Stop vagt”

**Aktør:** Medarbejder/Ejer

**Forudsætninger:**

- Medarbejder/Ejer er logget ind
- Medarbejder/Ejer har startet sin vagt

**Hovedscenarier:**

- Medarbejder/Ejer er logget ind på systemet
- Medarbejder/Ejer kan se sin vagt
- Medarbejder/Ejer trykker på stop vagt

**Alternative Scenarier:**

- Vagten stopper automatisk på et givent tidspunkt

**Efter-betingelser:**

- Vagten stopper og viser antal timer på vagten
