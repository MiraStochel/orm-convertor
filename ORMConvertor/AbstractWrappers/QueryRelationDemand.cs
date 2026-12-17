using Model.AbstractRepresentation;

namespace AbstractWrappers;

/// <summary>
/// One relation a query joins or correlates along and whose foreign key columns neither the
/// relation nor its counterpart carries (decision 262): the parser derives the condition of
/// such a join from the column pairs (decision 101), so without them it refuses or drops
/// what the path reads. The parser that met the relation records it on its builder while it
/// reads, and the orchestration hands the demands of all queries to the catalog component,
/// which supplies the pairs where the target writes the join condition itself and its
/// mapping carries no foreign key - Dapper and MyBatis -, and the query is read again.
///
/// Data, not a call, like <see cref="QueryTableDemand"/> (decision 105): nothing in a parser
/// or a builder touches a database.
/// </summary>
/// <param name="Owner">The entity the path starts from.</param>
/// <param name="Relation">The relation of <paramref name="Owner"/> the path navigates.</param>
/// <param name="Target">The entity the relation leads to.</param>
public sealed record QueryRelationDemand(EntityMap Owner, Relation Relation, EntityMap Target);
