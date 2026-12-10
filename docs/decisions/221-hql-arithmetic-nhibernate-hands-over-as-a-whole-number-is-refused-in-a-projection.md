# 221 — Promítnutou aritmetiku HQL, kterou NHibernate předá jako celé číslo, parser odmítá; kde provider desetinnou hodnotu drží nebo kde výraz jen porovnává server, čte se jako dosud

Datum: 2026-12-09
Stav: platí
Požadavky: F10, F13, S1
Podklad: rozhodnutí [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [107](107-an-expression-is-the-sixth-operand-shape-and-stands-wherever-an-operand-stands.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md), [161](161-a-window-aggregate-is-a-window-of-the-vocabulary-and-the-whole-row-of-a-definition-beside-columns-is-its-columns.md); měření 2026-12-09 proti NHibernate 5.7.0 z plánu dotazu bez spojení (`NHibernate/NHibernateHqlProviderTest`, *TheProviderTypesArithmetic*) a z převodu hodnoty (*TheProviderRoundsADecimalItHandsOverAsAWholeNumberHalfToEven*); spuštění zdroje nad daty při srovnání nástroje s jazykovými modely z 2026-12-08 (součin, `sum`, `max` a dělení ve čtyřech dotazech)

## Kontext

Zápisová strana fakt zná od počátku výrazů (rozh. 107): visitor HQL píše aritmetiku desetinného a celého čísla jako `cast(… as decimal)` se záznamem `Convention`, protože NHibernate 5.7.0 ji jinak předá jako celé číslo. Čtecí strana obrácené pravidlo neměla. Zdroj HQL `select ol.Quantity * ol.UnitPrice …` nad mapováním s `precision="18" scale="4"` nástroj četl jako desetinný součin a cíl vracel 112,5 tam, kde zdroj předá 112 — jiná hodnota bez záznamu, třída selhání, kterou rozhodnutí 053 a 070 zakazují.

Měření ukázalo, že o typu nerozhoduje jazyk, ale to, zda mapování desetinné vlastnosti uvádí přesnost nebo měřítko (atributy, parametry typu `Decimal(18,2)` i vnořený `<column>`):

| Výraz v projekci | Typ, který provider předá |
|---|---|
| desetinné číslo s přesností a celé číslo (`*`, `/`, `+`, `-`, na kterékoli straně) | to celé číslo — `Int16`, `Int32`, `Int64` |
| totéž dál v aritmetice s celým číslem, v `abs`, `round`, `coalesce`, `case`; `max`, `min` / `sum` | celé číslo / `Int64` |
| desetinné číslo bez přesnosti na kterékoli straně; dvě s přesností; parametr | `Decimal` |
| literál se zlomkem, `double`; `avg` | `Double` |
| `cast(… as decimal)` | `Decimal` |

SQL je ve všech případech holá operace: desetinné číslo počítá server a provider ho teprve na klientu převede na celé, zaokrouhlením na sudou (`Convert.ToInt32` — 62,5 → 62, 63,5 → 64, 3,875 → 4). Ve `where`, `having` a `order by` počítá a porovnává jen server, řádky se nemění. Provider LINQ NHibernatu tentýž součin přetypuje na desetinný a předá `Decimal` (změřeno), takže se ho rozhodnutí netýká.

## Zvažované varianty

1. **Číst jako dosud** a typ nechat na cíli. Zamítáme: cíl vrací jinou hodnotu, než zdroj předá, bez záznamu (053, 070).

2. **Přeložit věrně**: výraz zabalit do převodu na celé číslo. Slovník modelu má `Cast` na celé číslo, který v SQL, LINQ i JPQL usekává (3,875 → 3), a `Round`, který T-SQL zaokrouhluje od nuly (62,5 → 63); zaokrouhlení na sudou ve slovníku není a skládat ho z `CASE`, zbytku po dělení a funkce, která ve slovníku chybí, by znamenalo psát pro šest cílů výraz, jehož hodnotu by každý musel změřit znovu — kvůli tvaru, který ve zdroji je spíš nechtěnou vlastností provideru než záměrem. Převod na klientu navíc selže přetečením tam, kde výraz na serveru projde. Zamítáme.

3. **Odmítnout promítnutou hodnotu jmenovitě**, `Failure` s důvodem a s tím, jak zdroj upravit (`cast(… as decimal)`, který provider předá jako `Decimal` a nástroj čte), a vše ostatní číst jako dosud: projekci, jejíž typ provider dá desetinný nebo plovoucí, i výraz ve `where`, `having` a `order by`.

## Rozhodnutí

**Volíme variantu 3. Parser HQL NHibernatu odmítá dotaz, jehož projekce vnějšího dotazu předává hodnotu, kterou provider NHibernate 5.7.0 typuje jako celé číslo, ačkoli ji server počítá jako desetinnou — aritmetiku desetinné vlastnosti, jejíž mapování uvádí přesnost nebo měřítko, s celým číslem, nesenou až do projekce aritmetikou s celými čísly, `abs`, `round`, `coalesce`, `case`, `sum`, `max` či `min`. Záznam `Failure` (`Expression`) jmenuje hodnotu, převod na klientu a úpravu zdroje.** Pravidla typu nese `NHibernateHqlArithmetic` podle tabulky výš; jiná projekce a výraz mimo projekci se čtou beze změny.

Projekce poddotazu se neposuzuje: jeho hodnotu porovnává server. Skalární poddotaz přímo v projekci vnějšího dotazu se posuzuje také ne — jak provider typuje jeho hodnotu, změřené není.

## Důsledky

- **Kód.** `NHibernateHqlArithmetic` (typ promítnuté hodnoty podle provideru), volaný z `NHibernateHqlQueryParser.EmitProjections` jen v hloubce poddotazů 0 (`subQueryDepth`). Zápisová strana (`cast(… as decimal)` se `Convention`) se nemění, takže výstup builderu NHibernatu se čte zpět.
- **Testy.** Fakt provideru drží `NHibernate/NHibernateHqlProviderTest` (*TheProviderTypesArithmetic*, *TheProviderRoundsADecimalItHandsOverAsAWholeNumberHalfToEven*); čtení `NHibernate/NHibernateHqlWholeNumberArithmeticTest`. Fixtura čtvrtého stupně mapuje desetinnou cenu bez přesnosti, a kategorie `ArithmeticInAProjection` proto tvar nepokrývá.
- **Dokumentace.** `architecture.md` §5 (*Výraz*), `subset.md` (negativní polovina).
