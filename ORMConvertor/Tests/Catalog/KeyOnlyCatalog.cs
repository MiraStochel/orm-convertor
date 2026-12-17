using DatabaseCatalog;
using Model.AbstractRepresentation.Enums;

namespace Tests.Catalog;

/// <summary>
/// A catalog that states the primary key of each table and nothing else - every key column a
/// whole number. It is what a target that requires a key (NHibernate, Hibernate, EclipseLink)
/// needs of a source that states none (Dapper, MyBatis) to generate the entity at all, and
/// with it a query over the entity in the target's own language rather than in native SQL
/// (decision 259); a test of the query branch converts through it without a database.
/// </summary>
internal static class KeyOnlyCatalog
{
    /// <param name="tables">Each table as schema, name and its key columns in key order.</param>
    public static FakeCatalogReader Of(params (string Schema, string Name, string[] Key)[] tables)
        => new([.. tables.Select(table => new TableImage
        {
            Schema = table.Schema,
            Name = table.Name,
            Columns = [.. table.Key.Select(column => new ColumnImage { Name = column, Type = DatabaseType.Integer, IsNullable = false, IsIdentity = false })],
            PrimaryKeyColumns = table.Key,
            ForeignKeys = [],
        })]);
}
