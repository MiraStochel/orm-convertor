# 236 — Čas dne do Hibernatu: atribut čte celý anotace, parametr se váže textem ISO a převádí v dotazu, celý zápis je nastavením ovladače konzumenta

Datum: 2026-12-12
Stav: platí; zápis vazby parametru času dne (`t.toString()`) nahrazuje [237](237-a-temporal-parameter-of-hibernate-is-bound-as-iso-text-and-a-moment-against-a-datetime-column-is-converted-into-a-datetime.md)
Požadavky: F10, F11, F7–F9, S1
Podklad: rozhodnutí [040](040-boundary-of-the-handed-over-artifact.md), [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [079](079-fractional-second-precision-as-second-precision.md), [083](083-parameter-as-the-fifth-operand-shape.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md), [235](235-a-temporal-constant-in-jpql-is-a-cast-of-its-iso-text-hibernate-into-the-java-type-eclipselink-into-the-sql-server-type.md); měření 2026-12-12 nad sloupcem `time(7)` v SQL Serveru 2022 kontejneru sady s ovladačem mssql-jdbc 13.4.0 (javové `TimeOfDayFractionClaimsTest` obou balíků); otevřená položka *Čas dne se zlomkem pod milisekundu čtou a píší cíle JPA zkráceně*

## Kontext

Model nese čas dne (skalár `TimeOfDay`) s přesností sloupce (rozh. 079); `time` bez uvedené přesnosti je v SQL Serveru `time(7)`, zlomek sekundy na sto nanosekund. Oba cíle JPA ho píší jako `LocalTime` a dosud bez dalšího. Změřili jsme, co z hodnoty `08:30:00.1234567` doručí Hibernate 7.4.5 a EclipseLink 5.0.0 v obou nastaveních přepínače ovladače `sendTimeAsDatetime` (výchozí `true`):

| Cesta | Hibernate 7.4.5 | EclipseLink 5.0.0 |
|---|---|---|
| atribut v entitě, v projekci, pod `max`, `coalesce` a `case`, nativní dotaz s třídou entity | přes `java.sql.Time` na milisekundy (`.123`); celý s `@JdbcType(LocalTimeJdbcType.class)` na atributu, nebo s nastavením `hibernate.type.java_time_use_direct_jdbc` | celý; `coalesce` na milisekundy |
| čas dne v projekci nativního dotazu bez třídy entity | na milisekundy, s anotací i s nastavením | na milisekundy |
| zápis atributu | ve výchozím nastavení ovladače `.1233333` (trojsetiny typu `datetime`) s anotací i s nastavením; s `sendTimeAsDatetime=false` s anotací či nastavením celý, bez nich `.1230000` | celý v obou nastaveních |
| parametr `LocalTime` v JPQL i v nativním SQL, jednotlivý i kolekce | ve výchozím nastavení ovladače chyba „The data types time and datetime are incompatible“; s `sendTimeAsDatetime=false` oříznutý na milisekundy — s anotací, s nastavením i se `setParameter(…, LocalTime.class)` stejně | celý v obou nastaveních |
| text ISO vázaný jako řetězec a převedený v dotazu: `cast(:t as LocalTime)`, nativně `cast(?1 as time)` | celý v obou nastaveních ovladače, s anotací i bez ní | — |

Ovladač sám pošle čas ve výchozím nastavení jako `datetime` (`setObject` s `LocalTime` i `setTime`, změřeno typem `sql_variant` na serveru); Hibernate parametr dotazu váže přes `java.sql.Time`, ať atribut mapuje jakkoli.

Jde o tři vady. Čtení vrací jinou hodnotu, než drží zdroj, bez záznamu (F11). Zápis ukládá jinou hodnotu. A dotaz s parametrem času dne do Hibernatu buď selže za běhu, nebo — s druhým nastavením ovladače — vrátí jiné řádky bez záznamu, což rozhodnutí 053 nedovoluje vydat.

## Zvažované varianty

1. **Mez uvést v `subset.md` a nepsat nic.** Zamítáme. Parametr dává chybu nebo jiné řádky, a to mezí není (053); čtení mění hodnotu beze slova, ačkoli Hibernate má zápis, který ji přečte celou.

2. **Obě nastavení — `hibernate.type.java_time_use_direct_jdbc` a `sendTimeAsDatetime=false` — uvést jako fakt konfigurace konzumenta (rozh. 040) a artefakt nechat.** Čtení i zápis by spravila, artefakt by se nezměnil. Zamítáme: nastavení Hibernatu platí pro celou persistenční jednotku, tedy i pro entity mimo převod, a nástroj ho nevidí; konzument, který o něm neví, dostane zkrácené hodnoty bez varování. Hlavně ale parametr nespraví: změřeno, s oběma nastaveními Hibernate porovnává parametr na milisekundy.

3. **Anotaci psát na každý atribut času dne.** Zamítáme: na sloupci `time(0)` až `time(3)` nemění nic, Hibernate milisekundy čte přesně, a jen by zatížila výstup.

4. **Dotaz s parametrem času dne do Hibernatu psát nativním SQL** (rozh. 113). Zamítáme: nativní dotaz váže parametr týmž ovladačem a změřili jsme tutéž chybu i týž ořez.

5. **Dotaz s parametrem času dne do Hibernatu odmítnout.** Zamítáme: Hibernate má zápis, který hodnotu doručí celou v každém nastavení (varianta 6), a odmítnutí by vzalo dotazy, které přeložit jde.

6. **Atribut nad milisekundy anotovat, parametr vázat textem ISO a převést v dotazu, zápis uvést jako nastavení konzumenta a ztrátu, kterou zápis nespraví, ohlásit.**

## Rozhodnutí

**Volíme variantu 6. Atribut času dne, jehož sloupec drží zlomek jemnější než milisekunda — `time(4)` až `time(7)`, nebo čas bez uvedené přesnosti —, dostane v Hibernatu `@JdbcType(LocalTimeJdbcType.class)`. Parametr času dne váže JPQL i nativní SQL Hibernatu jako text ISO (`t.toString()`) a převádí ho v dotazu: `cast(:t as LocalTime)`, nativně `cast(?1 as time)`; dotaz s kolekcí časů dne do Hibernatu se odmítá. Zápis celé hodnoty je nastavením ovladače konzumenta (`sendTimeAsDatetime=false`), které artefakt nenese. Čas dne, který implementace vrátí na milisekundy, ať artefakt napíše cokoli — v projekci nativního dotazu bez třídy entity v obou implementacích, pod `coalesce` v EclipseLinku —, se vydá se záznamem `Loss`.**

**Proč anotace, a ne nastavení konfigurace.** Obě čtou atribut stejně (změřeno), anotace ale jde s artefaktem a platí jen pro atribut, který ji nese. Co artefakt nést může, nese (rozh. 040); konfigurace je až to, co nést nemůže.

**Proč jen nad milisekundy.** Hibernate čte milisekundy přesně, takže na sloupci do `time(3)` anotace nic nemění; podmínkou je fakt modelu, přesnost sloupce. Kde přesnost nikdo neuvedl, platí výchozí `time(7)` SQL Serveru a anotace se píše. Výstup tím roste o řádek a dva importy u atributu času dne — téhož druhu jako `@Nationalized` u národního textu, který Hibernate píše na každý řetězcový sloupec `nvarchar` (rozh. [076](076-java-wrappers-in-csharp-jvm-in-containers.md)), a atributů času dne je ve schématech katalogů i případových studií málo. U sloupce s nejvýš milisekundami zůstává výstup, jak byl.

**Proč parametr textem.** Je to týž mechanismus jako u časové konstanty (rozh. 235): hodnotu z textu ISO vykládá server a převádí ji na typ, který ji drží celou. Pásmo JVM, nastavení ovladače ani konfigurace Hibernatu do toho nevstupují. Signatura metody se nemění — parametr je dál `LocalTime` a převod na text je věcí vazby. `LocalTime.toString` píše tvar ISO (`HH:mm`, `HH:mm:ss` a zlomek o třech, šesti či devíti číslicích), který `time` čte pod každým jazykem spojení. EclipseLink váže hodnotu celou, a parametr tedy nechává, jak je.

**Kolekce časů dne** nemá na místě seznamu `IN` převod, který by stál za celý seznam, a její prvky by Hibernate vázal zkráceně. Dotaz s ní je `Failure` (`QueryParameter`).

**Zápis.** Zápis z artefaktu, který by ve výchozím nastavení ovladače uložil hodnotu celou, jsme nenašli: anotace i nastavení Hibernatu ukládají `.1233333`. Přepínač je v adrese připojení, tedy v konfiguraci konzumentského projektu, kterou artefakt nenese (rozh. 040). `subset.md` ho uvádí jako vyslovenou mez a říká, co se bez něj uloží. EclipseLink ukládá celou hodnotu v obou nastaveních.

**Ztráta, kterou zápis nespraví.** Hodnota v projekci nativního dotazu bez třídy entity nemá atribut, jehož typ by implementace použila, a přichází, jak ji ovladač ohlásí, přes `java.sql.Time`; nastavení Hibernatu na tom nic nemění. Totéž dělá EclipseLink s `coalesce` v projekci. Dotaz se vydá, řádky jsou tytéž, a záznam `Loss` jmenuje sloupec, jehož zlomek pod milisekundu zmizí — místo dosavadního ticha.

**Čtení zpět.** Parser Hibernatu čte `@JdbcType(LocalTimeJdbcType.class)` bez záznamu: říká, jak Hibernate sloupec čte, a model to o čase dne říká sám; jiný `@JdbcType` zůstává nečtený se ztrátou. Parser JPQL čte převod parametru na `LocalTime` či `time` jako ten parametr se skalárem `TimeOfDay` a sdílená čtečka T-SQL totéž pro `CAST(@t AS time)` bez přesnosti či s přesností 7; vazba `.setParameter(…, t.toString())` se čte jako dosud. Směr Hibernate → Hibernate tak vrátí, co cíl napsal.

**Fakta drží testy u háčků:** javové `TimeOfDayFractionClaimsTest` obou balíků (čtení, zápis a vazba v obou nastaveních ovladače a s nastavením Hibernatu), xUnitové `Combined/TimeOfDayFractionTest`, `Hibernate/HibernateEntityBuilderTest`, `Hibernate/HibernateEntityParserTest` a `EclipseLink/EclipseLinkEntityBuilderTest`. Upgrade, který fakt změní, selže tam.

Mimo toto rozhodnutí zůstává, co měření ukázalo navíc: EclipseLink pod voláním, které literály dotazu vypíše do textu (rozh. 113), napíše i parametr času dne escapem JDBC, který server čte jako `datetime` a s `time` neporovná. Vede ho otevřená položka.

## Důsledky

- **Změna chování.** Entita Hibernatu s časem dne nad milisekundy nese `@JdbcType(LocalTimeJdbcType.class)` a čte hodnotu celou; dotaz Hibernatu s parametrem času dne ho váže textem a porovnává celý, místo chyby či jiných řádků; dotaz Hibernatu s kolekcí časů dne se nevydá. Projekce času dne v nativním dotazu bez třídy entity a `coalesce` času dne v EclipseLinku nesou `Loss`.
- **Kód.** `JpaImplementationProfile` (`BindsTimeOfDayAtMilliseconds`, `CoalesceReadsTimeOfDayAtMilliseconds`, `NativeSqlReadsTimeOfDayAtMilliseconds`) a jejich hodnoty v obou deskriptorech; `JpaTimeOfDay`; `JpqlQueryVisitor.Parameter`; `FinalizeText` `AbstractJpaQueryBuilder`; `JpaNativeSqlQueryBuilder.Emit`; háček `AbstractJpaEntityBuilder.AppendWholeTimeOfDay` a jeho přepis v `HibernateEntityBuilder`; `HibernateAnnotationReader`; `JpqlQueryParser.ParseCast`; `SqlQueryReader.ReadCast`. `AbstractWrappers` ani model se nemění (S1).
- **Dokumentace.** `architecture.md` §5, `subset.md` 2.2, 2.4 a 2.11, `open-items.md` (položka mizí, přibývá položka o parametru pod vypsanými literály EclipseLinku).
