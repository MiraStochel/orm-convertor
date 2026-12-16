# 251 — Kontext, který použije konfigurace mimo vstup, nechává entity bez konfigurace ve vstupu mimo dotazy

Datum: 2026-12-16
Stav: platí; nahrazuje větu rozh. 132 o volání `ApplyConfiguration` a `ApplyConfigurationsFromAssembly`
Požadavky: F5, F8, F11, T3, S2
Podklad: rozhodnutí [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [132](132-ef-core-fluent-configuration-is-read-as-a-bounded-syntactic-subset.md), [222](222-a-global-query-filter-of-ef-core-is-a-fact-of-the-entity-and-a-query-over-the-entity-that-does-not-ignore-it-is-refused.md), [223](223-a-value-conversion-of-a-property-is-a-fact-of-its-map-and-a-query-that-reads-the-property-is-refused.md), [225](225-a-permanent-filter-of-an-entity-or-a-collection-is-a-fact-of-the-map-or-the-relation-and-a-query-over-it-is-refused.md), [230](230-an-entity-remembers-the-members-that-left-the-model-and-states-a-row-source-other-than-its-table-and-a-query-over-either-is-refused.md)

## Kontext

Plynulou konfiguraci EF Core čte nástroj z `OnModelCreating` kontextu a z každé třídy `IEntityTypeConfiguration<T>`, kdekoli v konverzi stojí (rozh. 132). Registrace konfigurace — `ApplyConfiguration(new X())` a `ApplyConfigurationsFromAssembly(…)` — podle téhož rozhodnutí „neříká nic": třída se čte tam, kde stojí.

To platí, jen když ve vstupu stojí. `ApplyConfigurationsFromAssembly` použije každou konfiguraci sestavení aplikace a vstup jich může nést jen část. Nález: kontext s tím voláním a jednou viditelnou konfigurací (`ShopProduct`); konfigurace `ShopCustomer` mimo vstup přejmenovala sloupec `Name` na `DisplayName`, konfigurace `Payment` zavedla diskriminátor. Nástroj vydal dotazy nad oběma entitami podle konvence, bez záznamu, a artefakt nad `ShopCustomer` sahal na sloupec, který tabulka nemá. Totéž dělá `ApplyConfiguration(new X())`, jehož třída ve vstupu není.

Je to táž rodina jako rozhodnutí 222, 223, 225 a 230: fakt, který mění řádky, stojí mimo to, co nástroj čte. Rozdíl je v tom, že tam zdroj fakt vysloví (filtr, převod, hierarchii), kdežto tady vysloví jen, že model entity *může* být doplněn jinde. Konfigurace mimo vstup může říct cokoli z plynulého API: jinou tabulku (`ToTable`), jiný sloupec (`HasColumnName`), filtr (`HasQueryFilter`), převod (`HasConversion`), diskriminátor.

## Zvažované varianty

1. **Nechat registraci bez účinku (dnešní stav).** Zamítáme: nástroj tiše předpokládá, že konfigurace mimo vstup neexistuje, ačkoli zdroj říká opak; artefakt může vrátit jiné řádky nebo sahat na sloupec, který není, a pro T3 je to falešný pozitiv bez záznamu.
2. **Jen záznam `Incompleteness` u entity a dotazy vydat.** Záznam by pravdu řekl, ale dotaz by vyšel, i když jeho řádky mohou být jiné. Pravidlo 053 se ptá, zda artefakt vrátí tytéž řádky; tady to nástroj neví a vědět nemůže, takže artefakt by sliboval, co nástroj nezaručí. Zamítáme pro dotazy; pro mapování je to správná odpověď (níž).
3. **Odmítnout každý dotaz konverze.** Zbytečně široké: entita, jejíž konfiguraci vstup nese, se čte z ní, a druhá konfigurace téže entity je v projektu výjimka, ne pravidlo.
4. **Entita, kterou žádná konfigurace ve vstupu nekonfiguruje, je pod takovou registrací entitou s modelem mimo vstup: mapování nese, co vstup říká, se záznamem `Incompleteness`, a dotaz nad ní se odmítne.**

## Rozhodnutí

**Volíme variantu 4.**

- **Kdy model entity stojí mimo vstup.** Kontext konverze volá `ApplyConfigurationsFromAssembly` a entitu nekonfiguruje ani `Entity<T>()` v kontextu, ani třída `IEntityTypeConfiguration<T>` ve vstupu; nebo volá `ApplyConfiguration(new X())`, jehož třídu `X` vstup nenese — s typovým argumentem `ApplyConfiguration<T>` jde o entitu `T` (i když má konfiguraci ve vstupu, EF Core použije obě), bez něj o každou entitu bez konfigurace ve vstupu, protože nástroj neví, kterou `X` konfiguruje.
- **Mapování** entity se přeloží z toho, co vstup říká, se záznamem `Incompleteness`, který registraci jmenuje: chybí fakt, generování pokračuje (`subset.md`, tabulka záznamů).
- **Dotaz**, který entitu čte — kdekoli, i v poddotazu a mezivýsledku —, šablona builderu odmítne (`Failure`, `Filtering`) se jménem entity a registrace, jako dotaz nad entitou s jiným zdrojem řádků (rozh. 230). Žádný krok dotazu to nezvedne.
- **Model** dostává u `EntityMap` fakt `ConfigurationOutsideTheInput` — větu zdroje, jako `RowFilter` a `RowSource`. Je to fakt o modelu entity, ne podmínka, a mezireprezentace dál nevaliduje.

Proč ne rozlišovat podle toho, co by konfigurace asi řekla: nástroj nemá z čeho soudit, a kterákoli její věta může změnit řádky nebo sloupce. Konzument, který chce dotazy přeložit, přidá konfigurační třídy do vstupu — jednotkou konverze je projekt (`use-cases.md`) a třídy čte rozhodnutí 132, kde stojí.

## Důsledky

- **Změna chování.** Zdroj EF Core s takovou registrací: mapování entity bez konfigurace ve vstupu se záznamem `Incompleteness`, dotazy nad ní `Failure`. Bez registrace mimo vstup beze změny.
- **Kód.** `EFCoreFluentConfigurationParser` (registrace, `MarkConfigured`), `EFCoreReadingContext.ConfigurationOutsideTheInput`, `EFCoreEntityParser`, `AbstractEntityBuilder.SetConfigurationOutsideTheInput`, brána `AbstractQueryBuilder.GateRowFilters`, `EntityMap.ConfigurationOutsideTheInput`. Orchestrace se nemění (S1).
- **Testy.** `EFCore/EFCoreConfigurationOutsideTheInputTest`.
- **Dokumentace.** `architecture.md` §5 a §6, `subset.md` 2.2.
