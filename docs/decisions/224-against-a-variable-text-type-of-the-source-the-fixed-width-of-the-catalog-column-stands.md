# 224 — Proti typu proměnné délky textu ze zdroje stojí pevná šířka sloupce z katalogu

Datum: 2026-12-09
Stav: platí; nahrazuje rozh. 015 v tom, že při neshodě typu zdroj katalog přebije, pro neshodu `VarChar` zdroje a `Char` katalogu
Požadavky: F5, F9, F11
Podklad: rozhodnutí [015](015-mapping-fact-completion-from-the-catalog.md), [010](010-diagnostics-as-returned-data.md), [019](019-neutral-database-type-vocabulary.md), [150](150-a-part-of-a-decision-is-replaced-by-a-new-file-and-both-statuses-say-so.md), [169](169-a-fixed-width-value-is-the-value-sql-returns-in-every-target.md); měření 2026-12-09: NHibernate 5.7.0 předá text tak, jak ho vrátí čtečka (`NHibernate/NHibernateHqlProviderTest`, *AVariableTextTypeHandsThePaddingOver*), EclipseLink 5.0.0 hodnotu sloupce `CHAR` ořeže, Hibernate ne (`CharTrimmingClaimsTest`); spuštění zdroje NHibernate nad daty při srovnání nástroje s jazykovými modely z 2026-12-08 (klíč `AnsiString` nad `CHAR(5)`, EclipseLink vrátil `EUR` místo `EUR  `)

## Kontext

Rozhodnutí 169 drží všechny cíle u hodnoty, kterou SQL vrací: sloupec pevné šířky ji doplní mezerami na šířku. Pevnou šířku nástroj pozná z typu `Char` mapy, a ten často doplní až katalog. Rozhodnutí 015 při neshodě zdroje a katalogu nechává hodnotu zdroje (pravidlo E9) a neshodu hlásí jako `Conflict`.

Zdroj NHibernate, který mapuje klíč nad `CHAR(5)` typem `AnsiString`, tím říká, jak NHibernate hodnotu váže (`DbType.AnsiString`), ne jak sloupec hodnotu ukládá. Program zdroje přesto dostane `'EUR  '` — sloupec ji doplní, a typ NHibernatu text předá, jak ho čtečka vrátí (změřeno). Podle pravidla E9 ale `VarChar` zdroje přebil `Char` katalogu, mapa o pevné šířce nevěděla, a `Loss`, který `subset.md` 2.2 pro klíčový sloupec pevné šířky v cíli JPA slibuje, nevznikl. EclipseLink pak klíč vrátil ořezaný a jiný než zdroj, beze slova.

## Zvažované varianty

1. **Ponechat pravidlo E9 a záznam svázat s neshodou.** Cíl by musel vědět o pevné šířce mimo typ mapy — nový fakt modelu jen kvůli jedné neshodě, a cíle, které pevnou šířku podle rozhodnutí 169 doplňují či ořezávají, by ho četly vedle typu. Dvě cesty k jednomu faktu. Zamítáme.

2. **Pevná šířka katalogu stojí proti proměnné délce zdroje.** Typ textu proměnné délky ve zdroji nevypovídá o tom, co sloupec s hodnotou udělá; pevná šířka je fakt sloupce, který katalog zná přímo, a hodnota, k níž rozhodnutí 169 drží cíle, se řídí jím. Neshoda zůstává `Conflict` — nástroj ji neřeší mlčky (rozh. 010) —, jen ji rozhodne katalog. Obrácený případ (zdroj `Char`, katalog `VarChar`) i každá jiná neshoda typu zůstávají podle pravidla E9.

## Rozhodnutí

**Volíme variantu 2. Uvádí-li zdroj u vlastnosti typ `VarChar` a katalog u jejího sloupce `Char`, doplnění z katalogu nastaví `Char` a hlásí `Conflict` (`DatabaseType`) s důvodem; unicode zdroje platí dál, chybí-li, doplní ho katalog.** Cíle pak drží hodnotu sloupce podle rozhodnutí 169: EclipseLink nese převodník doplnění u neklíčového sloupce a u klíče říká `Loss`, že ho vrátí ořezaný.

Z rozhodnutí 015 přestává platit, že zdroj katalog přebije, pro tuto jednu neshodu (150).

## Důsledky

- **Kód.** `CatalogCompletion.CompleteColumn`: větev `VarChar` proti `Char` před obecnou neshodou typu.
- **Testy.** `Catalog/FixedWidthOverAVariableTextTypeTest` (konflikt, `Loss` klíče do EclipseLinku, převodník doplnění u neklíčového sloupce).
- **Dokumentace.** `architecture.md` (doplnění z katalogu), `subset.md` 2.2.
