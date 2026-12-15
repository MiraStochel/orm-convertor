using AbstractWrappers.Descriptors;
using Model;

namespace DapperWrappers;

/// <summary>
/// Dapper executes SQL and materializes results; it carries no mapping metadata of its
/// own. Every category is therefore inexpressible and the demand it places on database
/// metadata is empty — as a target. As a source it is the opposite case: nothing arrives
/// from the input, so everything has to come from elsewhere (F6).
/// </summary>
public static class DapperDescriptor
{
    public static TargetFrameworkDescriptor Instance { get; } = new()
    {
        Framework = ORMEnum.Dapper,
        Ecosystem = Ecosystem.DotNet,

        // Pinned by decision 013; the canonical table is in docs/architecture.md and a
        // test binds this value to the package the verification level loads.
        Version = "2.1.79",

        // The database system these artifacts are written for (decision 086); the
        // only dialect this version targets, declared rather than assumed.
        Dialect = DatabaseDialect.SqlServer2022,

        // Dapper imposes nothing on the generated class. An empty list is a statement,
        // not an omission.
        EnforcedMembers = [],

        Support = new Dictionary<MappingFactCategory, FactSupport>
        {
            [MappingFactCategory.TableName] = FactSupport.NotExpressible,
            [MappingFactCategory.SchemaName] = FactSupport.NotExpressible,
            [MappingFactCategory.ColumnName] = FactSupport.NotExpressible,
            [MappingFactCategory.DatabaseType] = FactSupport.NotExpressible,
            [MappingFactCategory.Length] = FactSupport.NotExpressible,
            [MappingFactCategory.PrecisionAndScale] = FactSupport.NotExpressible,

            // The generated class does carry C# nullability, but that comes from the
            // language type of the property, not from the nullability of the column.
            // The mapping fact itself has nowhere to go.
            [MappingFactCategory.Nullability] = FactSupport.NotExpressible,

            [MappingFactCategory.PrimaryKey] = FactSupport.NotExpressible,
            [MappingFactCategory.PrimaryKeyStrategy] = FactSupport.NotExpressible,
            [MappingFactCategory.ForeignKeyColumns] = FactSupport.NotExpressible,

            // Optimistic concurrency in Dapper is a hand-written WHERE clause, not
            // mapping metadata; the record this produces is a statement about Dapper,
            // not about the tool (decision 030).
            [MappingFactCategory.VersionColumn] = FactSupport.NotExpressible,

            // A POCO carries no schema constraints at all, so a unique constraint of the
            // source is a record about Dapper rather than about the tool (decision 055).
            [MappingFactCategory.UniqueConstraint] = FactSupport.NotExpressible,

            // The class keeps the property like any other; that it has no column behind it
            // is decided by the SQL of each query, not by anything the POCO can state
            // (decision 072).
            [MappingFactCategory.TransientProperty] = FactSupport.NotExpressible,
        },

        // SQL expresses every query category, so as a query target Dapper is the opposite of
        // what it is as a mapping target: nothing is beyond it.
        QuerySupport = new Dictionary<QueryFeature, FactSupport>
        {
            [QueryFeature.Projection] = FactSupport.Expressible,
            [QueryFeature.Filtering] = FactSupport.Expressible,
            [QueryFeature.Join] = FactSupport.Expressible,
            [QueryFeature.JoinKind] = FactSupport.Expressible,
            [QueryFeature.Aggregation] = FactSupport.Expressible,
            [QueryFeature.Grouping] = FactSupport.Expressible,
            [QueryFeature.PostAggregationFiltering] = FactSupport.Expressible,
            [QueryFeature.Ordering] = FactSupport.Expressible,
            [QueryFeature.Pagination] = FactSupport.Expressible,
            [QueryFeature.Subquery] = FactSupport.Expressible,
            [QueryFeature.SetOperation] = FactSupport.Expressible,
            [QueryFeature.QueryParameter] = FactSupport.Expressible,
            [QueryFeature.Expression] = FactSupport.Expressible,

            // WITH before the statement (decision 112), recursive with OPTION (MAXRECURSION)
            // at the end of it (decision 113).
            [QueryFeature.IntermediateResult] = FactSupport.Expressible,
            [QueryFeature.Recursion] = FactSupport.Expressible,

            // GROUP BY over an expression, the ranking functions over a window and
            // STRING_AGG (decision 113).
            [QueryFeature.ComputedGrouping] = FactSupport.Expressible,
            [QueryFeature.WindowFunction] = FactSupport.Expressible,
            [QueryFeature.ListAggregation] = FactSupport.Expressible,
        },

        // T-SQL spells every function of the expression vocabulary (decision 107); since
        // decision 113 that is the measure of the vocabulary itself.

        Functions = QueryFunctionVocabulary.All,
        Constants = ConstantVocabulary.All,

        // The query language is the native SQL of the dialect, so there is nothing to fall
        // back from (decision 113): a construct the writer does not take is a refusal.
        NativeSqlApi = null,
        SlicesWithTies = true,
    };
}