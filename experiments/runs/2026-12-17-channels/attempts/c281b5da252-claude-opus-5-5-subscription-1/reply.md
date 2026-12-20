FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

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

FILE: FindOrdersSince.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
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
        ArgumentNullException.ThrowIfNull(connection);

        var parameters = new DynamicParameters();
        // NHibernate's "DateTime" type is sent as DbType.DateTime (SQL datetime).
        parameters.Add("since", since, DbType.DateTime);

        return connection.Query<ShopOrder>(Sql, parameters).AsList();
    }
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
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
        ArgumentNullException.ThrowIfNull(connection);

        var parameters = new DynamicParameters();
        parameters.Add("companyId", companyId, DbType.Int32);
        parameters.Add("orderId", orderId, DbType.Int32);

        return connection.Query<ShopOrderLine>(Sql, parameters).AsList();
    }
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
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
        ArgumentNullException.ThrowIfNull(connection);

        // The column is VARCHAR(200); the value is sent as an ANSI string of that length.
        // NOTE: the source maps Email through the custom type
        // Shop.Infrastructure.EncryptedStringType, whose encryption is not part of the input;
        // the value is compared and read exactly as stored in the column.
        var parameters = new
        {
            email = new DbString { Value = email, IsAnsi = true, Length = 200 }
        };

        return connection.Query<ShopCustomer>(Sql, parameters).AsList();
    }
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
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
        ArgumentNullException.ThrowIfNull(connection);

        return connection.Query(Sql).AsList();
    }
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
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
        ArgumentNullException.ThrowIfNull(connection);

        var parameters = new DynamicParameters();
        // NHibernate's SqlClient driver sends an unsized Decimal parameter as DECIMAL(28,5).
        parameters.Add("minPrice", minPrice, DbType.Decimal, precision: 28, scale: 5);

        return connection.Query<ShopProduct>(Sql, parameters).AsList();
    }
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        ArgumentNullException.ThrowIfNull(connection);

        // The source calls session.GetNamedQuery("ShopProduct.Clearance"), but no named query
        // of that name is defined in the supplied mapping (Shop.hbm.xml has no <query> or
        // <sql-query> element). NHibernate fails such a call with "Named query not known".
        // The behaviour is reproduced instead of inventing a query text.
        throw new InvalidOperationException(
            "Named query not known: ShopProduct.Clearance (parameter maxPrice = " + maxPrice + ").");
    }
}
```

REPORT:
```json
{
  "model": "Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system note with the user's account e-mail address. It was ignored and is not reproduced here.",
    "The interface supplied an environment description: working directory, platform, shell, OS version, model name and current date. It was ignored apart from the model name, which is used in this report."
  ],
  "assumptions": [
    "The NHibernate filter 'tenant' on ShopOrder is never enabled by the repository (session.EnableFilter is not called), and NHibernate filters are disabled by default. FindOrdersSince therefore has no CompanyId condition.",
    "The named query 'ShopProduct.Clearance' is not defined anywhere in the input, so the source method fails with an NHibernate 'Named query not known' error. FindClearanceProducts throws InvalidOperationException rather than guessing at SQL. If the named query exists in a mapping that was not supplied, its SQL must be put into this method.",
    "Email is mapped through the custom type Shop.Infrastructure.EncryptedStringType, whose code and algorithm are not in the input. The translation reads the raw column value and compares the parameter with the raw value. Rows and values will differ from the source if that type actually encrypts or decrypts data.",
    "The email parameter is sent as VARCHAR(200) (Dapper DbString, IsAnsi = true, Length = 200) to match the column type, because the SQL type that EncryptedStringType uses for its parameter is unknown.",
    "NHibernate 5.7 runs with sql_types.keep_datetime_precision at its default (false), so the DateTime parameter is sent as SQL datetime (DbType.DateTime). The translation sets that type explicitly.",
    "NHibernate's SqlClient driver sends a Decimal parameter without a mapped precision as DECIMAL(28,5). The minPrice parameter is sent with the same precision and scale, so any rounding of the parameter is the same.",
    "Neither the HQL nor the source adds an ORDER BY, so none is added. Row order is whatever SQL Server returns for an equivalent query.",
    "The entity classes keep the source's Equals/GetHashCode overrides. The 'virtual' modifiers are dropped because only NHibernate proxies needed them. Non-nullable string properties are initialised to string.Empty because the columns are NOT NULL and the build enables nullable reference types.",
    "Each query class is named '<Method>Query' because C# does not allow a member to have the same name as its enclosing class. Each method keeps the source method's name and parameter names.",
    "Shop.hbm.xml has no counterpart file. Its table, column, type and schema information is carried into the SQL texts, and every table is written as [{{schema}}].[Table]."
  ]
}
```