# Dokumentace

Autoritativní popis projektu, **členěný podle žánru, ne podle času** (rozh. [007](decisions/007-documentation-structure.md)); changelog nahrazuje git historie.

| Dokument | Odpovídá na otázku | Cyklus |
|---|---|---|
| [`architecture.md`](architecture.md) | Jak nástroj funguje **dnes**. | živé |
| [`subset.md`](subset.md) | **Co se přeloží a co ne**, konstrukce po konstrukci (žánr `architecture.md`). | živé |
| [`../README.md`](../README.md) | Co nástroj dělá a co **nárokuje** (sekce *Guarantees*, kanonicky); anglicky, protože jeho adresátem je konzument nástroje. | živé |
| [`../ORMConvertor/README.md`](../ORMConvertor/README.md) | Jak se nástroj **spouští, nasazuje a testuje** (rozh. [058](decisions/058-only-the-operational-half-of-the-deployment-view-moves.md)); mimo `docs/`, proto anglicky. | živé |
| [`open-items.md`](open-items.md) | Na čem lze **pokračovat**: otevřená rozhodnutí a práce k implementaci. | živé; hotové mizí |
| [`decisions/`](decisions/README.md) | **Proč** je nástroj takový; jedno rozhodnutí = jeden soubor. | neměnné kromě `Stav` (a `revidováno` před implementací) |
| [`audits/`](audits/README.md) | Co jsme **kdy věděli**. | neměnné |
| [`runs/`](runs/README.md) | Co se **kdy naměřilo** a **jak se běží**: záznamy běhů sad a měření s commitem (rozh. [167](decisions/167-records-of-runs-and-measurements-have-a-folder-of-their-own.md)) a metodika běhů (rozh. [168](decisions/168-the-overview-of-runs-carries-the-method-of-runs.md)). | záznamy neměnné, metodika živá, rejstřík přibývá |
| [`analysis/`](analysis/README.md) | Jak se chovají **frameworky samotné** a jaký **veřejný kód** na nich stojí. | přibývá |
| [`threat-model.md`](threat-model.md) | Čemu je nástroj **vystavený**. | živé |
| [`use-cases.md`](use-cases.md) | **Kdo** nástroj používá a proč. | živé |
| [`requirements.md`](requirements.md) | Co **zadal vedoucí** (F1–F15, S1–S7, T1–T7). | zmražené |
| [`traceability.md`](traceability.md) | **Kde** je požadavek splněný a čím je to doložené. | živé |
| [`quality-model.md`](quality-model.md) | Jak S1–S7 sedí na **ISO/IEC 25010:2023**. | živé |
| [`baseline.md`](baseline.md) | Stav **při převzetí**. | zmražené |
| [`zamer.tex`](zamer.tex) ([PDF](zamer.pdf)) | Schválený **záměr projektu**: úkoly řešitele, očekávané výsledky, harmonogram. | zmražené |
| [`specifikace.tex`](specifikace.tex) ([PDF](specifikace.pdf)) | Schválená **specifikace**: požadavky, milníky 1–5, harmonogram. | zmražené |
| [`thesis/`](thesis/README.md) | Zdroj **diplomové práce** podle šablony MFF UK; anglicky, jako práce sama. | živé |
| [`prezentace.pdf`](prezentace.pdf) | **Prezentace** projektu. | zmražené |
| [`report/report.tex`](report/report.tex) ([PDF](report/report.pdf)) | **Zpráva o projektu** k vydání `2.4.2`: jak se nástroj nasazuje a používá, co a jak překládá a kde má meze, co se ukázalo při vývoji a co změřily experimenty; snímky obrazovek v [`report/obrazky/`](report/obrazky/). | váže se k vydání, další vývoj nesleduje |

Scénář → požadavek → důkaz drží `use-cases.md`, `requirements.md` a `traceability.md`, vedle nich model kvality jako pohled z normy. Nárok verze má dvě patra a při rozporu platí vyšší: `traceability.md` ustoupí §9 a §9 ustoupí sekci *Guarantees* kořenového [`README.md`](../README.md).

```mermaid
flowchart LR
  U["use-cases.md<br/>scénář"] --> R["requirements.md<br/>požadavek"]
  Q["quality-model.md<br/>pohled z normy"] -.-> R
  R --> T["traceability.md<br/>důkaz"]
  T -->|při rozporu platí| S9["architecture.md §9<br/>nárok česky"]
  S9 -->|při rozporu platí| G["README.md – Guarantees<br/>kanonický nárok"]
```

## Pravidla

- **Volba se nejdřív zapíše** do `decisions/` (a rejstříku), pak se programuje. Provedení rozhodnutého, oprava ani test volbou nejsou — zkouška: zeptá se čtenář *proč tohle a ne jiné*?
- **Rozhodnutí se nepřepisují:** změna = nový soubor a `nahrazeno NNN`, změna části = nový soubor a stav `platí; <část> nahrazuje NNN` na obou stranách (rozh. [150](decisions/150-a-part-of-a-decision-is-replaced-by-a-new-file-and-both-statuses-say-so.md)); `revidováno` jen pro nepředvídaný případ před implementací ([`decisions/README.md`](decisions/README.md)).
- **Změna chování končí v `architecture.md`**; běh a testy v `ORMConvertor/README.md`, záznam a metodika běhu v `runs/`, posun hranice v `subset.md`, změna nároku či důkazu v `traceability.md`; hotová položka mizí z `open-items.md`.
- **Zmražené se nepřepisuje:** `requirements.md`, `baseline.md`, audity, záznamy běhů, schválený záměr, specifikace a zpráva o projektu.
- **Živé dokumenty popisují jen současnost, stručně:** žádná historie („od data", „do té doby", jak se co našlo — to nese git a anotace značek), žádné odůvodnění (odkaz na rozhodnutí), každý fakt na jednom místě; žádné počty, které další změna posune (kolik je testů, položek, vad, příkladů, dotazů, záznamů) — pojmenuj množinu a odkaž, kde se počítá; číslo zůstává jen tam, kde je samo faktem (zafixovaná verze, změřená hodnota s datem, číslo požadavku, údaj zmrazeného dokumentu nebo datované analýzy); tabulky a schémata (`mermaid`) mají přednost před odstavci.
- **Obě README nesou návod a nárok, ne stav vývoje:** do `open-items.md` neodkazují, vývoj nevyprávějí a záznamy běhů nenesou. Záznam běhu je v `runs/` (rozh. [167](decisions/167-records-of-runs-and-measurements-have-a-folder-of-their-own.md)): popsaný běh vlastním souborem, krátký záznam řádkem přehledu; co běh našel a jak se to opravilo, nese rozhodnutí a git.
- **Žánr se nemíchá:** odůvodnění jen v `decisions/`, stav v `architecture.md` a `subset.md`, zbývající práce jen v `open-items.md` (nálezy auditu tím seznamem nejsou). Mezera v kódu není automaticky chyba.
- **`docs/` je česky**, zbytek repozitáře anglicky; zafixované verze kanonicky v `architecture.md`, „Zafixované verze".
