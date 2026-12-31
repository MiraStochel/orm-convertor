FILE: Shop.cs | CSharpEntity

```csharp
namespace Shop;

// Maps to {{schema}}.Customers (CustomerId, Name, City).
public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    // CLR-only computed member of the input; it is not a column and is
    // reproduced in SQL by FindCustomerLabels.
    public string Label => Name + " (" + City + ")";
}

// Owned by Order; mapped into {{schema}}.Orders as ShipTo_Street, ShipTo_City.
public class Address
{
    public string? Street { get; set; }

    public string? City { get; set; }
}

// Maps to {{schema}}.Orders (OrderId, Total, BuyerId, PayerId,
// ShipTo_Street, ShipTo_City).
public class Order
{
    public int OrderId { get; set; }

    public decimal Total { get; set; }

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = null!;
}
```

FILE: FindOrderBuyers.query.cs | CSharpQuery

```csharp
using System.Data;

using Dapper;

namespace Shop;

// Row of the projection new { o.OrderId, BuyerName = o.Buyer!.Name }.
public sealed class FindOrderBuyersRow
{
    public int OrderId { get; set; }

    public string? BuyerName { get; set; }
}

public static class FindOrderBuyersQuery
{
    public static List<FindOrderBuyersRow> FindOrderBuyers(IDbConnection connection)
    {
        const string sql = """
            SELECT [o].[OrderId] AS [OrderId],
                   [b].[Name] AS [BuyerName]
            FROM {{schema}}.[Orders] AS [o]
            LEFT JOIN {{schema}}.[Customers] AS [b]
                ON [o].[BuyerId] = [b].[CustomerId]
            """;

        return connection.Query<FindOrderBuyersRow>(sql).ToList();
    }
}
```

FILE: FindOrdersPaidBy.query.cs | CSharpQuery

```csharp
using System.Data;

using Dapper;

namespace Shop;

// Row of the projection new { o.OrderId, o.Total }.
public sealed class FindOrdersPaidByRow
{
    public int OrderId { get; set; }

    public decimal Total { get; set; }
}

public static class FindOrdersPaidByQuery
{
    public static List<FindOrdersPaidByRow> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT [o].[OrderId] AS [OrderId],
                   [o].[Total] AS [Total]
            FROM {{schema}}.[Orders] AS [o]
            INNER JOIN {{schema}}.[Customers] AS [p]
                ON [o].[PayerId] = [p].[CustomerId]
            WHERE [p].[Name] = @name
            """;

        return connection.Query<FindOrdersPaidByRow>(sql, new { name = name }).ToList();
    }
}
```

FILE: FindOrdersShippedTo.query.cs | CSharpQuery

```csharp
using System.Data;

using Dapper;

namespace Shop;

// Row of the projection new { o.OrderId, o.ShipTo.Street }.
public sealed class FindOrdersShippedToRow
{
    public int OrderId { get; set; }

    public string? Street { get; set; }
}

public static class FindOrdersShippedToQuery
{
    public static List<FindOrdersShippedToRow> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        const string sql = """
            SELECT [o].[OrderId] AS [OrderId],
                   [o].[ShipTo_Street] AS [Street]
            FROM {{schema}}.[Orders] AS [o]
            WHERE [o].[ShipTo_City] = @city
            """;

        return connection.Query<FindOrdersShippedToRow>(sql, new { city = city }).ToList();
    }
}
```

FILE: FindCustomerLabels.query.cs | CSharpQuery

```csharp
using System.Data;

using Dapper;

namespace Shop;

// Row of the projection new { c.CustomerId, c.Label }.
public sealed class FindCustomerLabelsRow
{
    public int CustomerId { get; set; }

    public string? Label { get; set; }
}

public static class FindCustomerLabelsQuery
{
    public static List<FindCustomerLabelsRow> FindCustomerLabels(IDbConnection connection)
    {
        const string sql = """
            SELECT [c].[CustomerId] AS [CustomerId],
                   [c].[Name] + N' (' + [c].[City] + N')' AS [Label]
            FROM {{schema}}.[Customers] AS [c]
            """;

        return connection.Query<FindCustomerLabelsRow>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic Claude model family, reached through this chat interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no Dapper counterpart: the query methods take the open IDbConnection instead of a DbContext, so no file was produced for it.",
    "Table names come from the DbSet names: {{schema}}.Customers and {{schema}}.Orders. Column names come from the CLR property names: CustomerId, Name, City; OrderId, Total.",
    "The two navigations of Order produce shadow foreign key columns named after the navigations: BuyerId (Buyer) and PayerId (Payer), both referencing Customers.CustomerId. These columns are used only in the joins.",
    "The owned type Address is mapped with the navigation prefix used by EF Core for owned reference navigations: ShipTo_Street and ShipTo_City in {{schema}}.Orders. No extra foreign-key column is assumed for the owned reference (it would not be read by any query anyway).",
    "Customer.Label is a CLR-only expression-bodied member, not a column. FindCustomerLabels reproduces it in SQL as [Name] + N' (' + [City] + N')'. The T-SQL + operator was chosen (not CONCAT), so with CONCAT_NULL_YIELDS_NULL ON a NULL City yields a NULL Label; this only differs from a CONCAT-based translation for customers whose City is NULL. The label type is therefore string?.",
    "Customer.Buyer is declared as a nullable reference (Customer?), which EF Core reads as an optional relationship, so FindOrderBuyers uses a LEFT JOIN and BuyerName is string?. Payer is a non-nullable reference (required relationship), so FindOrdersPaidBy uses an INNER JOIN; a LEFT JOIN there would be equivalent because the WHERE clause on Payer.Name filters out the unmatched rows anyway. A LEFT JOIN is also safe if BuyerId turns out to be NOT NULL and referentially constrained.",
    "Every source query returns an anonymous projection, so each query returns 'objects of a class' (not List<dynamic>): a per-query row class whose members carry exactly the projection member names OrderId, BuyerName, Total, Street, CustomerId, Label. Dapper's dynamic rows are ExpandoObject-backed and expose no reflected properties, so typed rows were preferred for value-by-value comparison. The row classes live in the same file as their query and are named <QueryName>Row.",
    "Only the query method name is pinned by the specification (method name = query file base name), so each query file declares one public static class named <QueryName>Query holding the method <QueryName>. Parameters keep the source names: name (string) for FindOrdersPaidBy, city (string) for FindOrdersShippedTo; FindOrderBuyers and FindCustomerLabels take only the connection.",
    "The entity classes were reduced to plain POCOs: the EF/DataAnnotations attributes ([MaxLength], [Precision], [Owned]) were dropped because the build references Dapper only, while the class names, property names and types (including Customer.Label) are kept as in the input. No table annotation was added since Dapper does not need one; the schema appears in every SQL text.",
    "Dapper's default string parameter mapping (nvarchar) is used, and no ORDER BY is added because the source queries have none."
  ]
}
```