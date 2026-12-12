# 237 — Časový parametr Hibernatu se váže textem ISO, okamžik proti sloupci `datetime` se v cílech Javy převádí na `datetime`; pásmo s letním časem a rok před 1582 jsou meze

Datum: 2026-12-12
Stav: platí; nahrazuje zápis vazby parametru času dne (`t.toString()`) rozh. [236](236-a-time-of-day-in-hibernate-is-read-whole-by-an-annotation-and-bound-as-the-conversion-of-its-iso-text.md)
Požadavky: F7–F9, F10, F11, S1
Podklad: rozhodnutí [040](040-boundary-of-the-handed-over-artifact.md), [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [083](083-parameter-as-the-fifth-operand-shape.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md), [234](234-a-string-against-a-datetime-or-a-smalldatetime-is-the-value-the-server-converts-it-into-and-sql-gets-a-moment-in-the-form-every-language-reads-alike.md), [235](235-a-temporal-constant-in-jpql-is-a-cast-of-its-iso-text-hibernate-into-the-java-type-eclipselink-into-the-sql-server-type.md), [236](236-a-time-of-day-in-hibernate-is-read-whole-by-an-annotation-and-bound-as-the-conversion-of-its-iso-text.md); měření 2026-12-12 nad sloupci `datetime2(7)`, `datetime`, `date` a `datetimeoffset(7)` v SQL Serveru 2022 kontejneru sady s ovladačem mssql-jdbc 13.4.0, v JVM s pásmem UTC i `Europe/Prague` (javové `MomentClaimsTest` balíků `hibernate`, `eclipselink` a `mybatis`)

## Kontext

Rozhodnutí 236 ukázalo, že Hibernate váže parametr času dne nepřesně. Změřili jsme totéž pro okamžik (`LocalDateTime`), datum (`LocalDate`) a okamžik s posunem (`OffsetDateTime`) ve všech třech cílech Javy, a MyBatis i pro čas dne. Hodnoty jsme volili tak, aby zachytily sedm číslic zlomku, hodinu, kterou pásmo s letním časem přeskočí (`2025-03-30 02:30` v Praze), dvojznačnou hodinu podzimního přechodu, rok 1500 a hodnotu sloupce `datetime` mimo celé setiny sekundy (`…30.127`):

| Případ | Hibernate 7.4.5 | EclipseLink 5.0.0 | MyBatis 3.5.19 |
|---|---|---|---|
| zlomek o sedmi číslicích, dvojznačná hodina, `LocalDate` 1500 a 1 | přesně | přesně | přesně |
| okamžik v přeskočené hodině, pásmo JVM s letním časem | parametr (JPQL i nativní) nenajde řádek, entita i nativní projekce vrátí `03:30`, zápis uloží `03:30`; nastavení `java_time_use_direct_jdbc` i `@JdbcType(LocalDateTimeJdbcType.class)` spraví entitu a JPQL, nativní SQL ne; text ISO převedený v dotazu (`cast(:p as LocalDateTime)`, nativně `cast(?1 as datetime2)`) parametr najde | parametr a zápis přesně, entita i nativní projekce vrátí `03:30` | přesně |
| totéž pod pásmem UTC | přesně | přesně | přesně |
| parametr proti sloupci `datetime` s hodnotou `…30.127` | nenajde; HQL nemá jméno převodu na `datetime` a `sql('cast(? as datetime)', :p)` v porovnání odmítne; nativně `cast(cast(?1 as datetime2) as datetime)` nad textem najde | nenajde; `cast(:p as datetime)` najde, i se zlomkem pod milisekundu a v přeskočené hodině | nenajde; `CAST(#{p} AS datetime)` najde, i uvnitř `<foreach>` |
| `OffsetDateTime` před 1582-10-15 | parametr nenajde, zápis uloží o devět dní dřív (i s `@JdbcType(OffsetDateTimeJdbcType.class)`), čtení přesně; převedený text ISO najde | parametr nenajde, zápis o devět dní dřív, čtení přesně; text na místě parametru JPQL odmítne, parametr nese typ atributu | parametr nenajde, zápis o devět dní dřív, čtení přesně |
| čas dne `LocalTime` | rozh. 236 | rozh. 236 | ve výchozím nastavení ovladače parametr chyba serveru („time and datetime are incompatible“), zápis `.1233333`; s `sendTimeAsDatetime=false` přesně; čtení přesně |

Text ISO musí nést sekundy: `LocalDateTime.toString` píše celou minutu bez nich (`2025-03-30T02:30`) a SQL Server takový text jako `datetime2` nepřečte. Formátovače `DateTimeFormatter.ISO_LOCAL_TIME`, `ISO_LOCAL_DATE_TIME` a `ISO_OFFSET_DATE_TIME` píšou sekundy vždy a zlomek jen tolika číslicemi, kolik má.

Příčiny jsou tři. Hibernate převádí okamžik přes `java.sql.Timestamp` v pásmu JVM; EclipseLink tak okamžik čte. Ovladač váže okamžik jako `datetime2` a SQL Server ho se sloupcem `datetime` porovná až po převodu sloupce na `datetime2`, přičemž trojsetina sekundy (`.1266667`) se nerovná žádnému desetinnému zlomku milisekund. A `OffsetDateTime` před zavedením gregoriánského kalendáře ovladač posune o devět dní, o rozdíl juliánského kalendáře v roce 1500, ve všech třech cílech stejně. Ve všech případech jde o jiné řádky nebo jiné hodnoty bez záznamu (053, F11). Cíle .NET toto rozhodnutí nemění; jak váží okamžik ony, měření nezkoumalo.

## Zvažované varianty

1. **Všechno uvést jako meze.** Zamítáme: parametr proti sloupci `datetime` vrací jiné řádky pro dvě třetiny hodnot, které sloupec drží, a vady parametrů Hibernatu mají v jeho jazyce opravu. Jiné řádky, které jdou napravit, mezí nejsou (053).

2. **Pásmo JVM bez letního času a `java_time_use_direct_jdbc` uvést jako konfiguraci konzumenta a artefakt nechat.** Pásmo spraví bod přeskočené hodiny ve všech cílech, nativní SQL i čtení EclipseLinku. Neopraví ale parametr proti `datetime` ani okamžik s posunem před 1582, a nástroj pásmo konzumenta nevidí. Rozhodnutí 235 pro konstantu závislou na pásmu zvolilo zápis, který na pásmu nezávisí, kde ho jazyk má; parametr je táž hodnota na druhé straně porovnání.

3. **Psát `@JdbcType(LocalDateTimeJdbcType.class)` na každý atribut okamžiku v Hibernatu.** Zamítáme. Spraví entitu a JPQL Hibernatu, ale ne jeho nativní SQL ani čtení EclipseLinku, takže záruka by na pásmu závisela dál. A anotace by stála na každém sloupci okamžiku každé entity Hibernatu, ne jen u času dne nad milisekundy jako v rozh. 236.

4. **Dotaz Hibernatu s parametrem okamžiku psát nativním SQL.** Zamítáme: nativní SQL Hibernatu váže okamžik stejně a převedený text funguje i v JPQL.

5. **Parametr proti `datetime` převádět v Javě zaokrouhlením na trojsetiny.** Zamítáme: je to znovu napsaný převod serveru se svými zaokrouhlovacími pravidly, kdežto `cast(… as datetime)` nechává převod serveru, týž mechanismus jako rozh. 234 pro řetězec proti `datetime`.

6. **Opravit, co jazyk cíle vysloví; kde nevysloví, odmítnout vadu, která nastane vždy, a vyslovit mez, která závisí na pásmu konzumenta nebo na rozsahu hodnoty.**

## Rozhodnutí

**Volíme variantu 6:**

- **Hibernate váže každý časový parametr kromě data textem ISO a převádí ho v dotazu.** Čas dne, okamžik i okamžik s posunem. Vazba je `java.time.format.DateTimeFormatter.ISO_LOCAL_TIME|ISO_LOCAL_DATE_TIME|ISO_OFFSET_DATE_TIME.format(p)`. V JPQL stojí `cast(:p as LocalTime|LocalDateTime|OffsetDateTime)`, v nativním SQL `cast(?1 as time|datetime2|datetimeoffset)`. Tím se mění i vazba času dne z rozh. 236 (`t.toString()`).
- **Okamžik proti sloupci `datetime` převádí každý cíl Javy na `datetime`.** EclipseLink v JPQL `cast(:p as datetime)` a v nativním SQL `cast(?1 as datetime)`. MyBatis `CAST(#{p} AS datetime)`, i uvnitř `<foreach>`. Hibernate, jehož HQL převod na `datetime` nevysloví, píše takový dotaz nativním SQL (`Fallback`) jako `cast(cast(?1 as datetime2) as datetime)` nad vázaným textem.
- **Odmítá se, co žádný zápis nedoručí a co by bylo špatně vždy:** kolekce okamžiků proti `datetime` v obou cílech JPA a okamžik porovnaný zároveň s `datetime` a s jiným okamžikem v cílech Javy.
- **Vyslovené meze:**
  - okamžik v hodině, kterou pásmo JVM s letním časem přeskočí: čtení entity v obou implementacích JPA, nativní projekce, zápis a kolekce okamžiků v Hibernatu;
  - okamžik s posunem před 1582-10-15: zápis ve všech třech cílech, parametr v EclipseLinku a MyBatisu;
  - čas dne v MyBatisu: ve výchozím nastavení ovladače parametr selže a zápis uloží trojsetiny; přesně až s `sendTimeAsDatetime=false`.

**Proč text v Hibernatu.** Je to mechanismus rozhodnutí 235 a 236 pro každou časovou hodnotu Hibernatu: konstanta i parametr přijdou serveru jako text ISO a vyloží je on, celé, ať je pásmo JVM, nastavení ovladače a konfigurace Hibernatu jakékoli. Jeden zápis pro všechny tři skaláry je méně pravidel než výjimka pro každou vadu. Datum se nemění, Hibernate ho váže přesně, i rok 1500 a rok 1. Formátovač je plně kvalifikovaný, takže artefakt nežádá import, který by konzumentská třída neměla.

**Proč převod na `datetime`.** Hodnota, kterou sloupec `datetime` drží a kterou cíl Javy přečte (`…30.127`), má jako parametr najít svůj řádek; převod parametru na serveru porovná obě strany v typu sloupce, jako SQL Server porovnává řetězec se sloupcem `datetime` (rozh. 234). Převádí jen parametr, který stojí proti sloupci `datetime`; brána to pozná z doslovného typu sloupce (rozh. 234), stejně jako u řetězce. Sloupec `smalldatetime` se na `datetime` převádí přesně, a parametr proti němu se tedy převádí také. Parametr, který stojí zároveň proti jinému okamžiku, jedna vazba neobslouží (převod by jinde ořízl hodnotu na trojsetiny), proto `Failure`.

**Proč se kolekce okamžiků v Hibernatu nevyřazuje.** Na místě seznamu `IN` převod nestojí. Vada nastane jen pro hodnotu v přeskočené hodině pod pásmem s letním časem, tedy v konfiguraci konzumenta. Odmítnout kvůli tomu každý dotaz se seznamem okamžiků by vzalo dotazy, které v pásmu bez letního času vracejí řádky přesně. Proti `datetime` je vada stálá, a kolekce se tam proto odmítá. Kolekce časů dne zůstává odmítnutá (rozh. 236).

**Proč jsou meze mezemi.** Čtení okamžiku v přeskočené hodině v EclipseLinku a v nativní projekci nemá zápis, který by ho spravil; pásmo JVM je fakt konzumentského projektu (rozh. 040), v pásmu bez letního času je hodnota přesná. Okamžik s posunem před zavedením gregoriánského kalendáře posouvá ovladač ve všech třech cílech; převedený text ho obchází jen v Hibernatu, jehož parametr text nese, zápis neobchází nic. Čas dne MyBatisu váže handler `java.time` MyBatisu přes ovladač; převod hodnoty na text by v mapperu potřeboval `<bind>`, kterou čtení MyBatisu odmítá jako dynamickou značku (rozh. [084](084-mybatis-wrapper-over-the-shared-sql-reading.md)). Nastavení ovladače je táž konfigurace, jakou rozhodnutí 236 uvádí pro zápis Hibernatu.

**Čtení zpět.** Parser JPQL čte převod parametru na `LocalTime`, `LocalDateTime`, `OffsetDateTime`, jejich jména v SQL Serveru a na `datetime` jako ten parametr s jeho skalárem. Sdílená čtečka T-SQL totéž pro `CAST(@p AS time|datetime2|datetimeoffset)` bez přesnosti či s přesností 7, `CAST(@p AS datetime)` a `CAST(CAST(@p AS datetime2) AS datetime)`; převod čehokoli jiného na `datetime` zůstává nečtený. Brána převod na `datetime` při novém zápisu odvodí znovu ze sloupce, takže směr Java → Java vrátí, co cíl napsal.

**Fakta drží testy u háčků:** javové `MomentClaimsTest` balíků `hibernate`, `eclipselink` a `mybatis` a `hibernate/TimeOfDayFractionClaimsTest`, xUnitové `Combined/MomentParameterTest` a `Combined/TimeOfDayFractionTest`. Upgrade, který fakt změní, selže tam.

## Důsledky

- **Změna chování.** Dotaz Hibernatu s parametrem okamžiku či okamžiku s posunem ho váže textem a převádí; parametr času dne Hibernatu se váže formátovačem místo `toString`. Dotaz s okamžikem proti `datetime` převádí parametr na `datetime` (Hibernate nativním SQL s `Fallback`). Nově se odmítá kolekce okamžiků proti `datetime` v cílech JPA a okamžik proti `datetime` a jinému okamžiku zároveň v cílech Javy.
- **Kód.** Brána `AbstractQueryBuilder` si u parametru pamatuje, zda stojí proti `datetime` (`ComparisonWithDatetime`, `DatetimeComparison`). `JpaImplementationProfile.TemporalParametersAsText` (nahrazuje příznak času dne rozh. 236) a `DatetimeCast`; `JpaTemporalParameters` (nahrazuje `JpaTimeOfDay`); `JpqlQueryVisitor.Parameter`; `AbstractJpaQueryBuilder`; `JpaNativeSqlQueryBuilder`; `MyBatisSqlQueryBuilder.Placeholders`; `JpqlQueryParser.ParseCast`; `SqlQueryReader.ReadCast`. Model se nemění. `AbstractWrappers` nese jen sdílený fakt brány, žádný framework (S1).
- **Dokumentace.** `architecture.md` §5 a §9, `subset.md` 2.2 a 2.4, `traceability.md` F7–F9, *Guarantees* v kořenovém `README.md`.
