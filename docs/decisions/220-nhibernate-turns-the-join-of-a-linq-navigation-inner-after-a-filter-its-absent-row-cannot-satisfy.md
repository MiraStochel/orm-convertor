# 220 — Join navigace v LINQ NHibernatu se po filtru, který bez řádku reference nemůže platit, zužuje na vnitřní podle pravidel provideru, i pod `!=`

Datum: 2026-12-09
Stav: platí; nahrazuje větu rozh. 151, že týž text dá od obou providerů týž join, a výklad, že NHibernate join zužuje jen tam, kde to řádky nezmění
Požadavky: F10, F13, S1, S2
Podklad: rozhodnutí [026](026-home-of-shared-query-reading.md) (sdílený parser LINQ s háčky provideru), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [148](148-a-reference-in-a-linq-operand-is-an-implicit-join-whose-kind-the-provider-takes-from-the-nullability-of-the-foreign-key.md), [150](150-a-part-of-a-decision-is-replaced-by-a-new-file-and-both-statuses-say-so.md), [151](151-a-reference-in-a-linq-operand-joins-left-where-its-row-may-be-absent-under-both-providers.md), [156](156-a-linq-predicate-carries-sql-three-valued-logic-in-both-directions.md); měření 2026-12-09 proti zafixovaným verzím: provider LINQ NHibernate 5.7.0 (`NHibernate/NHibernateLinqProviderTest`, *TheProviderNarrowsAJoinUnderAFilter*) a EF Core 10.0.10 (`EFCore/EFCoreNavigationJoinProviderTest`, *AnOptionalReferenceUnderANegatedComparisonStaysLeft*); spuštění zdroje NHibernate nad daty s tímtéž výsledkem (`d.Parent.Name != "Tools"`, i s parametrem, přes dvě navigace a nad cizím klíčem navigace) při srovnání nástroje s jazykovými modely z 2026-12-08

## Kontext

Rozhodnutí 151 změřilo, že provider LINQ NHibernatu 5.7.0 píše navigaci v operandu jako levý vnější join a teprve optimalizace `WhereJoinDetector` ho zúží na vnitřní, a z měření vyvodilo, že vnitřní join stojí „jen ve filtru, který `NULL` splnit nemůže — tam vrátí tytéž řádky jako levý". Proto nechalo potomka NHibernatu odpovídat jako EF Core: levý join, smí-li řádek reference chybět, a o zúžení se nestaralo. Měřilo ale jen porovnání s hodnotou (`==`), ne `!=`.

Pod `!=` ten předpoklad neplatí. NHibernate píše `d.Parent.Name != "Tools"` jako `dept1_.Name<>? or dept1_.Name is null` — podmínka podle C#, kterou `NULL` splní (rozh. 156) — a přitom join zúží na vnitřní:

```sql
from Depts dept0_ inner join Depts dept1_ on dept0_.ParentId=dept1_.DeptId
where dept1_.Name<>? or dept1_.Name is null
```

Kořeny bez rodiče tak ze zdroje nevycházejí. Nástroj četl týž zdroj jako levý join s touž podmínkou a vracel je navíc, bez záznamu: přesně třída selhání, kterou rozhodnutí 070 zakazuje. Změřeno spuštěním zdroje nad daty ve čtyřech tvarech (s konstantou, s parametrem, přes dvě navigace, nad cizím klíčem rodiče) i čtením plánu provideru.

Měření celé třídy tvarů (*TheProviderNarrowsAJoinUnderAFilter*, víc než padesát predikátů v sondě) ukázalo, že zúžení řídí jedno pravidlo, a ne operátor: provider se pro každý `Where` a každý join zeptá, čeho může predikát nabýt, když řádek joinu chybí, v trojhodnotové logice SQL, a nemůže-li nabýt pravdy, join zúží — pro celý dotaz, tedy i pro projekci a řazení, které join sdílejí. Hodnoty přitom počítá jinak, než píše SQL:

| Výraz nad chybějícím řádkem | Hodnota podle provideru | Join |
|---|---|---|
| sloupec přes referenci; aritmetika, přetypování, znaménko, `Length` nad ním | `NULL` | — |
| jeho porovnání s čímkoli kromě literálu `null` (`==`, `!=`, `<` …, i dvou cest; `x.CompareTo(y) > 0`) | `NULL` | vnitřní |
| `== null` / `!= null` | pravda / nepravda | levý / vnitřní |
| `&&`, `\|\|`, `!` | podle SQL (`!= …` v disjunkci s jiným operandem může být pravda) | podle výsledku |
| volání metody (`Equals`, `StartsWith`, `ToUpper`, `Contains`), `??`, podmíněný operátor | cokoli | levý |

Kde provider join zúží a jeho SQL by `NULL` přesto propustilo, rozhoduje druh joinu o řádcích: `!=` s hodnotou, `==` i `!=` mezi dvěma nulovatelnými operandy, `!=` nad aritmetikou či `Length`. Jinde vrací vnitřní i levý join totéž. EF Core 10.0.10 pod `!=` levý join drží a kořen bez rodiče propustí (změřeno), takže ze zdroje EF Core je čtení podle 151 správně.

## Zvažované varianty

1. **Zdroj NHibernate s navigací pod filtrem, u něhož by se druh joinu mohl lišit, odmítnout** (`Failure` podle 070). Bezpečné, ale nástroj by odmítal dotaz, jehož význam je změřený a celý vyjádřitelný v mezireprezentaci — vnitřní join a podmínka, kterou provider píše. Odmítnutí patří tvaru, který reprezentace nenese (F10, F13), ne tvaru, jehož fakt jsme jen dosud neměřili. Zamítáme.

2. **Zúžit jen pod `!=` s hodnotou.** Opravilo by změřený případ, ale ne tytéž řádky navíc u `==` mezi dvěma cestami, u `!=` nad aritmetikou či `Length` a v konjunkci; a odpověď by závisela na operátoru, kdežto provider se řídí hodnotou celého predikátu (`!=` v disjunkci join nezužuje, `!(… == …)` ano). Druhé pravidlo vedle skutečného by se rozcházelo s providerem v každém dalším tvaru. Zamítáme.

3. **Vnitřní join pod každým filtrem zdroje NHibernate.** Mění řádky opačným směrem: `== null`, disjunkce a volání metody drží u provideru levý join a vnitřní by vypustil řádky, které zdroj vrací. Zamítáme.

4. **Napodobit pravidlo provideru, jak je změřené.** Po přečtení každého `Where` — i toho, který čtení syntetizovalo z `Count(predikát)`, `First(predikát)` či `Any(predikát)` — se pro každý implicitní join, přes který predikát čte, spočte množina hodnot predikátu při chybějícím řádku podle tabulky výš; neobsahuje-li pravdu, join se zúží na vnitřní pro celé tělo dotazu. Fakt patří provideru, takže ho nese potomek NHibernatu háčkem sdíleného parseru (026, S1); EF Core žádný join nezužuje.

## Rozhodnutí

**Volíme variantu 4. Parser LINQ NHibernatu po každém přečteném filtru zúží implicitní join navigace na vnitřní, nemůže-li predikát při chybějícím řádku joinu nabýt pravdy podle pravidel provideru NHibernate 5.7.0 — hodnota čtená přes chybějící řádek a její porovnání s čímkoli kromě literálu `null` jsou `NULL`, `== null` pravda, `!= null` nepravda, spojky podle SQL, volání metody, `??` a podmíněný operátor cokoli —, a to pro celé tělo dotazu, jako provider.** Podmínka filtru se nemění: je to ta, kterou provider píše (rozh. 156), takže dotaz `d.Parent.Name != "Tools"` vyjde jako vnitřní join s `<> 'Tools' OR … IS NULL`.

Sdílený parser dává háčku `ImplicitJoinsAFilterMakesInner` přečtený predikát a funkci, která o výrazu řekne, přes které implicitní joiny jeho cesta vede; háček vrací joiny k zúžení, základ žádné. Joiny se zužují dodatečně, protože tentýž join mohla přinést dřívější klauzule (`OrderBy` před `Where`) a provider ho zúží i tam.

Z rozhodnutí 151 přestává platit věta, že týž text nad týmž mapováním dá od obou providerů týž join, a výklad, že NHibernate join zužuje jen tam, kde by vnitřní a levý vrátily tytéž řádky. Pravidlo 151 pro druh joinu při jeho vzniku platí dál pro oba providery.

## Důsledky

- **Kód.** `LinqQueryParser`: háček `ImplicitJoinsAFilterMakesInner` volaný z `HandleWhere`, `ImplicitJoinsCrossedBy` a `MakeImplicitJoinInner` (řádek joinu přestane být volitelný pro to, co tělo čte dál); `AbstractQueryBuilder.NarrowJoinToInner` přepíše už zapsaný levý join v rozsahu. `NHibernateLinqQueryParser` háček přepisuje pravidly z `NHibernateFilterJoins`. Model, orchestrace ani buildery se nemění (S1).
- **Testy.** Fakt provideru drží `NHibernate/NHibernateLinqProviderTest` (*TheProviderNarrowsAJoinUnderAFilter*) a `EFCore/EFCoreNavigationJoinProviderTest` (*AnOptionalReferenceUnderANegatedComparisonStaysLeft*); `Combined/LinqReferencePathTest` (*NHibernateJoinsAReferenceUnderAFilterAsItsProviderDoes*) čte tytéž řetězy parserem nástroje a čeká týž join, a *EFCoreKeepsTheLeftJoinUnderANegatedComparison* rozdíl mezi providery. Změní-li povýšení NHibernatu pravidlo, selže měření.
- **Test rozhodnutí 026** „týž dotaz v obou LINQ dá tutéž mezireprezentaci" platí jen pro tvary, v nichž oba providery dávají tytéž řádky; pod `!=` přes volitelnou referenci je rozdíl měřený a správný.
- **Dokumentace.** `architecture.md` §5 (*Čtení LINQ*, tabulka konstrukcí), `subset.md` 2.6.
