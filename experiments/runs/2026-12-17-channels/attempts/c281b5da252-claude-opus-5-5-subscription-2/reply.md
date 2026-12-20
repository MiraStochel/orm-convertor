FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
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
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] o
        WHERE o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query<ShopOrder>(Sql, parameters).AsList();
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
    private const string Sql = """
        SELECT l.[CompanyId], l.[OrderId], l.[LineNumber], l.[ProductId], l.[Quantity], l.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] l
        WHERE l.[CompanyId] = @companyId AND l.[OrderId] = @orderId
        """;

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        return connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).AsList();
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
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[Email]
        FROM [{{schema}}].[ShopCustomers] c
        WHERE c.[Email] = @email
        """;

    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        var emailParameter = new DbString
        {
            Value = email,
            IsAnsi = true,
            IsFixedLength = false,
            Length = 200
        };
        return connection.Query<ShopCustomer>(Sql, new { email = emailParameter }).AsList();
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
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name]
        FROM [{{schema}}].[ShopCustomers] c
        """;

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).AsList();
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
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] p
        WHERE p.[UnitPrice] > @minPrice
        """;

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        return connection.Query<ShopProduct>(Sql, new { minPrice }).AsList();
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
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] p
        WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] <= @maxPrice
        """;

    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        return connection.Query<ShopProduct>(Sql, new { maxPrice }).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's email address (treated as private, not reproduced here, and not used for the translation).",
    "The interface supplied an environment description (working directory, platform, shell, OS version, model name, date); it was not used for the translation beyond identifying the model name."
  ],
  "assumptions": [
    "The named query 'ShopProduct.Clearance' is not defined in the provided mapping (NHibernate would throw 'Named query not known' as given). I assumed it is equivalent to 'from ShopProduct p where p.IsDiscontinued = true and p.UnitPrice <= :maxPrice' and translated it as IsDiscontinued = 1 AND UnitPrice <= @maxPrice. If the real definition differs, this query must be adjusted.",
    "The Email property uses the custom type 'Shop.Infrastructure.EncryptedStringType', whose implementation is not provided. Its encryption/decryption cannot be reproduced. The translation reads the raw stored Email column value and compares the email parameter directly with the stored column value. Results match NHibernate only if the stored values are the plain values (or if the caller passes and compares the stored form).",
    "The email parameter is sent as an ANSI (varchar) string of length 200, matching the VARCHAR(200) column and avoiding nvarchar conversion of the column.",
    "The NHibernate filter 'tenant' (CompanyId = :companyId) on ShopOrder is applied only when it is enabled on the session. The repository never enables it, so it is treated as disabled and FindOrdersSince applies no tenant condition.",
    "The NHibernate 5 'DateTime' type with SQL Server 2008+ dialect/driver sends the parameter as datetime2 with fractional seconds. The 'since' parameter is therefore passed explicitly as DbType.DateTime2 rather than Dapper's default DbType.DateTime, which would round it to datetime precision.",
    "Decimal parameters are passed with Dapper's default (exact value, precision/scale inferred by the provider). NHibernate's driver may apply a default parameter scale; results are assumed to be identical for test values with no more decimal places than the column scale (4).",
    "No ORDER BY is present in any source HQL, so none is added; row order is unspecified in both versions.",
    "FindCustomerNames returns List<dynamic> rows with the columns CustomerId and Name, as the task specifies, in place of NHibernate's object[] rows.",
    "Entity classes drop the 'virtual' modifiers (needed only for NHibernate proxies). They keep the Equals/GetHashCode overrides of the input, and string properties are initialized to string.Empty to satisfy nullable reference types.",
    "Each entity is placed in its own file. The input's single Shop.cs and Shop.hbm.xml are represented by these entity files, and the repositories are represented by one query file per method, as the required answer shape prescribes.",
    "Implicit usings System, System.Collections.Generic and System.Linq are provided by the caller, so DateTime, HashCode and List<T> need no explicit using directives."
  ]
}
```