FILE: Customer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Customers", Schema = "{{schema}}")]
public class Customer
{
    public int CustomerId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(50)]
    public string? City { get; set; }
}
```
FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Orders", Schema = "{{schema}}")]
public class Order
{
    public int OrderId { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Total { get; set; }

    public int? BuyerCustomerId { get; set; }

    public int PayerCustomerId { get; set; }

    [MaxLength(100)]
    public string? ShipTo_Street { get; set; }

    [MaxLength(50)]
    public string? ShipTo_City { get; set; }
}
```
FILE: FindOrderBuyers.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderBuyersQuery
{
    private const string Sql = """
        SELECT o.OrderId, b.Name AS BuyerName
        FROM {{schema}}.Orders AS o
        LEFT JOIN {{schema}}.Customers AS b ON b.CustomerId = o.BuyerCustomerId
        """;

    public static List<dynamic> FindOrderBuyers(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```
FILE: FindOrdersPaidBy.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersPaidByQuery
{
    private const string Sql = """
        SELECT o.OrderId, o.Total
        FROM {{schema}}.Orders AS o
        INNER JOIN {{schema}}.Customers AS p ON p.CustomerId = o.PayerCustomerId
        WHERE p.Name = @name
        """;

    public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
    {
        return connection.Query<dynamic>(Sql, new { name }).ToList();
    }
}
```
FILE: FindOrdersShippedTo.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersShippedToQuery
{
    private const string Sql = """
        SELECT o.OrderId, o.ShipTo_Street AS Street
        FROM {{schema}}.Orders AS o
        WHERE (o.ShipTo_City = @city OR (o.ShipTo_City IS NULL AND @city IS NULL))
        """;

    public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string city)
    {
        return connection.Query<dynamic>(Sql, new { city }).ToList();
    }
}
```
FILE: FindCustomerLabels.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    private const string Sql = """
        SELECT c.CustomerId,
               c.Name + N' (' + ISNULL(c.City, N'') + N')' AS Label
        FROM {{schema}}.Customers AS c
        """;

    public static List<dynamic> FindCustomerLabels(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the DbSet names: Customers and Orders, in the schema {{schema}}, which is written in every SQL text and in every Table attribute.",
    "Column mapping follows EF Core conventions: Customers(CustomerId int identity PK, Name nvarchar(100) NOT NULL, City nvarchar(50) NULL); Orders(OrderId int identity PK, Total decimal(10,2) NOT NULL, BuyerCustomerId int NULL FK to Customers, PayerCustomerId int NOT NULL FK to Customers, ShipTo_Street nvarchar(100) NULL, ShipTo_City nvarchar(50) NULL).",
    "Address is an owned type, so its properties are stored as columns ShipTo_Street and ShipTo_City in the Orders table; no separate Address entity file is produced, and the Order entity carries these columns as properties named after them.",
    "Customer.Label is a read-only computed property without a backing field, so EF Core does not map it and it is not a column; the Customer entity omits it.",
    "FindCustomerLabels computes Label in SQL as Name + ' (' + City + ')', with a NULL City read as an empty string, which matches C# string concatenation of a null operand.",
    "Because the query methods return projections, every method returns List<dynamic> and Dapper rows carry the projection member names (OrderId, BuyerName, Total, Street, CustomerId, Label, and name-matching columns).",
    "Each query class is named with the suffix Query (for example FindOrderBuyersQuery) because a class cannot share the name of its method in C# (CS0542); the public static method carries the query name as specified.",
    "FindOrderBuyers uses a LEFT JOIN because Order.Buyer is optional, and it returns NULL for BuyerName when there is no buyer, as EF Core does.",
    "FindOrdersPaidBy uses an INNER JOIN because Order.Payer is required; the comparison p.Name = @name is plain equality because Name is a non-nullable column.",
    "FindOrdersShippedTo compares ShipTo_City with a null-aware comparison, matching EF Core's default null semantics for a nullable column compared with a parameter, so a null city matches rows whose ShipTo_City is NULL.",
    "No ORDER BY is added to any query, since the source queries have no OrderBy and the translation keeps the same SQL shape.",
    "The database default collation is case-insensitive for string equality, as is the case for EF Core queries against the same database.",
    "ShopContext produces no file: its only content is the DbSet declarations and HasDefaultSchema, which are carried by the schema placeholder in the SQL and table attributes; no repository, configuration or connection string is produced.",
    "Dapper maps the anonymous parameter objects new { name } and new { city } to the @name and @city parameters of the SQL text, and the method takes the open connection as IDbConnection first, as specified.",
    "The entity classes and query files use file-scoped namespace Shop and carry their own using directives."
  ]
}
```