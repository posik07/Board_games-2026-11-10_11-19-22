# Board Games – Circus un Mahjong (2.5D galda spēles, Unity)

Daudzspēlētāju 2.5D galda spēļu kolekcija, kas izstrādāta Unity vidē ar C# programmēšanas valodu kā tēmas noslēguma darbs.
Projektā ir divas galda spēles:

- **Circus**: spēlētāji met kauliņu, pārvietojas pa cirka laukuma malu, uzkāpj uz “labajiem” un “kaitējošajiem” lauciņiem un cenšas pirmie nonākt finišā.
- **Mahjong**: spēlētāji pēc kārtas veido pāri no brīvajiem Mahjong kauliņiem un krāj punktus. Uzvar tas, kuram beigās ir visvairāk punktu.

- **Unity versija:** 6000.0.49f1 (Unity 6)
- **Valoda:** C#

---

## Satura rādītājs

1. [Spēļu apraksts](#spēļu-apraksts)
2. [Kā spēlēt](#kā-spēlēt)
3. [Funkcionalitāte](#funkcionalitāte)
4. [Punktu skaitīšana](#punktu-skaitīšana)
5. [Sasniegumi (Leaderboard)](#sasniegumi-leaderboard)
6. [Projekta struktūra](#projekta-struktūra)
7. [Kā palaist projektu](#kā-palaist-projektu)
8. [Versiju kontrole un izlaidumi](#versiju-kontrole-un-izlaidumi)
9. [Izmantotie resursi](#izmantotie-resursi)
10. [Ekrānuzņēmumi](#ekrānuzņēmumi)

---

## Spēļu apraksts

Spēles sākumā galvenajā izvēlnē spēlētājs izvēlas spēlētāju skaitu (no 2 līdz 6), savu varoni un ievada vārdu.
Pārējās vietas aizņem **boti**, kuriem tiek piešķirti brīvi tēli. Pēc pogas **Play** nospiešanas atveras
**spēles izvēles izvēlne**, kurā var izvēlēties ainu **Circus** vai **Mahjong**. Abās spēlēs piedalās tie paši spēlētāji.

### Circus

Aina *Circus*: 24 lauciņu trasē katrs spēlētājs pēc kārtas met kauliņu un pārvietojas uz priekšu par izmesto skaitli.

Īpašie lauciņi:

| Lauciņš | Krāsa | Efekts |
|---|---|---|
| Start | zils | sākuma pozīcija |
| Labais | zaļš (`+3`) | spēlētājs pārvietojas 3 lauciņus uz priekšu, atskan priecīgs skaņas efekts |
| Kaitējošais | sarkans (`-3`) | spēlētājs atkāpjas 3 lauciņus atpakaļ, tiek atskaņota “sāpju” animācija un skumjš skaņas efekts |
| Finišs | dzeltens | pirmais, kas sasniedz finišu, uzvar, atskan uzvaras skaņa |

### Mahjong

Aina *Mahjong*: galda laukumā ir **80 kauliņu** (40 pāri), kas sakārtoti trīs slāņos (48 + 24 + 8).
Spēlētāji gājienus veic pēc kārtas. Gājiena laikā jāatrod **brīvs kauliņu pāris** ar vienādiem attēliem un jāsavieno.

Kauliņš ir **brīvs**, ja:

- virs tā nav cita kauliņa, **un**
- vismaz viena tā puse (kreisā vai labā) ir brīva.

Kauliņu izvietojums katru spēli tiek ģenerēts tā, lai to vienmēr varētu pilnībā izspēlēt.

Īpašie kauliņi:

| Kauliņš | Izskats | Efekts |
|---|---|---|
| Parastais | parasts attēls | +10 punkti |
| Bonusa | zelta mirdzums, `+30` | +30 punkti un **papildu gājiens** |
| Soda | zils mirdzums, `-15` | −15 punkti un **nākamā gājiena izlaišana** |

Spēle beidzas, kad:

- visi kauliņi ir savākti, **vai**
- starp brīvajiem kauliņiem vairs nav neviena pāra (kauliņi uz galda netiek mainīti).

Uzvar spēlētājs ar visvairāk punktiem. Punktu vienādības gadījumā uzvar tas, kurš savācis vairāk pāru.

---

## Kā spēlēt

1. Galvenajā izvēlnē nospied **Start**.
2. Nolaižamajā sarakstā izvēlies spēlētāju skaitu (piemēram, *4 Players* = tu + 3 boti).
3. Ar bultiņām izvēlies savu tēlu, ievadi vārdu (vismaz 3 burti) un nospied ✔.
4. Nospied **Play**: atveras spēles izvēles izvēlne.
5. Izvēlies **Circus** vai **Mahjong**.

### Circus vadība

Savā gājienā uzklikšķini uz **kauliņa** (vai nospied pogu **THROW DICE**). Botu gājienos kauliņš tiek mests automātiski.

### Mahjong vadība

1. Savā gājienā uzklikšķini uz brīva kauliņa (tas viegli pacelsies), pēc tam uz otra kauliņa ar tādu pašu attēlu.
2. Ja kauliņi sakrīt, tie pietuvojas viens otram, savienojas un pazūd. Ja nesakrīt, tie nodreb un nolaižas atpakaļ.
3. Ja nezini, kuru pāri var savienot, nospied **padoma pogu**. Spēle iezīmēs divus kauliņus, kurus var savienot.
   Padomu var izmantot tikai savā gājienā, un pēc katras izmantošanas tā ir nepieejama **1 minūti** (uz pogas redzams atpakaļskaitīšanas taimeris).
4. Botu gājieni notiek automātiski ar nelielu aizkavi.

### Kopējā vadība

| Darbība | Vadība |
|---|---|
| Kauliņa mešana (Circus) | peles klikšķis uz kauliņa vai poga *THROW DICE* |
| Kauliņu izvēle (Mahjong) | peles klikšķis uz brīva kauliņa |
| Padoms (Mahjong) | padoma poga (savā gājienā, reizi minūtē) |
| Pauze | poga *Pause* spēlē vai taustiņš `Esc` / `P` |
| Nākamā / iepriekšējā dziesma (iestatījumos) | `Tab` / pogas |

---

## Funkcionalitāte

### Kopīgā

- **Galvenā izvēlne** ar vizuālo noformējumu, animētiem fona objektiem (mākoņi u.c.), pogu krāsām, **pielāgotiem peles kursoriem** un skaņas efektiem (peles klikšķi, pārvietošanās skaņas, kauliņa mešanas skaņa).
- **7 spēlējami tēli** ar animācijām (*Idle*, *Walk*, *Hurt* u.c.), tēla izvēle un priekšskatījums izvēlnē.
- **Spēlētāja vārda ievade** un vārda attēlošana virs tēla spēles laikā.
- **Spēlētāju skaita izvēle (2–6)**: cilvēks + boti ar nejauši izvēlētiem vārdiem un brīviem tēliem.
- **Spēles izvēles izvēlne** pēc tēla izvēles: *Circus* vai *Mahjong*, ar pāreju starp ainām ar izbalēšanas efektu.
- **Iestatījumi**: ekrāna izšķirtspēja, pilnekrāna režīms, grafikas kvalitāte, mūzikas un skaņas efektu skaļums, fona dziesmu pārslēgšana, iestatījumu atiestatīšana uz noklusējuma vērtībām.
- **Pauze** (abās spēlēs): spēli var apturēt jebkurā brīdī; pauzes logs satur pogas *Continue*, *Leaderboard*, *Settings* un *Main Menu*. Pauzes laikā botu gājieni un taimeri apstājas.
- **Rezultātu saglabāšana** ar `PlayerPrefs` (JSON formātā).

### Circus

- Gājienu secība, kauliņa fizika, izmestā skaitļa noteikšana, lēkājoša pārvietošanās pa lauciņiem.
- “Labie” un “kaitējošie” lauciņi ar atbilstošām animācijām un skaņām.
- Uzvarētāja noteikšana un uzvaras skaņa.

### Mahjong

- **Kauliņu izvietojums** trīs slāņos ar ēnām, kas rada dziļuma sajūtu; izvietojums vienmēr ir atrisināms.
- **28 dažādi kauliņu attēli** (24 parastie, 2 bonusa un 2 soda kauliņi), kas tiek izmantoti no sagriezta attēlu lapas (*sprite sheet*).
- **Animācijas:**
  - spēles sākumā kauliņi pa vienam nolaižas uz galda;
  - izvēlētais kauliņš plūstoši paceļas, kursoram uzvedot tas viegli pakustas;
  - nesakrītošiem kauliņiem: nodrebēšana, sarkans uzplaiksnījums un nolaišanās;
  - sakrītošiem kauliņiem: pietuvināšanās, savienošanās, daļiņu efekts un pazušana.
- **Peles kursors** mainās atkarībā no tā, vai kauliņu var izvēlēties (brīvs) vai nē (bloķēts). Izvēle vienmēr attiecas uz augšējo kauliņu zem kursora.
- **Bonusa un soda kauliņi** ar mirdzuma efektu: ātrina vai kavē spēles progresu (papildu gājiens, punktu atņemšana, gājiena izlaišana).
- **Vairāki spēlētāji:** cilvēks + boti, aktīvā spēlētāja izcelšana sarakstā, ziņojumi par notikumiem spēles laikā.
- **Padoma sistēma** ar 1 minūtes atpakaļskaitīšanas taimeri.
- **Spēles beigu logs** ar uzvarētāju, punktu tabulu, pogām *Play Again* un *Main Menu*.
- **Skaņas efekti:** kauliņu klikšķi, sakritība, bonusa un soda kauliņi, uzvara.

---

## Punktu skaitīšana

### Circus

Katram spēlētājam beigās tiek aprēķināti punkti:

```
punkti = lauciņa_numurs × 10 + zaļie_lauciņi × 25 − sarkanie_lauciņi × 20
uzvarētājam papildus: + 200 + max(0, 300 − spēles_laiks_sekundēs)
(punkti nevar būt mazāki par 0)
```

Spēles laiks netiek skaitīts, kamēr spēle ir apturēta pauzē. Līderu tabulā vienādu punktu gadījumā augstāk ir tas, kam laiks īsāks.

### Mahjong

Punkti tiek piešķirti uzreiz pēc katra savienotā pāra:

| Notikums | Punkti | Papildu efekts |
|---|---|---|
| Parasts pāris | +10 | – |
| Bonusa pāris (zelta) | +30 | papildu gājiens |
| Soda pāris (zils) | −15 (ne zemāk par 0) | nākamā gājiena izlaišana |

Uzvar spēlētājs ar visvairāk punktiem; vienādu punktu gadījumā uzvar tas, kurš savācis vairāk pāru.

---

## Sasniegumi (Leaderboard)

Sasniegumu sadaļā var **atsevišķi aplūkot abu galda spēļu rezultātus**:

- poga **CIRCUS** parāda Circus spēļu rezultātus;
- poga **MAHJONG** parāda Mahjong spēļu rezultātus;
- katrai spēlei tiek saglabāti **10 labākie rezultāti** (spēlētāja vārds, punkti, spēles laiks).

Poga **RESET** atiestata **tikai tās spēles rezultātus, kas pašlaik ir atvērta**. Lai izvairītos no nejaušas dzēšanas, poga jānospiež divreiz:
pēc pirmā nospiešanas uz pogas parādās uzraksts *SURE?*, un, ja 3 sekunžu laikā to nospiež vēlreiz, rezultāti tiek dzēsti.

Rezultāti ir pieejami gan galvenās izvēlnes sasniegumu sadaļā, gan spēles pauzes logā (parāda attiecīgās spēles rezultātus).

---

## Projekta struktūra

```
Assets/
├── Scenes/            MainMenu, SettingScene, Circus, Mahjong, Leaderboard
├── Script/
│   ├── Menu/          ChooseCharacterScript, GameSelectMenu u.c. (izvēlnes loģika)
│   ├── Circus/        CircusGame, BoardPath u.c. (Circus spēles loģika)
│   ├── Mahjong/       MahjongTile, MahjongBoard, MahjongGameManager   <pārbaudi mapes nosaukumu>
│   ├── GameSession.cs         spēlētāju dati abām spēlēm
│   ├── LeaderboardData.cs     rezultātu glabāšana (atsevišķi katrai spēlei)
│   ├── LeaderboardTabs.cs     rezultātu skats ar cilnēm un atiestatīšanu
│   ├── PauseMenu.cs           pauzes izvēlne
│   ├── SceneChangerScript.cs  pārejas starp ainām
│   ├── SoundEffectsScript.cs, MusicPlaylist.cs, UISound.cs   skaņas
│   └── CursorScript.cs        peles kursori
├── Prefabs/           kauliņu un efektu prefabi
├── Sprites/           kauliņu attēli, fons
├── Resources/         spēlētāju vārdi (playernames) u.c.
└── ...
```

Galvenās klases:

| Klase | Uzdevums |
|---|---|
| `GameSession` | glabā spēlētājus (cilvēks + boti) un nodod tos starp ainām |
| `MahjongBoard` | kauliņu izvietojums, brīvo kauliņu noteikšana, izvēle, sakritības un animācijas |
| `MahjongTile` | viena kauliņa izskats, ēna, mirdzums un animācijas |
| `MahjongGameManager` | gājienu secība, boti, punkti, padoma poga, spēles beigas |
| `LeaderboardData` | rezultātu saglabāšana un ielāde atsevišķi katrai spēlei |
| `LeaderboardTabs` | cilnes CIRCUS / MAHJONG un rezultātu atiestatīšana |

---

## Kā palaist projektu

### Variants 1. Gatavā spēle

1. Atver repozitorija sadaļu **Releases**.
2. Lejupielādē jaunāko `.zip` failu, izpako to un palaid `.exe` failu.

### Variants 2. No pirmkoda

1. Instalē **Unity Hub** un Unity versiju **6000.0.49f1**.
2. Noklonē repozitoriju:

```bash
git clone https://github.com/posik07/Board_games-2026-11-10_11-19-22.git
cd Board_games-2026-11-10_11-19-22
git switch mahjong
```

3. Unity Hub izvēlies **Add → Add project from disk** un norādi projekta mapi.
4. Pirmā atvēršana var aizņemt vairākas minūtes (tiek izveidota mape `Library`).
5. Atver ainu `MainMenu` un nospied **Play**.

---

## Versiju kontrole un izlaidumi

Projekts tiek versionēts ar **Git** un izvietots **GitHub**.

| Zars | Saturs |
|---|---|
| `main` | sākotnējais projekts ar spēli Circus |
| `mahjong` | jaunā galda spēle Mahjong, spēļu izvēles izvēlne un sasniegumu sadaļas papildinājumi |

Izstrādes gaitā izmantoti nelieli, jēgpilni commit ziņojumi (latviešu valodā), piemēram:

- „Pievienota galda spēles Mahjong loģika: gājienu secība, boti, bonusa un soda kauliņi, padoma poga”
- „Mahjong ainas noformējums: kauliņu attēli, fons, animācijas un daļiņu efekts”
- „Sasniegumu sadaļa: atsevišķi Cirks un Mahjong rezultāti, rezultātu atiestatīšana ar apstiprinājumu”

Spēles eksportētā versija (Windows build) ir pieejama repozitorija sadaļā **Releases**. <pievieno saiti uz izlaidumu, kad tas būs izveidots>

---

## Izmantotie resursi

Projektā izmantoti Unity Asset Store un citi bezmaksas resursi: *2D Casual UI*, *Casual & Relaxing Game Music*, *Customizable Skybox*, *Free UI Click Sound Effects Pack*, *Pixel Cursors*, *Game Buffs*, kā arī TextMesh Pro.

Mahjong kauliņu attēli: <norādi nosaukumu, autoru un avotu, piemēram, OpenGameArt vai itch.io, un licenci>.
Mahjong fona attēls: <avots / licence>.
Papildu skaņas efekti: <norādi avotu un licenci, piemēram, freesound.org vai pixabay.com>.

---

## Ekrānuzņēmumi

| Galvenā izvēlne |
|---|
| <img width="905" height="508" alt="image" src="https://github.com/user-attachments/assets/7b935df7-e009-46a1-bad5-ffa9cefc3573" /> |

| Tēla izvēle |
|---|
| <img width="894" height="488" alt="image" src="https://github.com/user-attachments/assets/94fbfe9c-e4ef-4eaa-bcf9-74d58c770153" /> |

| Spēle (Circus aina) |
|---|
| <img width="889" height="502" alt="image" src="https://github.com/user-attachments/assets/036fd764-a675-4374-ac21-b16b15eb97ac" /> |

| Spēļu izvēles izvēlne |
|---|
| <img width="874" height="456" alt="image" src="https://github.com/user-attachments/assets/99966d4f-1e69-4773-a375-83635e04a099" /> |

| Spēle (Mahjong aina) |
|---|
| <pievieno ekrānuzņēmumu> |

| Sasniegumi (Circus / Mahjong cilnes) |
|---|
| <img width="719" height="423" alt="image" src="https://github.com/user-attachments/assets/bbe66772-a762-478a-929f-072718909ca5" /> |
