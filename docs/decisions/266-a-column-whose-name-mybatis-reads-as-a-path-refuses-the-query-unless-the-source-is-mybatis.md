# 266 — Sloupec výsledku, jehož jméno MyBatis čte jako cestu (tečka, hranatá závorka), dotaz do MyBatisu odmítne; ze zdroje MyBatis projde, protože tam cestou je

Datum: 2026-12-22
Stav: platí
Požadavky: F8, F10, F11, F13, S6
Podklad: rozhodnutí [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [104](104-a-projection-into-a-sql-target-materializes-as-an-untyped-row.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md) a [255](255-a-row-of-nulls-mybatis-hands-over-as-null-is-recorded-where-the-projection-may-yield-one.md); měření 2026-12-22 proti MyBatisu 3.5.19 (javový `mybatis/ResultMappingClaimsTest`); [běh SEDE 2026-12-19](../runs/2026-12-19-sede.md), dotazy s360094, s542974 a s862485

## Kontext

Alias `[Ave. score]` je v T-SQL jméno jako každé jiné. MyBatis plní řádek projekce do mapy (`resultType="map"`) a jméno sloupce přitom čte jako cestu:

| Sloupce řádku | Co MyBatis 3.5.19 vrátí |
|---|---|
| `[Ave. score]`, `Other` | `{Ave={ score=5}, Other=7}` — pod jménem `Ave. score` nic |
| `[a[0]]]`, `Other` | výjimka: vlastnost `a` je prázdná |
| `[Q]`, `[Q.Other]` | výjimka: `Integer` nemá vlastnost `Other` |
| `[Plain name]`, `[x#y$z]` | obě hodnoty pod svým jménem |

V běhu SEDE tak celý sloupec přišel prázdný bez záznamu. Pro zdroj MyBatis je to naopak zamýšlené chování: jPetStore aliasem `"product.productId"` plní vnořenou vlastnost.

## Zvažované varianty

1. **Přepsat alias** (`Ave_ score`) a zaznamenat to. Dotaz by prošel, jenže výsledek by měl jiné jméno sloupce než zdroj a program, který ho čte, by dál dostal prázdnou hodnotu. Nové jméno by si nástroj vymyslel a musel by hlídat, že se nepotká s jiným. Zamítáme.
2. **Přidat `<resultMap>`, který sloupec přejmenuje.** Vlastnost v ní MyBatis čte jako cestu také, takže jde o tutéž variantu 1 delší cestou. Zamítáme.
3. **Ponechat zápis a říci to záznamem.** Hodnota by v řádku byla, ale na místě, kam ji zdroj nedal, a u závorky a dvojice `Q`, `Q.Other` by dotaz spadl až za běhu. Zamítáme.
4. **Dotaz odmítnout a sloupec jmenovat.** Tak už nakládá EF Core se jménem, které není identifikátorem C#: třída řádku nemá, kam hodnotu dát (rozhodnutí 113). MyBatis je v téže situaci, jen s jinou množinou jmen.

## Rozhodnutí

**Volíme variantu 4.** Projekce do mapy, jejíž sloupec nese v názvu `.` nebo `[`, je `Failure` se jménem sloupce. Výjimkou je dotaz přečtený ze zdroje MyBatis (`AbstractQueryBuilder.AliasesAreNestedPaths`): tam řádek vnořený byl i ve zdroji a cíl ho vnoří stejně. Uživatel, který jméno sloupce změnit může, ho změní ve zdroji; záznam mu říká které.

## Důsledky

- **Změna chování.** Dotaz s takovým aliasem do MyBatisu z ostatních pěti zdrojů: `Failure` místo tichého prázdného sloupce.
- **Testy.** Javový `mybatis/ResultMappingClaimsTest` (tabulka výše), `Combined/TableNamedByQueriesTest`.
- **Dokumentace.** `subset.md`; položka v `open-items.md` odpadá.
