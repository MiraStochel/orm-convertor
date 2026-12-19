FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrdersSinceQuery
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
        => connection.Query<ShopOrder>(
                "SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled FROM [{{schema}}].[ShopOrders] WHERE PlacedAt >= @since",
                new { since })
            .ToList();
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderLinesQuery
{
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
        => connection.Query<ShopOrderLine>(
                "SELECT CompanyId, OrderId, LineNumber, ProductId, Quantity, UnitPrice FROM [{{schema}}].[ShopOrderLines] WHERE CompanyId = @companyId AND OrderId = @orderId",
                new { companyId, orderId })
            .ToList();
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
        => connection.Query<ShopCustomer>(
                "SELECT CustomerId, Name, Email FROM [{{schema}}].[ShopCustomers] WHERE Email = @email",
                new { email })
            .ToList();
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
        => connection.Query(
                "SELECT CustomerId, Name FROM [{{schema}}].[ShopCustomers]")
            .ToList();
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
        => connection.Query<ShopProduct>(
                "SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued FROM [{{schema}}].[ShopProducts] WHERE UnitPrice > @minPrice",
                new { minPrice })
            .ToList();
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
        => connection.Query<ShopProduct>(
                "SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued FROM [{{schema}}].[ShopProducts] WHERE UnitPrice <= @maxPrice",
                new { maxPrice })
            .ToList();
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Email is mapped with the custom type Shop.Infrastructure.EncryptedStringType, whose source was not supplied. Its encryption and decryption cannot be reproduced in Dapper. The translation reads and writes the raw column, and FindCustomerByEmail compares the plain parameter with the stored value. If the column holds ciphertext, the query returns different rows or none, and the Email values differ from NHibernate's. This was not resolved, because the required method signatures leave no place for a decryption hook.",
    "The named query ShopProduct.Clearance is defined outside the input, so its text is unknown. FindClearanceProducts assumes it selects products with UnitPrice <= @maxPrice, with no other condition. This must be checked against the real definition.",
    "The filter 'tenant' (CompanyId = :companyId) on ShopOrder is defined but never enabled by any source method, so no CompanyId restriction is applied beyond the parameters the queries already take.",
    "The HQL queries have no ORDER BY, so the translated SQL has none either. Row order is not guaranteed to match NHibernate's.",
    "The schema placeholder is written in brackets, as [{{schema}}], in every SQL text and table attribute, so that it works for any schema name.",
    "Table attributes from System.ComponentModel.DataAnnotations.Schema record the mapping. Dapper does not use them.",
    "The Equals and GetHashCode overrides of ShopOrder and ShopOrderLine are kept. The virtual modifiers are removed, because Dapper does not need them. String properties are initialised to string.Empty to avoid nullability warnings.",
    "Each query class is named <MethodName>Query, because a class with the same name as its method does not compile in C#.",
    "Column types of Name, Email and Sku are not known. String parameters use the driver's default string mapping and the database's default collation. Sku is not used in any query condition.",
    "Parameter types are inferred by the SQL Server driver from the .NET types int, decimal, string and DateTime. The original NHibernate type mappings (for example datetime versus datetime2 precision) may differ in edge cases.",
    "The query files use only the using directives Dapper and System.Data, because System, System.Collections.Generic and System.Linq are implicit."
  ]
}
```