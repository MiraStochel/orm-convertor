using Model;

namespace ORMConvertorAPI.Dtos;

/// <summary>
/// One conversion: the direction and the input units. Everything else a conversion depends
/// on - the catalog connection, the parse limits - is a fact of the instance and is not
/// taken from the request (decisions 030 and 092).
/// </summary>
/// <param name="SourceOrm">The framework the input is written for, as the number of its
/// enum.</param>
/// <param name="TargetOrm">The framework the artifacts are generated for, as the number of
/// its enum. It may equal the source.</param>
/// <param name="Sources">The input units: each one file in one language, with its content
/// type, its content and optionally the name the records refer to it by. Which units a
/// source framework reads is the answer of <c>/required-content</c>. A unit with blank
/// content is left out (decision 081); a unit that is <c>null</c> refuses the request.</param>
/// <param name="DeclaredSourceDialect">
/// The dialect the source declares for its literal SQL, optional (decision 088). Omitted -
/// the ordinary case - the source states nothing and its SQL is read as it always was;
/// <c>AnotherSystem</c> stops that reading, so a query is not emitted and a literal column
/// type is not read. It is stated once per conversion, beside the source framework: a
/// dialect is a property of the database the source project speaks to, not of one file, so
/// a mixed input is two requests rather than one with per-unit labels.
/// </param>
internal record ConvertRequest(
    ORMEnum SourceOrm,
    ORMEnum TargetOrm,
    List<ConversionSource> Sources,
    SourceSqlDialect? DeclaredSourceDialect = null
);
