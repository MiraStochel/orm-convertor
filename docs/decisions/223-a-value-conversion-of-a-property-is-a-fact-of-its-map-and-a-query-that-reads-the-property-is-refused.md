# 223 — Převod hodnoty vlastnosti mezi sloupcem a objektem je fakt její mapy a dotaz, který vlastnost čte, se odmítá; převod se nenese ani tam, kde má cíl protějšek

Datum: 2026-12-09
Stav: platí
Požadavky: F11, F13, S1
Podklad: rozhodnutí [030](030-scope-of-version-1-0.md), [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [132](132-ef-core-fluent-configuration-is-read-as-a-bounded-syntactic-subset.md), [169](169-a-fixed-width-value-is-the-value-sql-returns-in-every-target.md), [222](222-a-global-query-filter-of-ef-core-is-a-fact-of-the-entity-and-a-query-over-the-entity-that-does-not-ignore-it-is-refused.md); měření 2026-12-09: EF Core 10.0.10 jeho překladem bez spojení (`EFCore/EFCoreValueConversionProviderTest`), NHibernate 5.7.0 jeho plánem dotazu (`NHibernate/NHibernateHqlProviderTest`, *YesNoComparesTheStoredCharacterAndHandsOverABoolean*), Hibernate 7.4.5 a EclipseLink 5.0.0 nad SQL Serverem (`ConvertClaimsTest`); spuštění zdrojů nad daty při srovnání nástroje s jazykovými modely z 2026-12-08

## Kontext

Převod hodnoty mezi sloupcem a objektem — EF Core `HasConversion`, JPA `@Convert` s `AttributeConverter`, NHibernate `type="YesNo"`, `TrueFalse` a uživatelský typ (`IUserType`) — dává programu jinou hodnotu, než sloupec drží, a dotaz nad vlastností porovnává sloupec s hodnotou převedenou. Změřeno: EF Core píše `Price > 10m` nad převodem na centy jako `[Price] > CAST(1000 AS bigint)`; NHibernate píše `IsActive = true` nad `YesNo` jako `IsActive='Y'` a sloupec předá jako `Boolean`; Hibernate i EclipseLink vrátí pro `active = true` nad převodníkem `'Y'`/`'N'` řádek s `'Y'` a hodnotu předají jako `Boolean`.

Mezireprezentace nese sloupec, ne převod. Čtečky dávaly převodu `Loss` u mapování (fluent volání, anotace) nebo `Incompleteness` typu (NHibernate) a dotazy nad vlastností se vydávaly. Srovnání s jazykovými modely změřilo, co z toho vychází: uživatelský typ šifrující e-mail vrátil 0 řádků místo 1, `'Y'` přečtené cílem EF Core jako `false`, centy stokrát větší, `YesNo` do Dapperu parametr `bool` proti `CHAR(1)`, který server odmítne. Tytéž řádky, které `Loss` slibuje (`subset.md` 2.12), to nejsou.

## Zvažované varianty

1. **Ponechat.** Zamítáme: dotaz pracuje s uloženou hodnotou místo hodnoty zdroje a záznam u mapování to neříká.

2. **Nést převod tam, kde má cíl protějšek** — `YesNo` jako `AttributeConverter` v JPA a jako `HasConversion` v EF Core, `@Convert` jako `YesNo`, dotaz do SQL s porovnáním proti uložené hodnotě. Protějšek je jedna ku jedné jen mezi vestavěnými převody NHibernatu a ručně psanými převodníky; `HasConversion` je lambda, `AttributeConverter` a `IUserType` jsou třídy, jejichž kód nástroj nečte a přepisovat ho mezi jazyky by byl překlad programu, ne mapování. Do cílů Dapper a MyBatis by převod šel jen jako výraz v každém dotazu a v každé materializaci entity. Nesla by se nová oblast modelu (převod jako fakt s hodnotami) a nové druhy artefaktů — tytéž, které rozhodnutí 169 pro čtení pevné šířky z EF Core a NHibernatu odmítlo. Zamítáme pro tuto verzi.

3. **Odmítat každý dotaz nad entitou s převedenou vlastností.** Jednoduché, jako globální filtr rozhodnutí 222, ale převod na rozdíl od filtru netýká řádků, jen hodnot jedné vlastnosti: dotaz, který ji nečte (`select c.Name … where c.Id = :id`), vrací totéž co zdroj. Zamítáme: odmítal by přeložitelné dotazy.

4. **Převod jako fakt mapy vlastnosti a odmítnutí dotazu, který vlastnost čte.** `PropertyMap.ValueConversion` nese, jak zdroj převod uvádí; zapíše ho čtení konfigurace EF Core (`HasConversion`), čtení anotací JPA (`@Convert`) a čtení `hbm.xml` (`YesNo`, `TrueFalse`, typ mimo registr NHibernatu nad skalární vlastností). Brána šablony builderu odmítne dotaz, který vlastnost porovnává, řadí, seskupuje či vrací — kdekoli v dotazu, i v poddotazu a mezivýsledku — a dotaz, který programu předává celou entitu (celý řádek v projekci nejvyššího rozsahu nebo tělo bez projekce, pravidlo Q3).

## Rozhodnutí

**Volíme variantu 4. Převod hodnoty vlastnosti je fakt její mapy (`PropertyMap.ValueConversion`) a brána šablony builderu odmítá (`Failure`, `Expression`, jménem entity a vlastnosti) každý dotaz, který vlastnost čte, včetně předání celé entity; dotaz, který ji nečte, se vydává. Převod se nenese, ani kde má cíl protějšek.** Mapovací záznam u převodu (`Loss`, `Incompleteness`) zůstává: entita s vlastností nad holým sloupcem je artefakt chudší o převod.

Fakt sdílí mapa, jako filtr rozhodnutí 222, takže platí pro dotazy všech jednotek převodu. Typ NHibernatu se za převod bere, jen stojí-li nad skalární vlastností: nad výčtem je jménem výčtu, jehož hodnotu NHibernate ukládá číslem.

## Důsledky

- **Model.** `PropertyMap.ValueConversion`.
- **Kód.** `AbstractEntityBuilder.SetValueConversion`; zápis v `EFCoreFluentConfigurationParser` (`HasConversion`), `JpaAnnotationReader` a `JpaMappingWriter` (`@Convert`), `NHibernateXMLMappingParser` (`ConvertsTheValue`); brána `GateConvertedValues` (`AbstractQueryBuilder.ConvertedValues.cs`) po typování výrazů. Orchestrace se nemění (S1).
- **Testy.** Fakty frameworků v testech výše; převod `Combined/ValueConversionTest` (EF Core, NHibernate `YesNo` a uživatelský typ, Hibernate `@Convert`; dotaz, který vlastnost nečte).
- **Dokumentace.** `architecture.md` §7 (brány před kroky), `subset.md` 2.2.
