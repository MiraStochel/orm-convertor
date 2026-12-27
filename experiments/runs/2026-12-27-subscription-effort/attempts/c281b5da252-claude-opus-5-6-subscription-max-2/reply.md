FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;

    // Holds the stored column value. The input maps this column through
    // Shop.Infrastructure.EncryptedStringType, whose source was not supplied,
    // so nothing is decrypted here.
    public string Email { get; set; } = null!;
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }

    public override bool Equals(object? obj)
        => obj is ShopOrder other && other.CompanyId == CompanyId && other.OrderId == OrderId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
        => obj is ShopOrderLine other && other.CompanyId == CompanyId && other.OrderId == OrderId && other.LineNumber == LineNumber;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
}
```

FILE: FindOrdersSinceQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    // The "tenant" filter of the mapping (CompanyId = :companyId) is not applied, because
    // nothing in the input enables it: this query reads the orders of all companies.
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [PlacedAt] >= @since
            """;

        // Without an explicit type the driver sends a DateTime as DATETIME, which rounds
        // to 1/300 second and can miss rows at the boundary of a DATETIME2(3) column.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).AsList();
    }
}
```

FILE: FindOrderLinesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Quantity], [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            WHERE [CompanyId] = @companyId AND [OrderId] = @orderId
            """;

        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).AsList();
    }
}
```

FILE: FindCustomerByEmailQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    // The input passes this parameter through Shop.Infrastructure.EncryptedStringType, whose
    // source was not supplied. Here it is compared with the stored value unchanged.
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        const string sql = """
            SELECT [CustomerId], [Name], [Email]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Email] = @email
            """;

        // IsAnsi sends the value as VARCHAR, the type of the column.
        return connection.Query<ShopCustomer>(
            sql,
            new { email = new DbString { Value = email, IsAnsi = true } }).AsList();
    }
}
```

FILE: FindCustomerNamesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql = """
            SELECT [CustomerId], [Name]
            FROM [{{schema}}].[ShopCustomers]
            """;

        return connection.Query<dynamic>(sql).AsList();
    }
}
```

FILE: FindProductsAbovePriceQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [UnitPrice] > @minPrice
            """;

        return connection.Query<ShopProduct>(sql, new { minPrice }).AsList();
    }
}
```

FILE: FindClearanceProductsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    // Assumption: the text of the named query "ShopProduct.Clearance" was not supplied.
    // Both conditions below are inferred from names; check them against its definition.
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = 1 AND [UnitPrice] <= @maxPrice
            """;

        return connection.Query<ShopProduct>(sql, new { maxPrice }).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK): agent identity, general instructions, environment details (working directory, platform, shell, OS version, date) and the model name. Not used for the translation; only the model name is used, in this report.",
    "A reminder attached by the interface with the user's e-mail address. Ignored, and the address is not repeated here."
  ],
  "assumptions": [
    "MISSING INPUT, FindClearanceProducts: ProductRepository.cs calls the named query ShopProduct.Clearance, but no input file defines it. The translation assumes 'from ShopProduct p where p.IsDiscontinued = true and p.UnitPrice <= :maxPrice'. This is a guess from the names of the query, its parameter and the columns. Both conditions and the <= operator must be checked against the real definition.",
    "MISSING INPUT, ShopCustomer.Email: the source of Shop.Infrastructure.EncryptedStringType is not in the input, so its conversion is not translated. ShopCustomer.Email holds the stored column value, and FindCustomerByEmail compares @email unchanged with that stored value. If the type really encrypts, Email comes back encrypted and a search for a plain-text address finds no row. The type's conversion must then be applied to the parameter and to the value read.",
    "TENANT FILTER, FindOrdersSince: the mapping puts the filter 'tenant' (CompanyId = :companyId) on ShopOrder, but nothing in the input enables it, and an NHibernate filter is off until a session enables it. The translated query therefore returns the orders of all companies. If the application enables the filter where it opens the session, this query exposes the orders of other tenants until the predicate [CompanyId] = @companyId and a parameter for it are added.",
    "NHibernate is assumed to run with a dialect for SQL Server 2008 or later and default settings, so that DateTime values keep their fractional seconds and are sent as DATETIME2. FindOrdersSince therefore passes @since as DbType.DateTime2 through DynamicParameters instead of an anonymous object, which would send DATETIME and round to 1/300 second.",
    "@email is sent as VARCHAR, the type of the column, because the parameter type that EncryptedStringType uses is unknown.",
    "Decimal parameters are sent with the precision and scale of the value passed. If NHibernate's driver rounds values that have more decimals than the DECIMAL(18,4) columns, that rounding is not reproduced.",
    "The entity classes drop 'virtual', which only NHibernate's proxies need, and keep the Equals and GetHashCode overrides of the input. Shop.hbm.xml has no file of its own in the translation: its table and column names are in the SQL texts.",
    "The query classes carry the suffix 'Query', because a C# method cannot have the same name as its enclosing class."
  ]
}
```