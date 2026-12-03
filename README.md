# Circus – 2.5D galda spēle (Unity)

Daudzspēlētāju 2.5D galda spēle, kas izstrādāta Unity vidē ar C# programmēšanas valodu kā tēmas noslēguma darbs.
Spēlētāji met kauliņu, pārvietojas pa cirka laukuma malu, uzkāpj uz “labajiem” un “kaitējošajiem” lauciņiem un cenšas pirmie nonākt finišā.

- **Unity versija:** 6000.0.49f1 (Unity 6)
- **Valoda:** C#

---

## Satura rādītājs

1. [Spēles apraksts](#spēles-apraksts)
2. [Kā spēlēt](#kā-spēlēt)
3. [Funkcionalitāte](#funkcionalitāte)
4. [Punktu skaitīšana](#punktu-skaitīšana)
5. [Projekta struktūra](#projekta-struktūra)
6. [Kā palaist projektu](#kā-palaist-projektu)
7. [Versiju kontrole un izlaidumi](#versiju-kontrole-un-izlaidumi)
8. [Izmantotie resursi](#izmantotie-resursi)
9. [Ekrānuzņēmumi](#ekrānuzņēmumi)

---

## Spēles apraksts

Spēles sākumā galvenajā izvēlnē spēlētājs izvēlas spēlētāju skaitu (no 2 līdz 6), savu varoni un ievada vārdu.
Pārējās vietas aizņem **boti**, kuriem tiek piešķirti brīvi tēli. Spēle notiek ainā *Circus*: 24 lauciņu trasē
katrs spēlētājs pēc kārtas met kauliņu un pārvietojas uz priekšu par izmesto skaitli.

Īpašie lauciņi:

| Lauciņš | Krāsa | Efekts |
|---|---|---|
| Start | zils | sākuma pozīcija |
| Labais | zaļš (`+3`) | spēlētājs pārvietojas 3 lauciņus uz priekšu, atskan priecīgs skaņas efekts |
| Kaitējošais | sarkans (`-3`) | spēlētājs atkāpjas 3 lauciņus atpakaļ, tiek atskaņota “sāpju” animācija un skumjš skaņas efekts |
| Finišs | dzeltens | pirmais, kas sasniedz finišu, uzvar, atskan uzvaras skaņa |

Pēc spēles beigām rezultāti tiek saglabāti **Leaderboard** (līderu tabulā).

---

## Kā spēlēt

1. Galvenajā izvēlnē nospied **Start**.
2. Nolaižamajā sarakstā izvēlies spēlētāju skaitu (piemēram, *4 Players* = tu + 3 boti).
3. Ar bultiņām izvēlies savu tēlu, ievadi vārdu (vismaz 3 burti) un nospied ✔.
4. Nospied **Play**.
5. Savā gājienā uzklikšķini uz **kauliņa** (vai nospied pogu **THROW DICE**). Botu gājienos kauliņš tiek mests automātiski.

### Vadība

| Darbība | Vadība |
|---|---|
| Kauliņa mešana | peles klikšķis uz kauliņa vai poga *THROW DICE* |
| Pauze | poga *Pause* spēlē vai taustiņš `Esc` / `P` |
| Nākamā / iepriekšējā dziesma (iestatījumos) | `Tab` / pogas |

---

## Funkcionalitāte

- **Galvenā izvēlne** ar vizuālo noformējumu, animētiem fona objektiem (mākoņi u.c.), pogu krāsām un skaņas efektiem (peles klikšķi, pārvietošanās skaņas, kauliņa mešanas skaņa).
- **7 spēlējami tēli** ar animācijām (*Idle*, *Walk*, *Hurt* u.c.), tēla izvēle un priekšskatījums izvēlnē.
- **Spēlētāja vārda ievade** un vārda attēlošana virs tēla spēles laikā.
- **Spēlētāju skaita izvēle (2–6)**: cilvēks + boti ar nejauši izvēlētiem vārdiem un brīviem tēliem.
- **Spēles loģika**: gājienu secība, kauliņa fizika, izmestā skaitļa noteikšana, lēkājoša pārvietošanās pa lauciņiem, “labie” un “kaitējošie” lauciņi, uzvarētāja noteikšana.
- **Iestatījumi**: ekrāna izšķirtspēja, pilnekrāna režīms, grafikas kvalitāte, mūzikas un skaņas efektu skaļums, fona dziesmu pārslēgšana, iestatījumu atiestatīšana uz noklusējuma vērtībām.
- **Pauze**: spēli var apturēt jebkurā brīdī; pauzes logs satur pogas *Continue*, *Leaderboard*, *Settings* un *Main Menu*.
- **Leaderboard**: tiek saglabāti 10 labākie rezultāti (spēlētāja vārds, punkti, spēles laiks); tabula pieejama gan pēc spēles, gan no pauzes loga.
- **Skaņas efekti spēlē**: kauliņa metiens, zaļais lauciņš, sarkanais lauciņš, uzvara.
- **Rezultātu saglabāšana** ar `PlayerPrefs` (JSON formātā).

---

## Punktu skaitīšana

Katram spēlētājam beigās tiek aprēķināti punkti:

```
punkti = lauciņa_numurs × 10 + zaļie_lauciņi × 25 − sarkanie_lauciņi × 20
uzvarētājam papildus: + 200 + max(0, 300 − spēles_laiks_sekundēs)
(punkti nevar būt mazāki par 0)
```

Spēles laiks netiek skaitīts, kamēr spēle ir apturēta pauzē. Līderu tabulā vienādu punktu gadījumā augstāk ir tas, kam laiks īsāks.


---


## Izmantotie resursi

Projektā izmantoti Unity Asset Store un citi bezmaksas resursi: *2D Casual UI*, *Casual & Relaxing Game Music*, *Customizable Skybox*, *Free UI Click Sound Effects Pack*, *Pixel Cursors*, *Game Buffs*, kā arī TextMesh Pro.
Papildu skaņas efekti _(norādi avotu un licenci, piemēram, freesound.org vai pixabay.com)_.

---

## Ekrānuzņēmumi

> Šeit pievieno ekrānuzņēmumus (mapē `docs/screenshots/` vai tieši GitHub README redaktorā).

| Galvenā izvēlne |
|---|
| <img width="905" height="508" alt="image" src="https://github.com/user-attachments/assets/7b935df7-e009-46a1-bad5-ffa9cefc3573" /> |

| Tēla izvēle |
|---|
| <img width="894" height="488" alt="image" src="https://github.com/user-attachments/assets/94fbfe9c-e4ef-4eaa-bcf9-74d58c770153" /> |

| Spēle (Circus aina) |
|---|
| <img width="889" height="502" alt="image" src="https://github.com/user-attachments/assets/036fd764-a675-4374-ac21-b16b15eb97ac" /> |

