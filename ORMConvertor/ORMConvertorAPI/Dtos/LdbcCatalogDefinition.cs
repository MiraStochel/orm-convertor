using Model;
using SampleData;

namespace ORMConvertorAPI.Dtos;

/// <summary>
/// The LDBC query catalog of decision 110 as the page reads it: the source framework the
/// queries are written for, the entity units over the LDBC tables, and the 41 read queries.
/// A query the page runs is sent to <c>/convert</c> as the entity units plus the query as one
/// more unit, so the page states no unit of its own.
/// </summary>
/// <param name="SourceOrm">The framework the catalog is written for, as the number of its
/// enum - the <c>sourceOrm</c> of a request to <c>/convert</c> made from the catalog.</param>
/// <param name="Entities">The entity units over the LDBC tables, sent with every query.</param>
/// <param name="Queries">The read queries of the specification, in its order.</param>
public record LdbcCatalogDefinition(
    ORMEnum SourceOrm,
    List<ConversionSource> Entities,
    List<LdbcQueryDefinition> Queries
);

/// <summary>
/// One read query of the specification: its workload and number, the title the specification
/// gives it, how much of it the tool translates and the note saying what that means, the T-SQL
/// text when there is one, the parameters with example values over scale factor 1, the
/// targets that refuse it although the others translate it, the targets that write it in
/// the native SQL of their dialect because their query language does not speak it
/// (decision 113), and for a query of the Interactive workload its binding to the validation
/// set that judges it (decision 117) - which the Java suite reads from here, as it takes
/// everything else from a running instance (decision 078).
/// </summary>
/// <param name="Key">The identifier of the query in the catalog.</param>
/// <param name="Workload">The workload of the specification the query belongs to.</param>
/// <param name="Number">The number of the query within its workload.</param>
/// <param name="Title">The title the specification gives the query.</param>
/// <param name="Translation">How much of the query the tool translates.</param>
/// <param name="Note">What the value of <c>translation</c> means for this query: what the
/// text leaves out, or why there is none.</param>
/// <param name="Sql">The text of the query in T-SQL, written for Dapper; null where no
/// single SELECT states the query.</param>
/// <param name="Parameters">The parameters of the text with example values that return rows
/// over scale factor 1.</param>
/// <param name="RefusedBy">The targets that refuse the query although the others translate
/// it, each with the reason.</param>
/// <param name="FallbackBy">The targets whose query language does not express the query and
/// which write it in the native SQL of their dialect instead, each with the reason.</param>
/// <param name="Validation">The binding of the query to the validation set of LDBC
/// Interactive v1; null for a query the set does not cover.</param>
public record LdbcQueryDefinition(
    string Key,
    LdbcWorkload Workload,
    int Number,
    string Title,
    LdbcTranslation Translation,
    string Note,
    string? Sql,
    List<LdbcParameterDefinition> Parameters,
    List<LdbcRefusalDefinition> RefusedBy,
    List<LdbcRefusalDefinition> FallbackBy,
    LdbcValidationDefinition? Validation
);

/// <summary>A parameter: name without the @, SQL Server type, example value; a list's values are comma-separated.</summary>
/// <param name="Name">The name of the parameter, without the @.</param>
/// <param name="SqlType">The SQL Server type of the value.</param>
/// <param name="Example">An example value that returns rows over scale factor 1; the values
/// of a list separated by commas.</param>
/// <param name="IsList">Whether the parameter is a list of values rather than one.</param>
public record LdbcParameterDefinition(string Name, string SqlType, string Example, bool IsList);

/// <summary>A target that refuses the query or falls back from it, and why, in the page's words.</summary>
/// <param name="Target">The target framework, as the number of its enum.</param>
/// <param name="Reason">Why the target refuses the query or writes it in native SQL.</param>
public record LdbcRefusalDefinition(ORMEnum Target, string Reason);

/// <summary>
/// The binding of a query to the validation set of LDBC Interactive v1 (decision 117): the
/// driver's operation, the parameters of the text made from its fields, the columns of the text
/// in the order it projects them with the fields of the expected result, whether the rows are
/// compared in an order at all, and the ordering key they are compared by (decision 170): the
/// columns whose order the canonical form keeps, the rows of one key value compared as a set.
/// </summary>
/// <param name="Operation">The operation of the LDBC driver the query answers.</param>
/// <param name="Arguments">The parameters of the text, each made from a field of the
/// operation.</param>
/// <param name="Fields">The columns of the text in the order it projects them, each with the
/// field of the expected result it is compared with.</param>
/// <param name="Ordered">Whether the rows are compared in an order: true where
/// <c>orderingKey</c> is not empty.</param>
/// <param name="OrderingKey">The columns the ordering falls on, in its order; the rows of
/// one key value are compared as a set. Empty for a text without an ordering.</param>
public record LdbcValidationDefinition(
    string Operation,
    List<LdbcArgumentDefinition> Arguments,
    List<LdbcResultFieldDefinition> Fields,
    bool Ordered,
    List<string> OrderingKey
);

/// <summary>A parameter of the text and the field of the operation it is made from; the derivation as the number of its enum.</summary>
/// <param name="Parameter">The name of the parameter of the text, without the @.</param>
/// <param name="Field">The field of the driver's operation the value is made from.</param>
/// <param name="Derivation">How the value is made from the field.</param>
/// <param name="Operand">The second field a derivation reads - the number of days a window
/// lasts; null where the derivation takes none.</param>
public record LdbcArgumentDefinition(string Parameter, string Field, LdbcDerivation Derivation, string? Operand);

/// <summary>A column of the text and the field of the result it answers to; the kind as the number of its enum.</summary>
/// <param name="Column">The column of the text.</param>
/// <param name="Field">The field of the driver's expected result the column is compared
/// with.</param>
/// <param name="Kind">How the field is put into the form the column is compared in.</param>
/// <param name="Separator">The separator a list is joined with; null for a value that is not
/// a list.</param>
/// <param name="Elements">The fields of an element that is itself an object, in the order
/// the text writes them; null for an element that is a plain value.</param>
/// <param name="ElementSeparator">The separator the fields of such an element are joined
/// with; null where <c>elements</c> is.</param>
public record LdbcResultFieldDefinition(
    string Column,
    string Field,
    LdbcValueKind Kind,
    string? Separator,
    List<string>? Elements,
    string? ElementSeparator);
