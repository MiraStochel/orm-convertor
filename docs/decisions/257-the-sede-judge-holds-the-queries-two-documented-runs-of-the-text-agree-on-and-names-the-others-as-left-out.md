# 257 — Soudce SEDE drží dotazy, na kterých se shodly dva doložené běhy textu, ostatní jmenuje jako vynechané; cesta cizího artefaktu klíč `sede:` nedostává

Datum: 2026-12-16
Stav: platí; nahrazuje odstavec *Kdo ho soudí* rozh. 208
Požadavky: F13, T1, T2, T3
Podklad: rozhodnutí [089](089-differential-verification-as-the-fourth-level-over-a-query.md), [149](149-fiben-as-a-third-reference-domain-run-on-demand-against-a-judge-of-our-own.md), [150](150-a-part-of-a-decision-is-replaced-by-a-new-file-and-both-statuses-say-so.md), [157](157-a-target-cell-that-differs-by-a-stated-limit-does-not-block-the-fiben-judge.md), [170](170-rows-tied-on-the-ordering-key-compare-as-a-set-and-a-fiben-slice-gets-a-deciding-key.md), [172](172-a-foreign-artifact-enters-the-verification-levels-as-a-directory-with-a-manifest-beside-the-client.md), [208](208-sede-as-the-fourth-reference-domain-over-the-dba-stack-exchange-dump-judged-by-a-judge-of-our-own.md), [209](209-the-rows-a-catalog-run-compares-with-are-the-catalogs-text-run-as-it-stands-in-both-suites-and-dapper-is-a-target-like-the-others.md); záznamy běhů SEDE [2026-11-08](../runs/2026-11-08-sede-2.md) a [2026-11-10](../runs/2026-11-10-sede.md)

## Kontext

Rozhodnutí 208 dalo katalogu SEDE regresního soudce po vzoru FIBEN: vzniká z prvního doloženého běhu, kde se zdroj a cíle nad daty shodnou, texty jsou přečtené proti titulkům a vzorek je přepočítaný ručně. Rozhodnutí 209 pak určilo, že řádky zdroje dává v obou sadách text katalogu spuštěný tak, jak stojí, a že soudce vzniká z řádků textu.

Máme dva doložené běhy téhož textu nad týmiž daty: javovou půlku běhu [2026-11-08](../runs/2026-11-08-sede-2.md) (text přes JDBC, 1 200 dotazů) a .NET běh [2026-11-10](../runs/2026-11-10-sede.md) podle rozh. 209 (text přes ADO.NET, 1 197 dotazů). Jejich srovnání ukázalo, co u FIBEN nenastalo:

- **U 47 dotazů vrátil týž text ve dvou bězích jiné řádky.** Příčiny jsou tři a žádná není vadou běhu: text řádky neurčuje (výřez `TOP` bez řazení nebo s remízou na hraně, okenní pořadí s remízou, seskupení textu, jehož zástupce kolace nerozliší), text čte čas běhu, a součet či průměr čísel s plovoucí čárkou vyjde v poslední číslici podle pořadí, ve kterém server sčítá. Katalog FIBEN jsme psali my a takové texty v něm nejsou; SEDE psali uživatelé a text se podle rozh. 208 nemění.
- **Tři dotazy .NET běh nevyslovil**, protože vracejí `uniqueidentifier` a kanonická forma .NET sady pro něj neměla pravidlo; javová sada ho vykreslila jako text, který jí předá ovladač.
- **Podmínka shody cílů ztratila smysl.** Od rozh. 209 cíl do soudce nevstupuje: soudce jsou řádky textu a cíl, který se liší, je červená buňka běhu, ne vada soudce. Běh 2026-11-10 má 18 dotazů s rozdílem cíle proti zdroji; jejich příčiny jmenuje záznam.
- **Přečíst 1 201 textů proti titulkům není proveditelné** a nic by neurčilo: stav *podle autora* je v katalogu nárok na text (jedno platné čtení nad schématem, rozh. 208), ne na to, že text odpovídá na titulek.

Zároveň zůstala otevřená otázka z položky SEDE: zda má cesta cizího artefaktu (rozh. 172) a experimentální běh dostat klíč `sede:` tak, jak mají `fiben:`.

## Zvažované varianty

1. **Soudce ze všech řádků .NET běhu, jak je kandidát nese.** Nejjednodušší, ale 47 dotazů by v každém dalším běhu selhalo na soudci, aniž se cokoli změnilo, a javová půlka by selhávala i tam, kde .NET půlka náhodou projde. Soudce, který je červený bez příčiny, přestane být čten. Zamítáme.
2. **Texty bez určujícího řazení doplnit o řazení, jak rozh. 170 doplnilo výřezy FIBEN.** U FIBEN šlo o náš převod; u SEDE je text obsah autora pod CC BY-SA a rozh. 208 z něj dělá měřítko právě tím, že se nemění. Čas běhu a pořadí sčítání by navíc řazení nespravilo. Zamítáme.
3. **Nový běh obou půlek a soudce až z něj.** Stojí den a půl stroje a nedá nic, co dva doložené běhy nedaly: řádky textu na nástroji nezávisí (rozh. 209), takže je starší běh říká stejně platně jako nový. Zamítáme.
4. **Soudce drží dotaz, na kterém se oba běhy textu shodly; dotaz, na kterém se neshodly nebo který běh soudce nevyslovil, soudce jmenuje jako vynechaný i s důvodem.** Volíme.

## Rozhodnutí

> **Soudce katalogu SEDE (`database/sede/judge.tsv`) vzniká z řádků, které text katalogu vrátil přes ADO.NET v běhu [2026-11-10](../runs/2026-11-10-sede.md). Drží dotaz, u kterého týž text vrátil tytéž řádky i přes JDBC v běhu [2026-11-08](../runs/2026-11-08-sede-2.md). Dotaz, u kterého se oba běhy liší, dotaz, u kterého jiné řádky vrátila kontrola soudce nad daty z 2026-12-16 (`s206384`, výřez s remízou na hraně), a dotaz, jehož řádky běh soudce nevyslovil, má v soudci jediný řádek na pozici 0, který začíná `left out: ` a pokračuje důvodem; takový dotaz se nesoudí. Dotaz bez řádku zůstává tím, čím byl: běh soudce ho nespustil a jeho spuštění v pozdějším běhu je neshoda, kterou řeší nový soudce.**

**Proč dva běhy stačí jako doklad.** Shoda dvou běhů přes dva ovladače, dvě kanonické formy (rozh. 089 drží jejich shodu konformančním souborem) a dva stromy je silnější doklad určenosti textu než jeden běh; neshoda je naopak přímý důkaz, že řádky nejsou vlastností textu a dat. Soudce tak tvrdí jen to, co umí každý další běh zopakovat.

**Proč vynechaný dotaz v soudci stojí, a nechybí.** Chybějící řádek už má význam (běh soudce dotaz nespustil) a ten význam je poplach. Vynechání je jiný fakt — dotaz běžel a jeho řádky se nedrží — a musí být v souboru čitelný i s důvodem, jinak by se z poplachu stal šum nebo z vynechání ticho. Test zdroje proti soudci takový dotaz přeskočí s důvodem ze souboru; cesta cizího artefaktu ho čte jako dotaz bez verdiktu. Značku čtou obě sady v jednom místě (`CatalogRun`), takže ji má k dispozici i soudce FIBEN, který ji dnes nepotřebuje.

**`uniqueidentifier` má pravidlo kanonické formy.** Vykresluje se jako text velkými písmeny, jak ho píše server a jak ho javové sadě předá ovladač; pravidlo nese .NET i javová sada a konformanční soubor. Tři dotazy, které kvůli němu běh soudce nevyslovil, jsou v soudci vynechané s tímto důvodem; do soudce vstoupí s jeho příštím vydáním.

**Co z odstavce *Kdo ho soudí* rozh. 208 neplatí.** Podmínka, že se v běhu soudce shodnou cíle, a čtení všech textů proti titulkům. Vzorek přepočítaný ručně zůstává v rozsahu, který katalog o 1 201 dotazech unese: dva dotazy soudce (`s98005`, `s104035`) jsme nad daty přepočítali jinou formulací a vyšly stejně. Shoda dvou běhů není důkaz určenosti navždy — plán serveru se s časem mění a text s remízou, který se dvakrát shodl, se potřetí shodnout nemusí; takový dotaz se při zjištění vynechá s důvodem a datem, což je změna soudce rozhodnutím.

**Cesta cizího artefaktu klíč `sede:` nedostává.** Klíč `fiben:` existuje proto, že srovnání s jazykovým modelem potřebovalo otázku v přirozeném jazyce nad daty se soudcem. Srovnání s modelem se dnes vede mimo sady nástroje nad vstupy, které si nesou schéma, data i referenční řádky s sebou; katalog nad databází o gigabajtu do nich nepatří a v cestě cizího artefaktu by `sede:` neměl koho soudit. SEDE zůstává tím, čím ho udělalo rozh. 208: mírou nástroje nad T-SQL, které píší lidé.

## Důsledky

- **Soudce:** `database/sede/judge.tsv` nese digest každého souzeného dotazu a řádky tam, kde jich je nejvýš tisíc; vynechané dotazy s důvodem. Hlavička jmenuje oba běhy. Obraz databáze ho načte do tabulky `Judge` jako soudce FIBEN.
- **Kód:** `CatalogRun` obou sad čte značku `left out: `; `SedeRunTest` a `FibenRunTest` obou sad vynechaný dotaz přeskočí s důvodem; `JudgeTable.Agrees` pro něj nedává verdikt. `ResultRow` obou sad vykresluje `uniqueidentifier`.
- **Nárok:** §9 říká o SEDE totéž co o FIBEN — katalog je míra, soudce je regresní pravda, a navíc: soudce nedrží dotazy, jejichž text řádky neurčuje.
- **Co se netvrdí:** soudce neříká, že text odpovídá na svůj titulek, ani že vynechaný dotaz nástroj překládá správně; u vynechaného dotazu zůstává měřítkem shoda cíle s textem v témže běhu, se všemi mezemi, které má text, jenž své řádky neurčuje.
- **Nový soudce** je nové rozhodnutí s datem a důvodem, jak to u FIBEN stanovilo rozh. 149.
