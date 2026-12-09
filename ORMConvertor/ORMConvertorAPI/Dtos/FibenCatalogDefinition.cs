using Model;
using SampleData;

namespace ORMConvertorAPI.Dtos;

/// <summary>
/// The FIBEN query catalog of decision 149 as the page and the Java suite read it: the source
/// framework the queries are written for, the entity units over the FIBEN tables, and the 237
/// queries, each naming the entity units it reads. A query the page runs is sent to
/// <c>/convert</c> as those units plus the query as one more unit.
/// </summary>
/// <param name="SourceOrm">The framework the catalog is written for, as the number of its
/// enum - the <c>sourceOrm</c> of a request to <c>/convert</c> made from the catalog.</param>
/// <param name="DataSet">The name of the data set the catalog is written over: the benchmark
/// and the commit of its repository.</param>
/// <param name="Entities">The entity units over the FIBEN tables, one per table, named
/// after it.</param>
/// <param name="Queries">The queries of the benchmark, in its order.</param>
public record FibenCatalogDefinition(
    ORMEnum SourceOrm,
    string DataSet,
    List<ConversionSource> Entities,
    List<FibenQueryDefinition> Queries
);

/// <summary>
/// One query of the benchmark: its number, Kim's type and how much of it the tool translates
/// as numbers of their enums, the questions it answers - the benchmark's own first -, the
/// tables it reads (which are the names of its entity units without the extension), the
/// columns it projects, whether it orders its rows and the ordering key the Java suite's run
/// compares rows by (decision 170: the columns the ordering falls on, in its order), its text
/// in T-SQL, the benchmark's text in the Db2 dialect, and the note of its status.
/// </summary>
/// <param name="Key">The identifier of the query in the catalog.</param>
/// <param name="Number">The number of the query in the benchmark.</param>
/// <param name="Nesting">Where the query stands in Kim's taxonomy of nested queries, as the
/// benchmark classifies it.</param>
/// <param name="Questions">The natural-language questions the query answers: the
/// benchmark's own first, its paraphrases after it.</param>
/// <param name="Tables">The tables the query reads - the names of its entity units without
/// the extension.</param>
/// <param name="Columns">The columns the query projects, in their order.</param>
/// <param name="Ordered">Whether the query orders its rows: true where <c>orderingKey</c>
/// is not empty.</param>
/// <param name="OrderingKey">The columns the ordering falls on, in its order; the rows of
/// one key value are compared as a set. Empty for a query without an ordering.</param>
/// <param name="Sql">The text of the query in T-SQL, written for Dapper.</param>
/// <param name="BenchmarkSql">The benchmark's own text, in the Db2 dialect the T-SQL text
/// was converted from.</param>
/// <param name="Translation">How much of the query the tool translates.</param>
/// <param name="Note">What the value of <c>translation</c> means for this query.</param>
public record FibenQueryDefinition(
    string Key,
    int Number,
    FibenNesting Nesting,
    List<string> Questions,
    List<string> Tables,
    List<string> Columns,
    bool Ordered,
    List<string> OrderingKey,
    string Sql,
    string BenchmarkSql,
    FibenTranslation Translation,
    string Note
);
