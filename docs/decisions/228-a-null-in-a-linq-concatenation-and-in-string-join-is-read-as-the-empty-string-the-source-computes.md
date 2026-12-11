# 228 — NULL ve zřetězení a ve `string.Join` zdroje LINQ se čte jako prázdný řetězec, který zdroj počítá: `COALESCE(hodnota, '')` v modelu, ne záznam o rozdílu

Datum: 2026-12-10
Stav: platí; nahrazuje větu rozh. 107, že čtečka LINQ u konkatenace nad sloupcem vydá `Loss`
Požadavky: F10, F13, S1
Podklad: rozhodnutí [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [107](107-an-expression-is-the-sixth-operand-shape-and-stands-wherever-an-operand-stands.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md), [118](118-nhibernate-writes-a-linq-form-beside-its-hql.md), [156](156-a-linq-predicate-carries-sql-three-valued-logic-in-both-directions.md); měření 2026-12-10 proti EF Core 10.0.10 jeho vlastním překladem bez spojení (`EFCore/EFCoreNullConcatenationProviderTest`) a proti NHibernatu 5.7.0 jeho plánem dotazu (`NHibernate/NHibernateLinqProviderTest`, *AConcatenationIsComputedOnTheClientInTheProjectionAndByTheDatabaseInAFilter*); spuštění zdrojů nad daty při srovnání nástroje s jazykovými modely z 2026-12-08

## Kontext

C# bere `null` ve zřetězení textu jako prázdný řetězec a `string.Join` spojí prvek `null` jako prázdný; zřetězení v SQL, HQL a JPQL je nad `NULL` celé `NULL` a `STRING_AGG` prvek `NULL` vynechá. Změřeno: EF Core 10.0.10 drží význam C# — `p.First + " " + p.Last` píše jako `[First] + N' ' + COALESCE([Last], N'')`, seznam jako `COALESCE(STRING_AGG(COALESCE([Last], N''), N', '), N'')` —, a týž text s vypsaným `?? ""` dá totéž SQL. Provider NHibernatu 5.7.0 se chová dvojace: projekci dotazu spočte na klientu, tedy po způsobu C#, kdežto zřetězení ve filtru předá databázi tak, jak stojí, a tam je nad `NULL` celé `NULL`.

Model nesl holé zřetězení a holý seznam. Čtení LINQ proto zřetězení nad sloupcem a `string.Join` nad sloupcem, který smí mít `NULL`, četlo se záznamem `Loss` „reprezentace rozdíl nenese“ (rozh. 107, u seznamu podle něj) a cíle psaly holé `+` a holé `STRING_AGG`. Hodnota překladu byla jiná než hodnota zdroje: `NULL` místo jména bez příjmení, seznam kratší o prvek. `Loss` má podle katalogu podmnožiny znamenat tytéž řádky; filtr nad takovým zřetězením (`Where(c => c.First + " " + c.Last == name)`) navíc vracel i jiné řádky. Obráceným směrem — SQL do LINQ — rozdíl nese zapisovatel LINQ stráží `x == null ? null : …` (rozh. 107) a čtení tu stráž bere zpět jako holé zřetězení; u predikátů totéž oběma směry řeší rozhodnutí 156.

## Zvažované varianty

1. **Ponechat `Loss`.** Zamítáme: artefakt počítá jinou hodnotu a u filtru vrací jiné řádky, ač kompenzace je mechanická.

2. **Odmítat (`Failure`).** Řádky by se neměnily, ale odmítalo by se zřetězení jména a příjmení, jeden z nejběžnějších výrazů v projekci. Zamítáme: překlad existuje.

3. **Kompenzovat v cílech.** Model by nesl příznak „zřetězení po způsobu C#“ a každý visitor by ho hláskoval. Nový fakt modelu a šest zápisů pro význam, který slovník už vyslovit umí. Zamítáme.

4. **Vložit kompenzaci při čtení.** Stranu zřetězení, která smí být `NULL`, přečte parser LINQ jako `COALESCE(strana, '')`, prvek seznamu stejně. `COALESCE` i textový literál slovník nese, takže žádný cíl se nemění: cíle se SQL píší `COALESCE(x, '')`, HQL a JPQL `coalesce(x, '')`, zapisovatel LINQ `x ?? ""`, které EF Core přeloží na totéž SQL jako původní text.

## Rozhodnutí

**Volíme variantu 4. Čtení LINQ čte zřetězení tak, jak ho provider zdroje počítá: kde ho počítá po způsobu C#, je každá strana, která smí být `NULL`, v modelu `COALESCE(strana, '')`, a `string.Join` nad textovou hodnotou, která smí být `NULL`, seznam nad `COALESCE(hodnota, '')`. U EF Core je to všude, u NHibernatu v projekci vnějšího dotazu; ve filtru, řazení, seskupení a poddotazu NHibernatu se zřetězení čte holé, protože ho tak počítá databáze. Záznam `Loss` o rozdílu mizí, protože rozdíl mizí.**

Beze změny zůstává strana, která `NULL` nedrží: literál, sloupec, který mapování deklaruje jako nenulovatelný v řádku, jenž nemůže chybět, `COALESCE` končící takovou hodnotou a zřetězení samo, jehož strany už jsou přečtené. Co sloupec drží, říká mapování, a kde mlčí, jazykový typ: hodnotový typ vždy, referenční typ bez otazníku jen u EF Core, který ho tak konvencí čte; NHibernate bere nulovost jen z mapování, takže textová vlastnost bez `not-null` smí `NULL` držet (háček `ReferenceTypeWithoutAnnotationHoldsNoNull`). Beze změny zůstává i parametr: jeho hodnotu dodává volající (rozh. 107). Hodnota, kterou testuje obklopující stráž `x == null ? null : …`, ve větvi `else` `NULL` není a čte se holá; stráž, která pokrývá každou zbylou nulovatelnou hodnotu, se dál bere zpět jako holé zřetězení, takže překlad SQL → LINQ → SQL vrací původní text.

`+`, jehož strana je sloupec mapovaný jako text, čte parser jako zřetězení sám, i když žádná strana není literál; dřív ho na zřetězení přetypovala až brána a rozdíl nezazněl vůbec.

Sloupec, který není text a smí být `NULL`, kompenzaci nemá — prázdný řetězec není hodnotou jeho typu: zřetězení i `string.Join` nad ním se nečte (jmenovitě, podle pravidla pro nepřečtený operand).

Seznam jako celek se nekompenzuje: skupina není nikdy prázdná a jediná skupina korelovaného poddotazu nevznikne tam, kde řetěz nic nevybere, v C# stejně jako v SQL.

## Důsledky

- **Kód.** `LinqQueryParser.Concatenation` a `AsConcatenated`, `ReadListAggregate`, `ReadNullGuarded` (hodnoty testované stráží se sbírají před čtením větve `else`); háček `ConcatenatesNullAsEmpty`, který přepisuje `NHibernateLinqQueryParser`; model, brána a visitory se nemění (S1). Druhý tvar NHibernatu má nad `COALESCE` tvar LINQ, protože projekce spočtená na klientu dá touž hodnotu (rozh. 118).
- **Testy.** Fakt provideru v testu výše; čtení `Combined/LinqNullConcatenationTest`.
- **Dokumentace.** `architecture.md` §5 (*Čtení LINQ*), `subset.md` 2.8 a 2.9.
