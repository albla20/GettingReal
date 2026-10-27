# Use cases

## Oversigt

| Nr. | Titel/Navn | Aktør |
|-----|------------|-------|
| UC1 | Vis vagtplanen | Medarbejder |
| UC2 | Byt vagt med en anden medarbejder | Medarbejder |
| UC3 | Tildel vagter | Ejer |
| UC4 | Afmeld vagt | Medarbejder |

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
- Medarbejder kan logge ud

**Alternative Scenarier:**

-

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
