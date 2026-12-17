# 260 — JPQL píše desetinný literál jako jeho převod do desetinného čísla, jako které ho typuje T-SQL, takže server počítá a implementace předá desetinné číslo zdroje

Datum: 2026-12-17
Stav: platí
Požadavky: F7, F9, F10, F13, T2, T3, S1
Podklad: rozhodnutí [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md), [161](161-a-window-aggregate-is-a-window-of-the-vocabulary-and-the-whole-row-of-a-definition-beside-columns-is-its-columns.md), [235](235-a-temporal-constant-in-jpql-is-a-cast-of-its-iso-text-hibernate-into-the-java-type-eclipselink-into-the-sql-server-type.md), [256](256-hql-converts-a-decimal-nhibernate-hands-over-as-another-scalar-where-it-is-handed-over-and-nowhere-inside-it.md); měření 2026-12-17 proti Hibernatu 7.4.5 a EclipseLinku 5.0.0 nad SQL Serverem sady (javové `hibernate/DecimalLiteralClaimsTest` a `eclipselink/DecimalLiteralClaimsTest`) a proti SQL Serveru LocalDB (přesnost a měřítko literálu); javová půlka běhu katalogu SEDE ([2026-11-08](../runs/2026-11-08-sede-2.md)), dotazy s98005, s104035, s179026, s239739 a s596263

## Kontext

Javová půlka druhého běhu katalogu SEDE vrátila u pěti dotazů v Hibernatu či EclipseLinku jinou hodnotu než zdroj, bez záznamu, který by rozdíl jmenoval. Všech pět počítá s desetinným literálem: průměr nad `a.Score + 0.0` a `p.Score * 1.0`, podíl `SUM(commentcount) * 1.0 / count(posts.id)`, `ROUND(UpVotes*1.0/(DownVotes+UpVotes)*100.0,1)` a součet `sum(case when … then 1.0 end)`. Zapisovač JPQL psal literál, jak stál ve zdroji. Pro NHibernate tutéž ztrátu řeší rozhodnutí 256 převodem kolem předané hodnoty, protože HQL NHibernatu 5.7.0 nemá převod do desetinného čísla zadané velikosti; co s takovou hodnotou dělají obě implementace JPA, změřené nebylo.

Změřili jsme to javovou sadou nad tabulkou celých čísel (hodnoty v závorce jsou to, co implementace předá programu; `numeric(p,s)` typ, v němž počítá server, čtený přes `SQL_VARIANT_PROPERTY`):

| Výraz | SQL Server nad textem zdroje | Hibernate 7.4.5, literál jak ve zdroji | EclipseLink 5.0.0, literál jak ve zdroji |
|---|---|---|---|
| `up * 1.0` | `numeric(13,1)`, `2.0` | SQL `up*1.0`, server `numeric(13,1)`; `2.0` jako `Double` | literál vázaný jako parametr `float`, server `float`; `2.0` jako `Double` |
| `sum(comments) * 1.0 / count(id)` | `numeric(24,12)`, `1.666666666666` | `1.6666666666666667` jako `Double` | server `float`; `1.6666666666666667` jako `Double` |
| `round(up * 1.0 / (down + up) * 100.0, 1)` | `numeric(29,13)`, `33.3000000000000` | `33.3` jako `Double` | server `float`; `33.3` jako `Double` |
| `sum(case when … then 1.0 else null end)` | `3.0` | `3.0` jako `Double` | `3.0` jako `Double` |
| `avg(score + 0.0)` | `numeric(38,6)`, `0.666666` | `0.666666` jako `Double` | server `float`; `0.6666666666666666` jako `Double` |

Jde o dvě různé věci:

- **Hibernate počítá správně a předá jiný typ.** Literál píše do SQL, jak stojí, takže server počítá desetinné číslo zdroje; hodnotu ale typuje podle literálu, který HQL čte jako `Double`, a desetinné číslo serveru předá jako `Double`. Průměr nad takovou hodnotou převod rozhodnutí 161 do `BigDecimal(38,6)` vrací správně.
- **EclipseLink počítá jinak.** Literál váže jako parametr a ovladač ho pošle jako `float`, takže server počítá součin, podíl, `round`, součet i průměr v plovoucí čárce. Převod průměru rozhodnutí 161 do `DECIMAL(38,6)` pak průměr v plovoucí čárce zaokrouhlí (`0.666667`), kde zdroj desetinný průměr na šestém místě usekne (`0.666666`) — to je jiné šesté místo dotazů s98005 a s104035. Hint, který literály píše do textu (`QueryHints.BIND_PARAMETERS`), serveru vrátí desetinné číslo, EclipseLink ho ale dál předá jako `Double` (`1.666666666666` jako `Double`).

Literál převedený do desetinného čísla vlastní přesnosti a měřítka — `cast(1.0 as BigDecimal(2,1))` v Hibernatu, `cast(1.0 as DECIMAL(2,1))` v EclipseLinku — dal v obou implementacích na každém z pěti tvarů typ, v němž počítá zdroj (`numeric(13,1)`, `(24,12)`, `(29,13)`, `(38,6)`), hodnotu zdroje i s jeho měřítkem (`1.666666666666`, `33.3000000000000`, `0.666666`) a předanou hodnotu jako `BigDecimal`; průměr převedený podle rozhodnutí 161 vrací `0.666666` v obou. Takový literál projde všude, kde literál stojí: v porovnání s parametrem (ten se pak váže jako desetinné číslo), ve výčtu `IN`, v klíči seskupení, v EclipseLinku i pod hintem, který literály píše do textu. Přesnost a měřítko literálu dává T-SQL podle jeho zápisu: měřítko je počet číslic za tečkou, přesnost počet platných číslic celé části a měřítko, aspoň jedna (`0.0` je `numeric(1,1)`, `1.0` `(2,1)`, `100.0` `(4,1)`, `0.05` `(2,2)`, `1.50` `(3,2)`; změřeno proti SQL Serveru).

Jedna odchylka zbývá jen v Hibernatu a s literálem nesouvisí: jeho `count` je SQL `count_big`, tedy `bigint`, a podíl počtem má měřítko, jaké T-SQL dá dělení `bigint` — `numeric(33,21)` s hodnotou `1.666666666666666666666`, kde zdroj s `int` dává `numeric(24,12)` a `1.666666666666`. Hodnota je táž, useknutá o devět míst později.

## Zvažované varianty

1. **Ponechat literál a vyslovit mez.** Hibernate by dál předával `Double` a EclipseLink počítal v plovoucí čárce jinou hodnotu, než spočítá zdroj, a převod průměru by ji na šestém místě zaokrouhlil jinak. Nejde o typ, ale o hodnotu, a ta mezi tvrzení F13 patří. Zamítáme.
2. **Převést celou předanou hodnotu, jako to dělá rozhodnutí 256 pro NHibernate**, do `BigDecimal(38,s)` či `DECIMAL(38,s)`. EclipseLink by převáděl hodnotu, kterou server spočítal v plovoucí čárce, a převod ji zaokrouhlí, kde zdroj usekne (změřeno: `1.666666666667` proti `1.666666666666`). V Hibernatu by převod vyžadoval zvolit měřítko: pevné měřítko hodnotu zaokrouhlí stejně (změřeno pro `BigDecimal(24,12)`), měřítko serveru by zapisovač musel spočítat pravidly T-SQL pro přesnost a měřítko každé operace, funkce a agregátu, a ani pak by převod neřekl víc, než server už spočítal. Zamítáme.
3. **Psát literály každé implementace jejím vlastním prostředkem**: v Hibernatu příponu `1.0bd`, kterou HQL čte jako `BigDecimal` (změřeno: hodnota serveru jako `BigDecimal`), v EclipseLinku hint, který literály píše do textu. Dva mechanismy místo jednoho, přípona není JPQL a hint v EclipseLinku hodnotu dál předá jako `Double` (změřeno); navíc mění vazbu celého dotazu, se ztrátami, které rozhodnutí 235 a 239 vyjmenovávají. Zamítáme.
4. **Desetinný literál psát jako převod do desetinného čísla, jako které ho typuje T-SQL, jmény profilu implementace — týmiž, kterými rozhodnutí 161 převádí průměr — a nic jiného nepřevádět.**

## Rozhodnutí

**Volíme variantu 4.**

- **Co se převádí.** Každá konstanta skaláru `Decimal`, kterou zapisovač JPQL píše, ať stojí kdekoli — v aritmetice, ve funkci, ve větvi `CASE`, v porovnání, ve výčtu, v klíči seskupení: `cast(1.0 as BigDecimal(2,1))` v Hibernatu, `cast(1.0 as DECIMAL(2,1))` v EclipseLinku. Přesnost a měřítko jsou ty, které literálu dává T-SQL podle jeho zápisu. Literál v plovoucí čárce (`1.0E6`) a celé číslo zůstávají, jak jsou: v obou implementacích je server počítá v typu, v němž je počítá zdroj, a implementace ten typ předá (změřeno: `int` jako `Integer`, `float` jako `Double`).
- **Proč na listu a ne kolem hodnoty.** Převod literálu do typu, jaký mu dává T-SQL, nemění nic, co server počítá — typ každé operace nad ním vyjde stejně jako ve zdroji —, a obě implementace pak samy předají desetinné číslo serveru: Hibernate, protože hodnotu typuje podle převedeného operandu, EclipseLink, protože literál pošle jako desetinné číslo. Převod kolem hodnoty (rozhodnutí 256) je v NHibernatu nutný, protože HQL 5.7.0 převod do desetinného čísla zadané velikosti nemá; JPQL obou implementací ho má, takže stačí převést jediné místo, jehož typ je předem známý.
- **Jména typů.** Profil implementace nese jména, pod kterými implementace převádí do celého čísla, dlouhého celého čísla a desetinného čísla zadané velikosti, jedinou sadou (`JpaImplementationProfile.NumberCasts`); průměr rozhodnutí 161 i literál ji čtou. Implementace bez té sady píše literál beze změny.
- **Čtení.** Čtečka JPQL čte převod desetinné konstanty do desetinného čísla právě její přesnosti a měřítka jako tu konstantu, takže artefakt Hibernatu či EclipseLinku jako zdroj dává zpět týž dotaz. Převod do jiné velikosti zůstává odmítnutý jako dnes.
- **Záznam.** Žádný. Převod nemění hodnotu ani typ výsledku proti zdroji; je to pravopis desetinného literálu v JPQL, jako je převod textu pravopisem časové konstanty (rozhodnutí 235).
- **Mez.** Podíl počtem v Hibernatu má měřítko, jaké T-SQL dává dělení `bigint`, protože `count` Hibernatu je `count_big`: táž hodnota, useknutá později než ve zdroji. Kanonická podoba srovnání (rozhodnutí 089) ji zaokrouhlí na šest míst, takže se zdrojem shodná vychází, kdykoli zdroj sám počítá na víc než šest míst; vyslovujeme ji jako mez cíle Hibernate.

## Důsledky

- **Změna chování.** Zdroj s desetinným literálem do Hibernatu a EclipseLinku: aritmetika, `round` a součet nad literálem přicházejí jako `BigDecimal` s hodnotou a měřítkem zdroje, ne jako `Double`; EclipseLink počítá desetinné číslo, ne číslo v plovoucí čárce, takže průměr nad takovou hodnotou vrací šesté místo zdroje; parametr porovnávaný s takovou hodnotou se v Hibernatu váže jako desetinné číslo.
- **Kód.** `JpqlQueryVisitor.Literal` (převod desetinné konstanty), `JpaDecimalLiteral` (přesnost a měřítko literálu podle T-SQL), `JpaImplementationProfile.NumberCasts` a `JpaNumberCasts` (dřív `AverageCasts`), `JpqlQueryParser.ParseCast` (čtení zpět). Ostatní cíle, orchestrace ani mezireprezentace se nemění (S1).
- **Testy.** Javové `hibernate/DecimalLiteralClaimsTest` a `eclipselink/DecimalLiteralClaimsTest` (fakta implementací, odmítnuté varianty 2 a 3, místa, kde literál stojí); v .NET sadě `Combined/JpqlDecimalLiteralTest` (zápis a čtení zpět).
- **Dokumentace.** `architecture.md` §5 (*Výraz*, průměr), `subset.md` (mez podílu počtem v Hibernatu).
