# 229 — Dotaz, který vybírá jedinou celou entitu nad zdrojem řádků, jenž její řádek může opakovat, píše cíl Hibernate celý nativním SQL; jeho HQL by vrátilo méně řádků

Datum: 2026-12-12
Stav: platí
Požadavky: F7, F10, F11, F13, S1
Podklad: rozhodnutí [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [076](076-java-wrappers-in-csharp-jvm-in-containers.md), [089](089-differential-verification-as-the-fourth-level-over-a-query.md), [101](101-a-join-along-an-association-path-is-derived-from-the-relation.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md), [227](227-hibernate-hands-a-result-of-one-entity-over-once-per-entity-and-the-query-is-read-as-distinct-fetch-changes-no-rows.md); měření 2026-12-12: Hibernate 7.4.5 nad SQL Serverem (`hibernate/EntityResultClaimsTest` javové sady, tvrzení o nativním dotazu s třídou entity)

## Kontext

Rozhodnutí 227 změřilo, že Hibernate 7.4.5 předá výsledek, jehož výběr je jediná entita, s každou entitou jednou, ať její řádek zopakoval kterýkoli join či další kořen, a uzavřelo čtení takového dotazu ze *zdroje* Hibernate. Opačný směr nechalo otevřený: dotaz jiného zdroje, který vybírá celý řádek jedné tabulky nad joinem, jenž ho opakuje — `SELECT c.* FROM Customers c JOIN Orders o ON …` z Dapperu a MyBatisu, `Join(…).Select(x => x.c)` z LINQ, `select c from Customer c join c.Orders o` z NHibernatu a EclipseLinku —, vrací zákazníka tolikrát, kolik má objednávek. Builder JPQL ho psal do Hibernatu jako `select c from Customer c join Order o on …` a Hibernate z něj vrátil každého zákazníka jednou: méně řádků než zdroj, bez záznamu. To je přesně případ, který pravidlo jiných řádků (rozh. 053, 070) vylučuje.

Změřeno k tomu navíc: nativní dotaz, kterému se předá třída entity (`createNativeQuery(sql, Customer.class)`), drží entitu jednou za každý řádek, který SQL vrátí — nad týmiž daty tři entity tam, kde HQL vrátí dvě.

| Hibernate 7.4.5 | rodič se dvěma dětmi, rodič s jedním |
|---|---|
| `select p from P p join p.children c` | 2 entity |
| `createNativeQuery("SELECT p.* FROM P p INNER JOIN C c ON …", P.class)` | 3 entity |

## Zvažované varianty

1. **Ponechat HQL a přidat záznam.** Artefakt by dál vracel jiné řádky; záznam na tom nic nemění a `Loss` slibuje tytéž řádky. Zamítáme.

2. **Odmítnout (`Failure`).** Řádky by se neměnily, ale tvar je běžný — každý dotaz Dapperu, který vybírá řádek jedné tabulky podle spojené, a každý `SelectMany` vracející rodiče — a jeho význam má v SQL přesné vyjádření, které Hibernate umí spustit. Odmítalo by se přeložitelné, a to jen proto, že jeden ze šesti cílů předává výsledek jinak.

3. **Jiný tvar v HQL, který řádky drží.** Hibernate předává řádek po řádku hodnoty a dvojice (`select c, o …`, `select c.id, c.name …`). Dvojice ale mění typ výsledku z entity na pole a hodnoty entitu neztvární vůbec; artefakt by vracel tytéž řádky v jiném tvaru, než jaký zdroj vrací a jaký cílový program čeká. Přepínač, který by sjednocení entit vypnul, HQL ani objekt dotazu nemá. Zamítáme.

4. **Nativní SQL únikovou cestou (rozh. 113).** Úniková cesta je mechanismus, kterým cíl píše dotaz, jejž jeho jazyk nevysloví: celý v SQL dialektu, přes API nativních dotazů, se záznamem `Fallback`. Dotaz „entita jednou za každý řádek“ je takový — HQL Hibernatu ho nevysloví, protože každý výsledek s jedinou entitou sjednotí — a měření říká, že nativní dotaz s třídou entity řádky drží. Výsledek zůstává entitou, řádky jsou tytéž, cenou je vazba artefaktu na dialekt, kterou záznam jmenuje.

## Rozhodnutí

**Volíme variantu 4. Vybírá-li dotaz na nejvyšší úrovni jedinou celou entitu, neuvádí `DISTINCT`, neseskupuje a některý jeho zdroj řádků může řádek vybrané entity opakovat, cíl Hibernate ho nepíše v HQL, ale celý nativním SQL (`Fallback`, `Projection`), se jménem vybrané entity a zdroje řádků v záznamu. Cíl EclipseLink ho píše dál v JPQL: předává řádek po řádku.**

Kdy zdroj řádků entitu opakovat může, říká totéž pravidlo, jakým čtečka rozhodnutí 227 pozná dotaz zdroje Hibernate: opakovat ji může každý join kromě vnitřního a levého, jehož podmínka rovností váže celý primární klíč spojené entity — tak do builderu přichází i join po jednohodnotové asociaci (rozh. 101) —, a je-li vybraná entita spojenou stranou, opakuje ji už kořen. Pravidlo se ptá mapy spojené entity a jejího klíče; kde převod mapu nemá nebo mapa klíč nezná, platí, že opakovat může. Je to nadhodnocení bezpečným směrem: dotaz, který ve skutečnosti nic neopakuje, vyjde nativním SQL se stejnými řádky, nikdy HQL s jinými.

Rozhodnutí se týká jen nejvyšší úrovně dotazu, který není množinovou operací: poddotaz, člen množinové operace a tělo mezivýsledku předává Hibernate tak, jak je vrací SQL (změřeno rozh. 227), a celý řádek mezivýsledku se píše jako jeho sloupce. Dotaz s `DISTINCT` — i ten, který vznikl čtením zdroje Hibernate podle rozhodnutí 227 — se píše v HQL: `select distinct c` vrací v Hibernatu tytéž řádky jako v SQL.

Fakt je profilem implementace (`JpaImplementationProfile.HandsAnEntityOverOncePerResult`), jedním pro čtení i zápis: z něj bere háček čtečky rozhodnutí 227 i krok builderu.

## Důsledky

- **Kód.** Příznak profilu a jeho hodnota v `HibernateDescriptor.Profile`; `AbstractJpaQueryBuilder.FinalizeQuery` se ptá `RepeatedEntityResult` a hlásí `ReportUnspoken`; pravidlo o joinu na celý klíč je jedno pro čtečku i builder (`EntityJoinKey.IsJoinedOnto`). Model, únikový builder ani orchestrace se nemění (S1).
- **Testy.** Fakt frameworku v `hibernate/EntityResultClaimsTest`; převod `Hibernate/HibernateRepeatedEntityResultTest`; kategorie `WholeEntityOverARepeatingJoin` sdílené matice tvarů, kterou obě sady měří 4. stupněm (rozh. 089) — Hibernate ji jako zdroj nevysloví a jako cíl ji píše únikovou cestou.
- **Dokumentace.** `architecture.md` §5, `subset.md` 1.3, 1.4 a 2.6.
