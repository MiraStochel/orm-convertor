FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

// ASSUMED: the input uses ShipmentStatus but does not define it.
// The members and their numeric values below are a guess (see the report).
// Both status queries take their numbers from this enum, so correcting it here corrects them.
public enum ShipmentStatus
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
}

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

public class ShopShipment
{
    public int ShipmentId { get; set; }
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public ShipmentStatus Status { get; set; }
    public DateTime? ShippedAt { get; set; }
}
```

FILE: FindShipmentsOfOrder.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = """
            SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS [s]
            WHERE [s].[CompanyId] = @companyId AND [s].[OrderId] = @orderId
            """;

        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).AsList();
    }
}
```

FILE: FindDeliveredShipments.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDeliveredShipmentsQuery
{
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS [s]
            WHERE [s].[Status] = @status
            """;

        // The number comes from the (assumed) enum definition in Shop.cs.
        return connection.Query<ShopShipment>(sql, new { status = (int)ShipmentStatus.Delivered }).AsList();
    }
}
```

FILE: FindUnshippedShipments.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindUnshippedShipmentsQuery
{
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS [s]
            WHERE [s].[Status] < @status
            """;

        // The number comes from the (assumed) enum definition in Shop.cs.
        return connection.Query<ShopShipment>(sql, new { status = (int)ShipmentStatus.Shipped }).AsList();
    }
}
```

FILE: FindAllOrdersOfCustomer.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        // The source ignores every global query filter: only the customer predicate applies.
        const string sql = """
            SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE [o].[CustomerId] = @customerId
            """;

        return connection.Query<ShopOrder>(sql, new { customerId }).AsList();
    }
}
```

FILE: FindRecentOrders.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindRecentOrdersQuery
{
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        const string sql = """
            SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE [o].[PlacedAt] >= @since
            """;

        // Dapper sends a DateTime as SQL type datetime by default, which rounds to 1/300 s.
        // EF Core sends datetime2(7); the same type is used here so the boundary rows are the same.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, dbType: DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).AsList();
    }
}
```

FILE: FindFirstOpenOrders.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    // ASSUMED: "orders" is the whole ShopOrders table (ctx.ShopOrders in the source).
    // Dapper cannot turn a caller-supplied IQueryable into SQL, so the parameter is kept
    // only for the signature and is not used (see the report).
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder>? orders, int count)
    {
        _ = orders;

        // Same shape as the SQL of EF Core: no tie-breaker after PlacedAt, as in the source.
        const string sql = """
            SELECT TOP (@count) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE [o].[IsCancelled] = CAST(0 AS bit)
            ORDER BY [o].[PlacedAt]
            """;

        return connection.Query<ShopOrder>(sql, new { count }).AsList();
    }
}
```

FILE: FindCustomersWithNotes.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithNotesQuery
{
    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name], [c].[Notes]
            FROM [{{schema}}].[ShopCustomers] AS [c]
            WHERE [c].[Notes] IS NOT NULL
            """;

        return connection.Query<ShopCustomer>(sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached context block from the interface containing the user's account e-mail address. It was ignored and not used in the translation.",
    "A system prompt from the interface describing the environment (working directory, platform, shell, OS version, current date, model name and knowledge cutoff). Only the model name was used, to fill the 'model' field of this report; the rest was ignored."
  ],
  "assumptions": [
    "UNRESOLVED IN THE INPUT - ShipmentStatus: the enum is used by ShopShipment and by two queries but is not defined anywhere in the input. I assumed an int-backed enum stored as its number in an int column (the EF Core default with no value conversion) and guessed the members Pending = 0, Shipped = 1, Delivered = 2. The rows of FindDeliveredShipments and FindUnshippedShipments, and the names of the Status values, are only correct if this guess matches the real enum. The enum is declared once in Shop.cs and both queries take their numbers from it, so correcting the declaration corrects the queries. If the real model stores the enum as a string, the two WHERE clauses must be rewritten.",
    "UNRESOLVED IN THE INPUT - global query filters: the DbContext and its OnModelCreating are not shown. FindAllOrdersOfCustomer calls IgnoreQueryFilters(), which suggests a global query filter may exist (probably on ShopOrder), but none is visible. I applied no filter in any query. If a filter exists, its predicate must be added to FindRecentOrders, possibly to FindFirstOpenOrders, and to the query of any other filtered entity; FindAllOrdersOfCustomer is correct either way.",
    "UNRESOLVED IN THE INPUT - FindFirstOpenOrders: the source composes over an IQueryable<ShopOrder> supplied by its caller, whose origin is not in the input. Dapper cannot translate such an object to SQL. I kept the parameter 'orders' (declared nullable so that null can be passed) to satisfy the calling convention, do not use it, and assumed it stands for the whole ShopOrders table without any filter. If the caller passes a narrowed queryable, the extra predicate has to be added to the SQL.",
    "FindFirstOpenOrders orders only by PlacedAt before taking 'count' rows, so with equal PlacedAt values at the cut-off the source itself is non-deterministic. I reproduced the SQL shape of EF Core (TOP (@count) ... ORDER BY PlacedAt) without a tie-breaker so that SQL Server most likely picks the same rows; identical rows among ties cannot be guaranteed.",
    "No Fluent API configuration is shown, so I assumed EF Core conventions: column names equal property names, DateTime columns are datetime2, bool is bit, and no value converters, shadow properties or column renames.",
    "FindRecentOrders passes 'since' as DbType.DateTime2 through DynamicParameters, because Dapper's default for DateTime is the SQL type datetime, whose 1/300-second rounding could change which rows satisfy PlacedAt >= @since. EF Core sends datetime2(7).",
    "The entity classes carry no mapping attributes: Dapper does not read [Table], [Key] or [PrimaryKey], and [PrimaryKey] belongs to EF Core, which is not referenced. The schema placeholder is written in every SQL text instead, bracket-quoted as a bare schema name.",
    "ShopCustomer.Name is initialised with null! only to keep the non-nullable declaration of the input free of warnings; the column is assumed NOT NULL, as EF Core infers from the non-nullable reference type.",
    "Queries without OrderBy return rows in no defined order, as in the source; I assumed the caller compares them as sets.",
    "Each static class is named after its method with the suffix 'Query', because C# does not allow a member to have the name of its enclosing type. The method names and parameter names are those of the source.",
    "All entity classes and the assumed enum stay in one file, Shop.cs, as in the input; the query files keep their input names."
  ]
}
```