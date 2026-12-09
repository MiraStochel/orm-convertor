using Model;
using SampleData;

namespace ORMConvertorAPI.Dtos;

/// <summary>
/// The SEDE query catalog of decision 208 as the page and the Java suite read it: the source
/// framework the queries are written for, the entity units over the SEDE tables, and the
/// queries, each naming the entity units it reads. A query the page runs is sent to
/// <c>/convert</c> as those units plus the query as one more unit.
/// </summary>
/// <param name="SourceOrm">The framework the catalog is written for, as the number of its
/// enum - the <c>sourceOrm</c> of a request to <c>/convert</c> made from the catalog.</param>
/// <param name="DataSet">The name of the data set the catalog is written over: the site of
/// the data dump and its date.</param>
/// <param name="Entities">The entity units over the SEDE tables, one per table, named
/// after it.</param>
/// <param name="Queries">The human-reviewed queries of the set.</param>
public record SedeCatalogDefinition(
    ORMEnum SourceOrm,
    string DataSet,
    List<ConversionSource> Entities,
    List<SedeQueryDefinition> Queries
);

/// <summary>
/// One query of the set: its number in SEDE, the part of the set and how much of it the tool
/// translates as numbers of their enums, the title and the description its author wrote, the
/// day it was created, the version of CC BY-SA its author's content stands under and its
/// address in the Data Explorer, its parameters with the values the run binds, the tables it reads (which are the names of its
/// entity units without the extension), the columns of its result, whether it orders its rows
/// and the ordering key the Java suite's run compares rows by (decision 170), its text in
/// T-SQL with the placeholders as parameters, the author's text with the placeholders of SEDE,
/// and the note of its status.
/// </summary>
/// <param name="Key">The identifier of the query in the catalog.</param>
/// <param name="QuerySetId">The number of the query in the Stack Exchange Data Explorer.</param>
/// <param name="Set">The part of the SEDE set the query is from.</param>
/// <param name="Title">The title its author gave the query.</param>
/// <param name="Description">The description its author wrote; empty where there is none.</param>
/// <param name="Created">The day the query was created.</param>
/// <param name="Licence">The version of CC BY-SA the author's content stands under by that
/// day.</param>
/// <param name="Source">The address of the query in the Data Explorer.</param>
/// <param name="Parameters">The parameters of the text with the values a run binds.</param>
/// <param name="Tables">The tables the query reads - the names of its entity units without
/// the extension.</param>
/// <param name="Columns">The columns of the result, in their order.</param>
/// <param name="Ordered">Whether the query orders its rows: true where <c>orderingKey</c>
/// is not empty.</param>
/// <param name="OrderingKey">The columns the ordering falls on, in its order; the rows of
/// one key value are compared as a set. Empty for a query without an ordering.</param>
/// <param name="Sql">The text of the query in T-SQL, written for Dapper, with the
/// placeholders of SEDE turned into parameters.</param>
/// <param name="SedeSql">The author's text, with the placeholders of SEDE.</param>
/// <param name="Translation">How much of the query the tool translates.</param>
/// <param name="Note">What the value of <c>translation</c> means for this query.</param>
public record SedeQueryDefinition(
    string Key,
    int QuerySetId,
    SedeSet Set,
    string Title,
    string Description,
    DateOnly Created,
    string Licence,
    string Source,
    List<SedeParameterDefinition> Parameters,
    List<string> Tables,
    List<string> Columns,
    bool Ordered,
    List<string> OrderingKey,
    string Sql,
    string SedeSql,
    SedeTranslation Translation,
    string Note
);

/// <summary>A parameter of a SEDE query: name without the @, SQL Server type, the value a run binds.</summary>
/// <param name="Name">The name of the parameter, without the @.</param>
/// <param name="SqlType">The SQL Server type of the value.</param>
/// <param name="Value">The value a run binds: the author's default where the placeholder
/// had one, otherwise one chosen over the data.</param>
public record SedeParameterDefinition(string Name, string SqlType, string Value);
