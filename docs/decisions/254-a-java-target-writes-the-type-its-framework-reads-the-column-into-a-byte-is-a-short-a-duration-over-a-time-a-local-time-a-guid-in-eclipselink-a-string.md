# 254 — Cíl Javy píše typ, do kterého jeho framework sloupec čte: bajt jako `short`, dobu trvání nad `time` jako `LocalTime`, GUID v EclipseLinku jako `String`

Datum: 2026-12-16
Stav: platí
Požadavky: F7–F10, F11, F12, S1
Podklad: rozhodnutí [014](014-language-type-model.md), [019](019-neutral-database-type-vocabulary.md), [040](040-boundary-of-the-handed-over-artifact.md), [071](071-five-scalars-with-a-counterpart-in-both-ecosystems.md), [210](210-a-guid-property-is-a-string-in-the-mybatis-class-because-mybatis-has-no-type-handler-for-uuid.md), [233](233-a-datetimeoffset-a-guid-and-a-duration-are-constants-of-the-model-and-a-target-without-a-literal-for-one-writes-native-sql.md), [236](236-a-time-of-day-in-hibernate-is-read-whole-by-an-annotation-and-bound-as-the-conversion-of-its-iso-text.md), [237](237-a-temporal-parameter-of-hibernate-is-bound-as-iso-text-and-a-moment-against-a-datetime-column-is-converted-into-a-datetime.md); měření 2026-12-16 nad sloupci `tinyint`, `time(0)` a `uniqueidentifier` v SQL Serveru 2022 kontejneru sady s ovladačem mssql-jdbc 13.4.0 (javové `ColumnTypeClaimsTest` balíků `hibernate`, `eclipselink` a `mybatis`)

## Kontext

Cíle Javy píšou skalár modelu jako jeho jazykový protějšek podle rozhodnutí 071. Srovnání s jazykovými modely (2026-12-15) ukázalo tři skaláry, u nichž protějšek neodpovídá tomu, co framework Javy ze sloupce SQL Serveru přečte. Každý z nich vede k jiným hodnotám nebo k nepoužitelnému artefaktu, a nikde nevznikne záznam:

- C# `byte` nad `tinyint` se zapsal jako Java `byte`. Ten je znaménkový, takže 200 se přečte jako −56.
- C# `TimeSpan` nad `time(0)` se zapsal jako `java.time.Duration` a Hibernate entitu nepřečetl.
- GUID se zapsal jako `java.util.UUID` a EclipseLink sloupec nepřečetl a parametr nenašel žádný řádek.

Změřili jsme všechny tři frameworky nad týmiž sloupci (řádek 1: `tinyint` 200, `time(0)` 18:30, GUID; řádek 2: 100, 19:00, jiný GUID):

| Typ vlastnosti nebo parametru | Hibernate 7.4.5 | EclipseLink 5.0.0 | MyBatis 3.5.19 |
|---|---|---|---|
| `byte` nad `tinyint` 200 | čte −56 | čte −56 | čte −56 |
| `short` nad `tinyint` 200 | čte 200, vázaný najde řádek | čte 200, vázaný najde řádek | čte 200, vázaný najde řádek |
| `Duration` nad `time` | čtení selže („conversion from time to DECIMAL is unsupported“), vázaný parametr selže („time is incompatible with decimal“) | čtení selže (`ConversionException`) | mapper odmítnut („No typehandler found for property doors“) |
| `LocalTime` nad `time` | čte 18:30; text převedený `cast(:p as LocalTime)` najde řádek (rozh. 236) | čte 18:30 | čte 18:30 |
| `UUID` nad `uniqueidentifier` | čte i váže | čtení selže (EclipseLink-3002, „could not be converted to [class [B]“), vázaný parametr nenajde nic, bez chyby | rozh. 210: vlastnost odmítne mapper, parametr se naváže |
| `String` nad `uniqueidentifier` | — | čte text velkými písmeny; vázaný text najde řádek, i malými písmeny; literál JPQL také | rozh. 210 |

Příčiny jsou tři a všechny leží v jazyce Javy nebo ve frameworku, nikoli ve sloupci. Java nemá bezznaménkový bajt, a sloupec `tinyint` i C# `byte` drží 0 až 255. Java nemá dobu trvání nad sloupcem `time`, který je časem dne. .NET ho čte jako `TimeSpan`, Hibernate považuje `Duration` za číslo, EclipseLink ho nepřevádí a MyBatis pro něj nemá type handler. EclipseLink považuje `UUID` za pole bajtů.

## Zvažované varianty

1. **Vyslovit meze.** Zamítáme. Bajt nad 127 se tiše změní na jiné číslo, což je vada překladu, kterou lze napravit, nikoli vlastnost frameworku. Doba trvání a GUID dávají artefakt, který framework nepřečte vůbec.

2. **Vygenerovat převodníky** (`AttributeConverter<Duration, LocalTime>`, `AttributeConverter<UUID, String>`, type handler MyBatisu). Rozhodnutí 210 tuto cestu zamítlo pro MyBatis a důvody platí i tady. Vznikl by nový druh artefaktu, třída s importem frameworku, a převodník by nepokryl každou cestu: v MyBatisu automatické mapování a v JPA nativní projekci bez entity. Převodník také nic nepřidá, protože hodnota, kterou framework přečte nativně, je táž. Zamítáme.

3. **Změnit skalár v modelu.** `ScalarType.Byte` by se při čtení stal `Short` a `Duration` nad `time` by se stal `TimeOfDay`. Model ale nese, co napsal zdroj (rozh. 014, 071), a .NET cíle mají protějšek přesný: `byte`, `TimeSpan`, `Guid`. Změna modelu by změnila i překlad do .NET. Zamítáme.

4. **Cíl Javy píše typ, do kterého jeho framework sloupec čte.** Jedno pravidlo se ptá na skalár modelu a rodinu sloupce. Pro vlastnost se na ně ptají buildery entit, pro sloupec a parametr typovaný sloupcem buildery dotazů, takže vlastnost a parametr, který se s ní porovnává, mají vždy týž typ.

## Rozhodnutí

**Volíme variantu 4.** Pravidlo drží `JavaColumnScalar`. Buildery entit ho používají pro pole, accessory a části klíče. Buildery dotazů ho používají přes háček šablony `ScalarOverColumn`, který zná celý typovaný pohled dotazu: parametr porovnávaný se sloupcem, konstantu typovanou sloupcem a sloupec výsledku. Deklarace parametru ho použije i tam, kde skalár uvedl zdroj.

- **Bajt je `short`** ve všech třech cílech, nad sloupcem `tinyint` i bez typu sloupce. `short` drží každou hodnotu C# `byte`, sloupce `tinyint` i Java `byte`, takže zápis nic neztratí, odkud skalár přišel. Záznam nevzniká: jde o protějšek modelového bajtu v jazyce bez bezznaménkového bajtu, stejně jako rozhodnutí 014 nechává bezznaménková čísla mimo model. `jdbcType="TINYINT"` MyBatisu se nemění, protože popisuje sloupec, a ten je stále `tinyint`.
- **Doba trvání nad sloupcem rodiny `Time` je `LocalTime`** ve všech třech cílech, se záznamem `Convention` u vlastnosti. Hodnota je táž, jen typ je ten, do kterého Java sloupec `time` čte. Parametr porovnávaný s takovým sloupcem je čas dne, takže ho Hibernate váže textem převedeným v dotazu (rozh. 236, 237). Doba trvání, u níž rodinu sloupce nikdo neuvádí, zůstává `Duration`, protože sloupec nemusí být `time` (NHibernate ukládá `TimeSpan` do `bigint`).
- **GUID je v EclipseLinku `String`**, a to ve vlastnosti, v parametru i v konstantě typované sloupcem. Řídí to příznak profilu `JpaImplementationProfile.GuidAsText`, protože jde o změřenou vlastnost implementace: Hibernate `UUID` čte i váže sám, a tak ho dál píše. U vlastnosti vzniká záznam `Loss` jako v rozhodnutí 210: typ `UUID` se nepřenesl, hodnota ano, jako text, který ovladač předává a který SQL Server při porovnání převede zpět na `uniqueidentifier`. MyBatis drží rozhodnutí 210 beze změny: vlastnost je `String`, parametr `UUID`, protože ho MyBatis naváže.

**Proč pravidlo v cíli, a ne v modelu.** Model říká, co je hodnota. Cíl říká, jak ji jeho jazyk a framework nesou. Rozhodnutí 210 tak už rozhodlo pro MyBatis a GUID a rozhodnutí 236 pro Hibernate a čas dne nad milisekundy. Toto rozhodnutí ten postup sjednocuje do jednoho pravidla pro tři skaláry a tři cíle (S1: nic z toho nezná šablona, háček má jen sdílenou otázku).

**Proč `LocalTime`, a ne `Duration` s převodníkem.** Sloupec `time` je čas dne. `TimeSpan` nad ním je zvyk .NET, který čte `time` jako `TimeSpan`. Rozhodnutí 233 už model nese dobu trvání pod den jako `time` SQL Serveru. Čas dne čtou všechny tři frameworky nativně, takže se zápisem nevzniká nic, co by framework musel znát navíc.

**Fakta drží testy u háčků:** javové `ColumnTypeClaimsTest` balíků `hibernate`, `eclipselink` a `mybatis` a xUnitový `Combined/JavaColumnTypeTest` (zápis). Upgrade frameworku, který fakt změní (EclipseLink začne číst `UUID`, MyBatis dostane handler pro `Duration`), selže tam.

## Důsledky

- **Změna chování.** Cíle Javy píšou bajt jako `short`, dobu trvání nad `time` jako `LocalTime` se záznamem `Convention` a EclipseLink GUID jako `String` se záznamem `Loss`. Totéž platí pro parametry dotazu porovnávané s takovými sloupci.
- **Čtení zpět.** Překlad Java → Java čte `short` jako `Short` a `LocalTime` jako `TimeOfDay`. Okružní překlad .NET → Java → .NET proto vrátí `short` místo `byte` a `TimeOnly` místo `TimeSpan`. Hodnoty se zachovají, typ se rozšíří nebo pojmenuje podle sloupce.
- **Kód.** `JavaColumnScalar` (`JavaEntityParsing`), háček `AbstractQueryBuilder.ScalarOverColumn` s přepsáním v `AbstractJpaQueryBuilder`, `JpaNativeSqlQueryBuilder` a `MyBatisSqlQueryBuilder`, dále `AbstractJpaEntityBuilder.AppendField`, `MyBatisEntityBuilder.AppendField`, `JpaQueryMethod.Parameters`, `MyBatisSqlQueryBuilder.JavaParameters` a `JpaImplementationProfile.GuidAsText`. Model se nemění.
- **Dokumentace.** `architecture.md` §2 a §5, `subset.md` (záporná polovina: GUID v EclipseLinku vedle MyBatisu), `traceability.md` F7–F9.
