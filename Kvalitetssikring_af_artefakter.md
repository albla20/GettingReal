## Kvalitetssikring af artefakter

### Domænemodel

En domænemodel beskriver de vigtigste begreber (klasser), attributter og relationer inden for et bestemt område – uden at fokusere på den tekniske programmering.

De vigtigste kvalitetskriterier

### Objekt model
    
Formålet er at sikre, at systemets klasser, attributter, metoder og relationer fungerer logisk sammen, inden man begynder at programmere.

Når man kvalitetssikrer en objektmodel, ser man typisk på følgende:

### DCD (Design Class Diagram)

### SD (Sequence Diagram)

Et sekvensdiagram viser, hvordan forskellige aktører og objekter kommunikerer med hinanden i en bestemt rækkefølge over tid.

### SSD (System Sequence Diagram)

Et System Sequence Diagram (SSD) viser, hvordan en aktør kommunikerer med systemet gennem systemoperationer i en bestemt rækkefølge. Diagrammet fokuserer på systemet som en samlet enhed og viser ikke dets interne objekter.



| Kvalitetskriterium | Forklaring |

| --- | --- |

| Korrekthed | Modellen skal afspejle det virkelige problemområde og de relevante begreber korrekt. |

| Fuldstændighed | Alle væsentlige begreber og relationer fra problemområdet skal være inkluderet. |

| Konsistens | Der må ikke være modstridende oplysninger eller relationer i modellen. |

| Entydighed | Alle begreber skal have klare og præcise navne, så de ikke kan misforstås. |

| Relevans | Modellen skal kun indeholde begreber, der er relevante for det område, der undersøges. |

| Abstraktionsniveau | Modellen skal fokusere på de overordnede begreber frem for tekniske detaljer. |

| Korrekte relationer | Forbindelserne mellem begreberne skal være logiske og afspejle virkeligheden. |

| Multiplicitet | Det skal være tydeligt, hvor mange forekomster der kan være af de forskellige begreber i en relation. |

| Overskuelighed | Modellen skal være let at læse, forstå og navigere i. |

| Sporbarhed | Begreberne skal kunne forbindes til krav, behov og problemområdet. |

| Faglig forståelighed | Modellen skal kunne forstås af både udviklere og personer med kendskab til problemområdet. |

| Simpelhed | Modellen skal være så enkel som muligt uden at miste vigtige informationer. |





| Kriterium | Forklaring |

| --- | --- |

| Korrekthed | Passer modellen til systemets krav? |

| Fuldstændighed | Er alle nødvendige klasser, attributter og metoder med? |

| Konsistens | Er der ingen modstridende oplysninger i modellen? |

| Entydighed | Er klasser og metoder tydeligt navngivet? |

| Korrekte datatyper | Attributter skal have passende og korrekte datatyper. |

| Kapsling (Encapsulation) | Klassernes data skal beskyttes gennem korrekt brug af private og public attributter og metoder. |

| Korrekte Relationer | Forbindelser mellem klasser skal være logiske og korrekt angivet. |

| Multiplicitet | Det skal være tydeligt, hvor mange objekter der kan være forbundet med hinanden. |

| Ansvarsfordeling | Har hver klasse ansvar for de rigtige opgaver? |

| Lav kobling | Klasser skal være så uafhængige af hinanden som muligt. |

| Høj samhørlighed | Klassens attributter og metoder skal høre naturligt sammen. |

| Vedligeholdelse | Diagrammet skal være overskueligt og nemt at ændre og videreudvikle. |

| Genanvendelighed | Klasser og funktionalitet bør kunne genbruges, hvor det er relevant. |





| Kvalitetskriterium | Forklaring |

| --- | --- |

| Korrekthed | Klasser, attributter og metoder skal passe til systemets funktionelle krav. |

| Fuldstændighed | Alle nødvendige klasser, attributter og metoder skal være med. |

| Konsistens | Der må ikke være modstrid mellem klasser, metoder og relationer. |

| Entydighed | Klasser, attributter og metoder skal have tydelige og forståelige navne. |

| Korrekte datatyper | Attributter skal have passende datatyper, fx String, Integer, Date og Time. |

| Kapsling (Encapsulation) | Attributter bør beskyttes med private (-), mens metoder kan være offentlige (+). |

| Korrekte relationer | Forbindelser og multiplicitet mellem klasser skal være korrekte. |

| Multiplicitet | Det skal være tydeligt, hvor mange objekter der kan være forbundet med hinanden. |

| Ansvarsfordeling | Hver klasse skal have et tydeligt ansvar og ikke udføre opgaver, der tilhører andre klasser. |

| Lav kobling | Klasser bør være så uafhængige af hinanden som muligt. |

| Høj samhørighed | Metoder og attributter i en klasse skal hænge naturligt sammen. |

| Vedligeholdelse | DCD'et skal være overskueligt og nemt at ændre og udvide. |

| Genanvendelighed | Klasser og metoder bør kunne genbruges, hvor det giver mening. |





| Kvalitetskriterium | Forklaring |

| --- | --- |

| Korrekthed | Diagrammet skal vise det korrekte forløb af interaktioner mellem aktører og systemets objekter. |

| Fuldstændighed | Alle nødvendige beskeder og handlinger i det beskrevne scenarie skal være med. |

| Konsistens | Diagrammet skal stemme overens med systemets krav, use cases og øvrige modeller. |

| Entydighed | Beskeder, aktører og objekter skal have tydelige og forståelige navne. |

| Kronologisk rækkefølge | Interaktionerne skal vises i den rigtige rækkefølge fra top til bund. |

| Korrekte aktører og objekter | Alle relevante deltagere i kommunikationen skal være repræsenteret. |

| Korrekte beskeder | Beskeder skal vise tydeligt, hvem der sender og modtager information. |

| Returmeddelelser | Returmeddelelser skal vises, hvor de er relevante for at forstå kommunikationen. |

| Kontrolstrukturer | Betingelser, gentagelser og alternative forløb skal vises korrekt, fx med alt og loop. |

| Ansvarsfordeling | Det skal være tydeligt, hvilket objekt der har ansvaret for de forskellige handlinger. |

| Overskuelighed | Diagrammet skal være let at læse og forstå uden unødvendige beskeder eller deltagere. |

| Sporbarhed | Diagrammets interaktioner skal kunne forbindes til de relevante krav og use cases. |





| Kvalitetskriterium | Beskrivelse |

| --- | --- |

| Korrekthed | Diagrammet skal vise de korrekte interaktioner mellem aktøren og systemet. |

| Fuldstændighed | Alle relevante systemoperationer fra use casen skal være med. |

| Konsistens | Diagrammet skal stemme overens med use cases og kravspecifikation. |

| Entydighed | Systemoperationer og beskeder skal have tydelige og præcise navne. |

| Korrekt rækkefølge | Beskederne skal vises i den rækkefølge, de udføres. |

| Korrekt aktør | De relevante aktører skal være identificeret korrekt. |

| Korrekte systemoperationer | Beskederne skal repræsentere handlinger, som aktøren udfører mod systemet. |

| Abstraktionsniveau | Diagrammet skal vise systemets eksterne adfærd og ikke interne implementeringsdetaljer. |

| Alternativer og fejl | Relevante alternative forløb, betingelser og fejlscenarier skal vises. |

| Læsbarhed | Diagrammet skal være overskueligt og let at forstå. |

| Sporbarhed | Systemoperationerne skal kunne forbindes med krav og use cases. |

| Simplicitet | Diagrammet skal undgå unødvendige beskeder og detaljer. |

