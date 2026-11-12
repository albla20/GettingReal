# Kvalitetssikring af C#-kode: Tjekliste til 1. semester

## Før du afleverer

### Det kører og virker
- Koden kompilerer uden fejl og uden warnings
- Du har kørt programmet og testet de typiske scenarier
- Du har testet "grænsetilfælde": tom input, 0, negative tal, meget store tal, `null`
- Du har testet forkert input (fx tekst, hvor der forventes et tal)

### Navngivning
- Klasser, metoder og properties bruger `PascalCase` (`Student`, `CalculateAverage`)
- Lokale variabler og parametre bruger `camelCase` (`studentName`)
- Private felter bruger `_camelCase` (`_balance`)
- Navnene beskriver, hvad tingen er eller gør (ikke `x`, `temp`, `data2`)
- Metodenavne er verber (`PrintReceipt`, `GetTotal`), og booleans lyder som spørgsmål (`isValid`, `hasPassed`)
- Konsekvent sprog: enten alt på engelsk eller alt på dansk (engelsk anbefales)

### Struktur og læsbarhed
- Koden er indrykket korrekt (Ctrl+K, Ctrl+D i Visual Studio formaterer det automatisk)
- En klasse pr. fil, og filnavnet matcher klassenavnet
- Metoder er korte og gør **en ting**
- Ingen dybt nestede `if`-sætninger (brug early return)
- Ingen "magiske tal" (skriv `const int MaxAttempts = 3;` i stedet for bare `3`)
- Ingen død kode eller udkommenteret kode, der ikke bruges
- Ingen copy-paste af den samme kode flere steder (lav en metode i stedet, DRY)

### Objektorienteret design
- Felter er `private`, og du eksponerer kun det nødvendige via properties
- Klasser har et tydeligt ansvar
- Constructors sætter objekter i en gyldig tilstand
- Du bruger `List<T>` frem for arrays, når størrelsen ændrer sig
- Du bruger `foreach`, når du ikke har brug for indekset

### Fejlhåndtering
- Brugerinput valideres (`int.TryParse` frem for `int.Parse`)
- Du tjekker for `null`, før du bruger objekter
- Du undgår division med nul
- `try-catch` bruges kun, hvor det giver mening, og du fanger specifikke exceptions (ikke tom `catch`)

### Kommentarer og dokumentation
- Kommentarer forklarer **hvorfor**, ikke bare hvad koden gør
- Vigtige metoder har XML-kommentar (`///`)
- Der er ikke kommentarer til åbenlyse ting (`i++ // lægger 1 til i`)

### Test
- Du har skrevet nogle simple tests (fx med MSTest eller xUnit), hvis det er et krav
- Hver test tjekker en ting og har et sigende navn
- Du har testet både forventede og uventede værdier

### Git og aflevering
- Du har committet med beskrivende beskeder
- `bin/` og `obj/` er i `.gitignore`
- Der ligger ingen adgangskoder eller private filstier i koden
- Du har læst opgavebeskrivelsen igen og tjekket, at alle krav er opfyldt

---

## Hurtige værktøjer i Visual Studio

| Værktøj | Hvad det bruges til |
|---|---|
| **Analyze > Code Cleanup** | Rydder op i formatering og unødvendige `using`-linjer |
| **Error List** | Kig også på warnings og messages, ikke kun errors |
| **Debugger (F9, F10, F11)** | Sæt breakpoints og følg variablernes værdier |
| **Refactor (Ctrl+R, Ctrl+R)** | Omdøb variabler og metoder sikkert |

---

## Tip

Læs din egen kode højt, som om du var en anden. Hvis du selv må tænke længe over, hvad en metode gør, skal den nok deles op eller omdøbes.
