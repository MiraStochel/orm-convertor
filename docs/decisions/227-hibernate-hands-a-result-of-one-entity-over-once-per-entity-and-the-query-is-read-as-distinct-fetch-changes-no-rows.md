# 227 — Hibernate předá výsledek s jedinou entitou bez duplicit a dotaz se čte jako `DISTINCT`; `fetch` u joinu řádky nemění v žádném ze tří frameworků a zůstává ztrátou

Datum: 2026-12-10
Stav: platí
Požadavky: F7, F10, F13, S1
Podklad: rozhodnutí [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [076](076-java-wrappers-in-csharp-jvm-in-containers.md), [077](077-hibernate-wrapper-over-the-shared-jpa-layer.md), [080](080-eclipselink-as-the-second-profile-over-the-jpa-layer.md), [101](101-a-join-along-an-association-path-is-derived-from-the-relation.md); měření 2026-12-10: Hibernate 7.4.5 a EclipseLink 5.0.0 nad SQL Serverem (`EntityResultClaimsTest` javové sady v obou balíčcích), NHibernate 5.7.0 spuštěním zdroje nad SQL Serverem (`NHibernate/NHibernateRowsProviderTest`); spuštění překladu nástroje nad daty při srovnání s jazykovými modely z 2026-12-08 (sedm řádků místo čtyř)

## Kontext

`join fetch` se čte jako join bez `fetch` se záznamem `Loss`: `fetch` říká, co se načte s entitou, a mezireprezentace načítání nenese. Srovnání s jazykovými modely ukázalo u dotazu Hibernatu `select c from Customer c join fetch c.orders` jiný počet řádků, než jaký zdroj podle průvodce migrací vrací, a položilo otázku, zda `fetch` kolekce řádky mění. Změřeno:

| Framework | `select p from P p join p.children c` | totéž s `join fetch` |
|---|---|---|
| NHibernate 5.7.0 | kořen jednou za každý prvek kolekce | stejně |
| EclipseLink 5.0.0 | kořen jednou za každý prvek kolekce | stejně |
| Hibernate 7.4.5 | každý kořen jednou | stejně |

`fetch` tedy řádky nemění nikde. Rozdíl dělá Hibernate sám, a ne jen u kolekce: výsledek, jehož výběr je jediná entita, předá s každou entitou jednou, ať její řádek zopakovalo cokoli — join přes kolekci s `fetch` i bez něj, entity join s podmínkou, druhý kořen — a ať je vybraná entita kořenem, nebo spojenou stranou (`select p from Child c join c.parent p`). Hodnoty (`select p.id …`), dvojice (`select p, c …`, `from P p join p.children c` bez výběru) a členy množinové operace předává řádek po řádku. Duplicitní entity odstraňuje až po omezení počtu řádků: `setMaxResults(2)` i `limit 2` nad kořenem se dvěma prvky vrátí jednu entitu. Řadit se smí i hodnotou spojeného řádku.

Nástroj četl takový dotaz Hibernatu jako join a překlad vracel entitu tolikrát, kolikrát ji join zopakoval — v každém cíli jiné řádky než zdroj, bez záznamu.

## Zvažované varianty

1. **Zařadit `fetch` kolekce pod pravidlo jiných řádků a odmítat.** Tak zněla otevřená položka, než se měřilo. Měření ji vyvrací: `fetch` nic nemění, a odmítnutí by nechalo tichý rozdíl u týchž dotazů bez `fetch`.

2. **Odmítat každý dotaz Hibernatu s jedinou entitou nad zdrojem řádků, který ji může opakovat.** Řádky by se neměnily nikdy, ale tvar `select p from P p join p.children c where …` je běžný způsob, jak v HQL vybrat rodiče podle dětí, a jeho význam má v SQL přesné vyjádření. Zamítáme: odmítalo by se přeložitelné.

3. **Číst jako `DISTINCT`.** Řádky jedné entity se liší klíčem, takže „každá entita jednou“ je nad celým řádkem entity totéž co `SELECT DISTINCT`. Model `DISTINCT` nese a každý cíl ho píše; cílový Hibernate vrátí pro `select distinct p` týž výsledek. Dva tvary takové čtení nemají: výřez, protože Hibernate omezuje opakované řádky a teprve pak entity sjednocuje, kdežto `DISTINCT` s omezením vrátí plný počet různých entit; a řazení hodnotou mimo vybranou entitu, které SQL vedle `DISTINCT` nepřipouští.

## Rozhodnutí

**Volíme variantu 3. Dotaz HQL zdroje Hibernate, jehož výběr je jediná celá entita, není množinovou operací, neseskupuje a `distinct` sám neuvádí, se čte jako `select distinct`, může-li některý zdroj řádků těla řádek vybrané entity opakovat; čtení má záznam `Convention`. Stojí-li nad takovým dotazem výřez (`limit`, `offset`, `setMaxResults`, `setFirstResult`) nebo řazení jinou hodnotou než sloupcem vybrané entity, dotaz se odmítá (`Failure`, `Pagination`, resp. `Ordering`). `fetch` u joinu zůstává ztrátou (`Loss`) ve všech třech čtečkách: řádky nemění.**

Řádek vybrané entity může opakovat každý join a každý další kořen kromě vnitřního a levého joinu, který ke každému řádku přidá nejvýš jeden: joinu po jednohodnotové asociaci (N:1, 1:1) a entity joinu, jehož podmínka rovností váže celý primární klíč spojené entity; je-li vybraná entita spojenou stranou, opakovat ji může už sám kořen. Dotaz bez takového zdroje řádků se čte beze změny — `DISTINCT` by v něm nic neříkal. Pravidlo je profilem implementace (čtvrtý háček rozh. 076): EclipseLink a NHibernate předávají řádky tak, jak je vrací SQL, a jejich čtení se nemění.

Rozhodnutí je o čtení zdroje. Opačný směr — dotaz s jedinou entitou nad opakujícím joinem psaný *do* Hibernatu, který z něj vrátí méně řádků než zdroj — jím rozhodnut není a vede ho otevřená položka.

## Důsledky

- **Kód.** Háček `JpqlQueryParser.HandsAnEntityOverOncePerResult`, který přepisuje `HibernateJpqlQueryParser`; tvar těla (`EntityResult`) se sbírá při čtení klauzulí a `ReadEntityResult` ho po přečtení celého dotazu vyhodnotí. Model, builder ani orchestrace se nemění (S1).
- **Testy.** Fakty frameworků v testech výše; čtení `Hibernate/HibernateEntityResultTest`.
- **Dokumentace.** `architecture.md` §5, `subset.md` 2.5 a 2.6.
