# 238 — Okamžik v cílech .NET: Dapper váže okamžik proti uvedenému `datetime2` jako `DateTime2`, NHibernate převádí okamžik proti `datetime` v nativním SQL; bez typu sloupce váže cíl jako zdroj

Datum: 2026-12-12
Stav: platí; část *kde typ chybí, vázat jako zdroj* nahrazuje 253
Požadavky: F10, F11, F13, S1
Podklad: rozhodnutí [015](015-mapping-fact-completion-from-the-catalog.md), [019](019-neutral-database-type-vocabulary.md), [083](083-parameter-as-the-fifth-operand-shape.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md), [118](118-nhibernate-writes-a-linq-form-beside-its-hql.md), [234](234-a-string-against-a-datetime-or-a-smalldatetime-is-the-value-the-server-converts-it-into-and-sql-gets-a-moment-in-the-form-every-language-reads-alike.md), [237](237-a-temporal-parameter-of-hibernate-is-bound-as-iso-text-and-a-moment-against-a-datetime-column-is-converted-into-a-datetime.md); měření 2026-12-12 nad sloupci `datetime2(7)` a `datetime` v LocalDB sady (`Combined/MomentBindingTest`)

## Kontext

Rozhodnutí 237 ukázalo, že ovladač Javy váže okamžik jako `datetime2` a proti sloupci `datetime` tak nenajde hodnotu, kterou sloupec drží. Změřili jsme totéž pro tři cíle .NET, nad sloupcem `datetime2(7)` s hodnotou `…30.1234567` a sloupcem `datetime` s hodnotou `…30.127`; dotazy psal nástroj ze zdroje Dapper, jehož typy doplnil katalog, a vedle nich jsme spouštěli ručně upravené metody nad týmž mapováním:

| Parametr `DateTime` proti | Dapper 2.1.79 | NHibernate 5.7.0 | EF Core 10.0.10 |
|---|---|---|---|
| `datetime2(7)`, hodnota `…30.1234567` | nenajde (váže `datetime`, hodnotu zaokrouhlí na trojsetiny); `DynamicParameters` s `DbType.DateTime2` najde, i celou sekundu; seznam s `DbType.DateTime2` Dapper odmítne („No mapping exists“) | najde, v HQL i v LINQ | najde |
| `datetime`, hodnota `…30.127` | najde | nenajde v HQL ani v LINQ, ani se `SetParameter(…, NHibernateUtil.DateTime\|DbTimestamp\|Timestamp)`, ani s `cast(:at as DateTime)` či `cast(:at as datetime)`; nativní `CAST(:at AS datetime)` najde | najde |

Dapper tedy váže okamžik vždy jako `datetime`, NHibernate vždy jako `datetime2`, EF Core podle typu sloupce v mapování. Dapper proti `datetime2` a NHibernate proti `datetime` vracejí jiné řádky bez záznamu (053).

Typ sloupce ale cíl nezná vždy. Katalog doplňuje jen fakty, které cíl vyjádří (rozh. 015), a Dapper ani MyBatis typ sloupce nevyjádří, takže pro ně katalog nedoplní nic. Ze zdroje Dapper či MyBatis do cíle Dapper či MyBatis model typ sloupce nenese; nese ho, kde ho uvádí zdroj (EF Core, NHibernate, JPA s typem) nebo kde ho katalog doplnil pro cíl, který ho vyjádří.

## Zvažované varianty

1. **Mez uvést a nic nepsat.** Zamítáme ze stejného důvodu jako rozh. 237: jiné řádky, které jdou napravit, mezí nejsou.

2. **Dapper vázat vždy jako `DateTime2`.** Podle konvence rozh. 019 je sloupec bez doslovného typu `datetime2`. Zamítáme: tam, kde model typ nenese, protože ho zdroj Dapper neuvádí, je sloupec takový, jaký je v databázi. Sloupec `datetime` by pak `DateTime2` nenašel. Překlad Dapper → Dapper by se změnil proti zdroji a nikdo by nevěděl, kterým směrem.

3. **Pro Dapper doplňovat z katalogu typ sloupce, proti němuž stojí parametr.** Byla by to nová poptávka katalogu, poptávka dotazu po faktu entity, kterou rozhodnutí 015 a 105 neznají. Zamítáme ji pro tuto vadu jako nepřiměřenou: týká se jen dvojice zdroj bez typů → Dapper.

4. **NHibernate: jiný typ v mapování nebo v `SetParameter`, nebo převod v HQL.** Zamítáme: změřeno, žádná z vyzkoušených podob hodnotu nenajde.

5. **Dapper vázat jako `DateTime2` tam, kde mapování uvádí `datetime2`; NHibernate psát dotaz s okamžikem proti `datetime` nativním SQL s převodem; kde typ chybí, vázat jako zdroj.**

## Rozhodnutí

**Volíme variantu 5:**

- **Dapper** váže parametr okamžiku, jehož každý výskyt stojí proti sloupci, o kterém mapování uvádí okamžik, jenž není `datetime` ani `smalldatetime` (rodina `Timestamp` bez doslovného typu, rozh. 019), jako `DateTime2`. Vazba jde přes `DynamicParameters`, jeden `Add` na parametr: `parameters.Add("at", at, DbType.DateTime2)`. Proti `datetime` a tam, kde mapování typ neuvádí, zůstává anonymní objekt, tedy výchozí vazba Dapperu. Kolekce okamžiků proti uvedenému `datetime2` je `Failure`: Dapper pro seznam typ nevezme a jeho prvky by zaokrouhlil.
- **NHibernate** píše dotaz s parametrem okamžiku proti sloupci `datetime` nativním SQL (`Fallback`) s `CAST(:at AS datetime)`. HQL převod na `datetime` nemá, tvar LINQ se nepíše (rozh. 118: únikovou cestu druhý tvar nedoprovází). Kolekce okamžiků proti `datetime` je `Failure`: `SetParameterList` ji rozvine do zástupných znaků, kolem kterých převod nestojí.
- **Okamžik porovnaný zároveň s `datetime` a s jiným okamžikem** je v Dapperu i NHibernatu `Failure`, jako v cílech Javy (rozh. 237): jedna vazba neodpoví obojímu.
- **EF Core** se nemění.

**Proč jen tam, kde typ mapování uvádí.** Tam, kde ho uvádí, je vazba, která hodnotu doručí celou, známá a změřená. Tam, kde ho neuvádí, nástroj neví, který ze dvou typů sloupec má, a každá volba by jeden z nich rozbila. Výchozí vazba Dapperu je pak tím, co dělal zdroj, a překlad Dapper → Dapper zůstává převodem (S2). Je to vyslovená mez: ze zdroje bez typu sloupce do Dapperu se okamžik proti `datetime2` porovná zaokrouhlený, jako ve zdroji.

**Proč `DynamicParameters`.** Je to vazba, kterou Dapper sám nabízí pro parametr s typem; nevyžaduje převod textu ani jiný import než ten, který metoda Dapperu potřebuje beztak (`Dapper`, `System.Data`). Ostatní parametry dotazu jdou do téhož objektu bez typu, takže se jejich vazba nemění.

**Proč nativní SQL v NHibernatu.** Je to únik rozhodnutí 113 pro konstrukci, kterou jazyk cíle nevysloví, a týž zápis, jaký pro Hibernate zvolilo rozh. 237. Brána pozná sloupec `datetime` z doslovného typu (rozh. 234), který katalog NHibernatu doplní, protože NHibernate typ sloupce vyjádří.

**Fakta drží test u háčků:** `Combined/MomentBindingTest` (frameworky nad LocalDB a dotazy, které nástroj píše), xUnitové `Combined/MomentParameterTest` (zápis). Upgrade, který fakt změní, selže tam.

## Důsledky

- **Změna chování.** Dotaz Dapperu s parametrem okamžiku proti sloupci uvedenému jako `datetime2` váže parametr přes `DynamicParameters` jako `DateTime2`. Dotaz NHibernatu s parametrem okamžiku proti `datetime` jde do nativního SQL bez tvaru LINQ. Nově se odmítá kolekce okamžiků proti uvedenému `datetime2` v Dapperu, kolekce proti `datetime` v NHibernatu a okamžik proti `datetime` a jinému okamžiku zároveň v obou.
- **Kód.** Brána `AbstractQueryBuilder` si u parametru pamatuje i to, zda stojí jen proti sloupcům uvedeným jako `datetime2` (`ComparedWithStatedDatetime2Only`). `DapperSqlQueryBuilder.Emit`; `NHibernateHqlQueryBuilder.FinalizeQuery`; `NHibernateNativeSqlQueryBuilder.Emit`; `NHibernateMoments`. Model se nemění (S1).
- **Dokumentace.** `architecture.md` §5 a §9, `subset.md` 2.4, `traceability.md` F10 a F13, *Guarantees* v kořenovém `README.md`.
