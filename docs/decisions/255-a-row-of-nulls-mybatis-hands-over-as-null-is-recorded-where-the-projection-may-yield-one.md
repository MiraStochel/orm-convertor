# 255 — Řádek samých `NULL`, který MyBatis předá jako `null`, se zaznamená tam, kde ho projekce může dát

Datum: 2026-12-16
Stav: platí
Požadavky: F8, F11, F13, S1
Podklad: rozhodnutí [040](040-boundary-of-the-handed-over-artifact.md), [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [084](084-mybatis-wrapper-over-the-shared-sql-reading.md), [104](104-a-projection-into-a-sql-target-materializes-as-an-untyped-row.md), [210](210-a-guid-property-is-a-string-in-the-mybatis-class-because-mybatis-has-no-type-handler-for-uuid.md), [212](212-a-property-whose-getter-would-be-getclass-is-a-java-member-with-an-underscore-and-a-mybatis-query-takes-the-result-map-of-its-entity.md); měření 2026-12-16 v SQL Serveru 2022 kontejneru sady (javový `mybatis/ColumnTypeClaimsTest`)

## Kontext

Projekci, která nevrací celou entitu, píše cíl MyBatis s `resultType="map"`. MyBatis pak předá řádek jako mapu klíčovanou sloupci (rozh. 104). Srovnání s jazykovými modely (2026-12-15) našlo dotaz Dapperu `SELECT m.City, m.Country … LEFT JOIN Members m …`, u kterého lístek bez člena dává řádek, jehož oba sloupce jsou `NULL`. Dapper takový řádek vrátí jako řádek dvou `NULL`. MyBatis místo něj v seznamu předal `null`, a to bez záznamu.

Změřili jsme, co MyBatis 3.5.19 s výchozí konfigurací předá pro řádek samých `NULL` a řádek s jednou hodnotou (`NULL, NULL` a `Brno, NULL`):

| Tvar příkazu | Výsledek |
|---|---|
| `resultType="map"` | `[null, {City=Brno}]` |
| `resultType="map"`, jediný sloupec | `[null, {City=Brno}]` |
| `<resultMap type="map">` se dvěma `<result>` | `[null, {City=Brno}]` |
| `resultType` třídy řádku se dvěma vlastnostmi | `[null, OriginRow{Brno, null}]` |
| `resultType="map"` s nastavením `returnInstanceForEmptyRow` | `[{}, {City=Brno}]` |

MyBatis tedy řádek, ve kterém nenajde žádnou hodnotu, nevytvoří v žádném tvaru výsledku. Na jeho místo dá `null`, ale místo v seznamu zachová, takže počet řádků sedí. Jinak se zachová jen tehdy, když konfigurace konzumenta nastaví `returnInstanceForEmptyRow`. I pak řádek přijde jako prázdná mapa: klíč sloupce bez hodnoty v mapě MyBatisu chybí i v řádku, který nějakou hodnotu má.

## Zvažované varianty

1. **Psát výsledek tak, aby řádek přežil.** Výsledná mapa (`resultMap`) ani třída řádku fakt nemění, jak ukazuje měření. Přežil by jen řádek, který nese hodnotu, jež nikdy není `NULL`, například přidaný sloupec konstanty. Ten by ale změnil tvar výsledku, protože mapa by měla klíč, který zdroj nevrací. Zamítáme.

2. **Psát konfiguraci `returnInstanceForEmptyRow`.** Konfiguraci nevydáváme. Je faktem projektu konzumenta (rozh. 040, 210) a nastavení platí pro všechny příkazy projektu, ne pro jeden. Ani s ním by řádek nebyl řádkem zdroje: přišel by jako prázdná mapa. Zamítáme.

3. **Odmítnout dotaz** jako dotaz, který vrací jiné řádky (rozh. 053). Zamítáme. Řádky jsou tytéž co do počtu i pořadí a hodnoty se dají odvodit: `null` na místě řádku znamená právě řádek samých `NULL`. Jde o jinou podobu téže informace, ne o jiný výsledek. Odmítnutí by vzalo každý dotaz s nepovinným sloupcem nebo vnějším spojením, tedy obvyklé dotazy.

4. **Zapsat dotaz beze změny a zaznamenat `Convention`** tam, kde projekce řádek samých `NULL` dát může.

## Rozhodnutí

**Volíme variantu 4.** Cíl MyBatis zapíše dotaz jako dosud. Je-li výsledkem mapa (projekce, ne celá entita) a může-li řádek nést `NULL` ve všech sloupcích, připojí záznam `Convention` (`Projection`): MyBatis takový řádek předá jako `null` na jeho místě v seznamu, pokud konfigurace nenastaví `returnInstanceForEmptyRow`, a prvek `null` zastupuje řádek samých `NULL`.

**Kdy může být řádek samých `NULL`.** Rozhoduje to sdílená otázka šablony `RowMayBeAllNull`. Řádek nemůže být samých `NULL`, nese-li sloupec, který nikdy `NULL` není:

- literál jiný než `NULL`,
- počet (`COUNT`, `COUNT_BIG`),
- sloupec tabulky, jejíž mapování v něm `NULL` nepřipouští, pokud tabulka nestojí na nepovinné straně vnějšího spojení: na pravé straně levého spojení, na levé straně pravého nebo na kterékoli straně plného spojení, kde může chybět celý řádek.

Agregát jiný než počet může `NULL` dát (nad žádnou hodnotou) a výraz se nehodnotí. Množinová operace se posuzuje po operandech: stačí jeden, který řádek samých `NULL` dát může. Dotaz nad celou entitou má v řádku klíč, a záznam proto nedostane.

**Proč záznam, a ne nic.** Rozdíl je skutečný: konzument, který čte řádek jako mapu, dostane na tom místě `null`. F11 nedovoluje, aby rozdíl artefaktu proti zdroji zůstal tichý. Záznam vzniká jen tam, kde k rozdílu dojít může, takže nezaplavuje dotazy, jejichž řádek vždy nese hodnotu: klíč, `NOT NULL` sloupec bez vnějšího spojení, počet.

**Fakta drží testy u háčků:** javový `mybatis/ColumnTypeClaimsTest` (pět tvarů z tabulky) a xUnitový `MyBatis/MyBatisEmptyRowTest` (kdy záznam vzniká a kdy ne). Verze MyBatisu, která chování změní, selže tam.

## Důsledky

- **Změna chování.** Projekce MyBatisu, jejíž řádek může být samých `NULL`, nese záznam `Convention`. Artefakt se nemění.
- **Kód.** `AbstractQueryBuilder.RowMayBeAllNull` (sdílená otázka, žádný framework) a `MyBatisSqlQueryBuilder.Emit`.
- **Dokumentace.** `architecture.md` §5 (zápis MyBatisu), `subset.md` (záporná polovina, vyslovená mez cíle).
