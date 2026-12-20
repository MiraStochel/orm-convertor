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
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql = """
            SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] o
            WHERE o.[PlacedAt] >= @since
            """;

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).AsList();
    }
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = """
            SELECT l.[CompanyId], l.[OrderId], l.[LineNumber], l.[ProductId], l.[Quantity], l.[UnitPrice]
            FROM [{{schema}}].[ShopOrderLines] l
            WHERE l.[CompanyId] = @companyId AND l.[OrderId] = @orderId
            """;

        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).AsList();
    }
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        const string sql = """
            SELECT c.[CustomerId], c.[Name], c.[Email]
            FROM [{{schema}}].[ShopCustomers] c
            WHERE c.[Email] = @email
            """;

        return connection.Query<ShopCustomer>(
            sql,
            new { email = new DbString { Value = email, IsAnsi = true, IsFixedLength = false, Length = 200 } }).AsList();
    }
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql = """
            SELECT c.[CustomerId], c.[Name]
            FROM [{{schema}}].[ShopCustomers] c
            """;

        return connection.Query(sql).AsList();
    }
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        const string sql = """
            SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] p
            WHERE p.[UnitPrice] > @minPrice
            """;

        return connection.Query<ShopProduct>(sql, new { minPrice }).AsList();
    }
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        // The named query "ShopProduct.Clearance" is not defined in the supplied mapping;
        // this SQL is an assumed reconstruction (see report).
        const string sql = """
            SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] p
            WHERE p.[IsDiscontinued] = 1 AND p.[UnitPrice] <= @maxPrice
            """;

        return connection.Query<ShopProduct>(sql, new { maxPrice }).AsList();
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
    "The interface supplied the user's email address in a system reminder (userEmail context), plus an environment description (working directory, platform, shell). Both were ignored and not used in the translation; the address is not repeated here because it is private."
  ],
  "assumptions": [
    "The named query 'ShopProduct.Clearance' is not defined anywhere in the supplied input (Shop.hbm.xml contains no <query> or <sql-query>). As given, NHibernate would throw 'Named query not known' instead of returning rows. I assumed the definition lives in a mapping that was not supplied. I reconstructed it as discontinued products with UnitPrice <= maxPrice. This is a guess and may not return the same rows as the real definition.",
    "Email is mapped with the custom type Shop.Infrastructure.EncryptedStringType, whose implementation is not supplied. Dapper cannot reproduce it: the translation reads the raw stored column value without decrypting it, and it compares the email parameter as given without encrypting it. If the column holds ciphertext, FindCustomerByEmail and the Email property will differ from NHibernate unless the caller encrypts the argument and decrypts the result.",
    "The email parameter is sent as a non-unicode varchar(200) (DbString IsAnsi=true, Length=200) to match the VARCHAR(200) column. This assumes the custom type binds an ansi string.",
    "The 'tenant' filter on ShopOrder is not enabled in the source repository code (no session.EnableFilter call), so it is not applied. FindOrdersSince returns orders of all companies.",
    "NHibernate 5 with an MsSql2008+ dialect binds the DateTime type as datetime2. The 'since' parameter is therefore sent as DbType.DateTime2 rather than Dapper's default datetime. This avoids rounding to 1/300 s against the DATETIME2(3) column.",
    "Decimal parameters are passed as-is (SqlClient infers precision and scale). NHibernate's default decimal parameter sizing could only matter for arguments with more decimal places than its default scale.",
    "No ORDER BY is added, because the source queries specify none. Row order is whatever SQL Server returns, and rows are assumed to be compared regardless of order.",
    "FindCustomerNames returns List<dynamic> rows with the columns CustomerId and Name, replacing NHibernate's object[] rows.",
    "The 'virtual' modifiers, which exist only for NHibernate proxies, were dropped. The Equals/GetHashCode overrides on the composite-key entities were kept.",
    "Non-nullable string properties are initialized to string.Empty so the code compiles without nullable warnings. All mapped columns are NOT NULL.",
    "Each static class is named <Method>Query because C# does not allow a member to share its enclosing type's name. The method names and parameter names are unchanged.",
    "The input contains no schema for the tables outside the mapping. All SQL uses [{{schema}}] as instructed."
  ]
}
```