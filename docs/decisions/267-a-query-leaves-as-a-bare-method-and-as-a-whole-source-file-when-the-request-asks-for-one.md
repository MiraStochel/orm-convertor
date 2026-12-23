# 267 — Dotaz odchází jako holá metoda, a požádá-li o to volající, jako celý zdrojový soubor: jmenný prostor entit, importy a typ kolem metody

Datum: 2026-12-22
Stav: platí
Požadavky: F2, F8, F11, F14, S1, S2, S7
Podklad: rozhodnutí [022](022-native-query-syntax-in-builders.md), [028](028-assembly-name-is-not-ours-to-invent.md), [040](040-boundary-of-the-handed-over-artifact.md), [111](111-a-unit-is-a-whole-source-file-that-declares-only-its-language.md) a [258](258-a-generated-query-takes-the-name-of-the-method-it-is-handed-over-in-and-a-bare-query-unit-the-name-of-its-file.md)

## Kontext

Entita odchází jako celý soubor: jmenný prostor, importy, třída. Dotaz odchází jako metoda, kterou konzument vloží do své třídy (rozhodnutí 022). Pro člověka, který překládá do hotového projektu, je to správně. Kdo výstup ukládá do souborů a překládá strojově, musí kolem metody dopsat pokaždé totéž: `package`, importy a třídu. Není to práce, která by něco rozhodovala, a jazyk bez ní metodu nepřeloží vůbec. V srovnání s jazykovými modely, které soubory vydávají celé, vypadá výstup nástroje jako nepřeložitelný, ačkoli mu chybí jen obal.

Rozhodnutí 040 říká, co obal nést smí: jen to, co se nezmění, když týž kód přeloží jiný projekt.

## Zvažované varianty

1. **Zůstat u holé metody.** Každý strojový konzument si obal píše sám, každý jinak. Zamítáme.
2. **Vydávat celé soubory vždy.** Metoda je dnes tvrzené rozhraní: konzument ji vkládá do své třídy a ukázky i nahrané zdroje s ní počítají. Změna by ho rozbila bez náhrady. Zamítáme.
3. **Vydávat projekt** (`.csproj`, `pom.xml`, konfiguraci). To rozhodnutí 040 zamítlo a důvody platí dál. Zamítáme.
4. **Nepovinný údaj požadavku, výchozí stav beze změny.**

## Rozhodnutí

**Volíme variantu 4.** Požadavek nese `wholeFiles`, výchozí `false`. S hodnotou `true` má artefakt metody dotazu (`CSharpQuery`, `CSharpLinqQuery`, `JavaQuery`) kolem sebe:

| Část | Odkud | Kritérium rozh. 040 |
|---|---|---|
| jmenný prostor, balíček | entity převodu; nemají-li ho, soubor ho nemá také | fakt zdroje |
| importy | typy, které metoda jmenuje: knihovna jazyka a API cílového frameworku | plynou z textu metody, ne z projektu; typ knihovny, jehož jméno nese entita, se neimportuje, protože by ji zakryl |
| typ | `<Metoda>Query`, druhá podoba dotazu NHibernatu `<Metoda>LinqQuery`; v MyBatisu rozhraní, které jmenuje `namespace` mapperu | jméno našeho artefaktu, jako jméno metody |

Jméno typu si nástroj dává stejně, jako si dává jméno metody a jmenný prostor mapperu: z téhož jména dotazu, při každém překladu stejně (S2). Obsadila-li ho entita, dostane pořadové číslo jako metoda (`FindAllQuery02`). V MyBatisu volba není žádná — rozhraní váže k dokumentu jeho `namespace`. Text metody se nemění ani o mezeru, protože okraj textového bloku je součást jeho hodnoty.

Text dotazu (`SqlQuery`, `HqlQuery`, `JpqlQuery`) a dokument mapperu jsou celé už dnes a zůstávají. Fakta projektu — sestavení, připojení, verze, registrace — soubor nenese o nic víc než metoda.

## Důsledky

- **Rozhraní.** `POST /convert` má nepovinné `wholeFiles`; bez něj je odpověď bajt po bajtu stejná jako dřív.
- **Kód.** `AbstractQueryBuilder.AsFile` (háček `FileUsings`), přepsaný vrstvou JPA a MyBatisem; pravopis souboru v `AbstractWrappers/QueryFile`. Orchestrace ho volá na hotový artefakt, takže záznamy ani překlad na volbě nezávisí.
- **Testy.** `Combined/WholeFileTest` překládá soubory všech kategorií dotazů ve všech směrech do cílů .NET proti připnutým balíčkům bez dalšího obalu, javový `shapes/QueryCategoryTest` totéž pro javové cíle.
- **Dokumentace.** `architecture.md` (§5 a §6), `ORMConvertor/README.md` (rozhraní), `openapi.json`.
