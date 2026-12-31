FILE: Shop.cs | CSharpEntity

```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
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
using System.Linq;
using Dapper;

namespace Shop;

public static class OrderRepository
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql = @"SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
FROM {{schema}}.ShopOrders
WHERE PlacedAt >= @since";

        return connection.Query<ShopOrder>(sql, new { since }).ToList();
    }
}
```

FILE: FindOrderLines.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class OrderRepository
{
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = @"SELECT CompanyId, OrderId, LineNumber, ProductId, Quantity, UnitPrice
FROM {{schema}}.ShopOrderLines
WHERE CompanyId = @companyId AND OrderId = @orderId";

        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class CustomerRepository
{
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        const string sql = @"SELECT CustomerId, Name, Email
FROM {{schema}}.ShopCustomers
WHERE Email = @email";

        return connection.Query<ShopCustomer>(sql, new { email }).ToList();
    }
}
```

FILE: FindCustomerNames.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class CustomerRepository
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql = @"SELECT CustomerId, Name
FROM {{schema}}.ShopCustomers";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class ProductRepository
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        const string sql = @"SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
FROM {{schema}}.ShopProducts
WHERE UnitPrice > @minPrice";

        return connection.Query<ShopProduct>(sql, new { minPrice }).ToList();
    }
}
```

FILE: FindClearanceProducts.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class ProductRepository
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        const string sql = @"SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
FROM {{schema}}.ShopProducts
WHERE UnitPrice <= @maxPrice AND IsDiscontinued = 1";

        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Qwen",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The definition of the named query \"ShopProduct.Clearance\" is not part of the input (no <sql-query>/<query> element was given). I assumed its HQL is \"from ShopProduct p where p.UnitPrice <= :maxPrice and p.IsDiscontinued = true\", i.e. clearance products are discontinued products at or below the given price, and wrote the equivalent T-SQL with a bound @maxPrice parameter.",
    "ShopCustomer.Email is mapped in NHibernate with the custom type Shop.Infrastructure.EncryptedStringType from an assembly that was not provided. No encryption/decryption layer can be reproduced with Dapper alone, so the column is read and compared as a plain string; I assumed the stored VARCHAR(200) values are the same text the entity property holds (i.e. the custom type was a pass-through for the data used by the comparison).",
    "Column names in the table match the property names exactly, and Dapper's DefaultTypeMap.MatchNamesWithUnderscores stays false, so no column aliases or name mappings were needed; entities are plain POCOs with no mapping attributes.",
    "No ORDER BY was added: the HQL queries had no order by, so rows are returned in the order SQL Server produces for the plain SELECT, as in the source.",
    "The tenant filter (condition CompanyId = :companyId) is declared but no query in the input enables it, so it is not applied anywhere in the translation.",
    "Type correspondences are left to Dapper defaults and SqlClient: BIT to bool, DECIMAL(18,4) to decimal, DATETIME2(3) to System.DateTime (a DateTime parameter is compared against the DATETIME2 column by implicit conversion, as NHibernate did), INT to int.",
    "HQL \"from X\" is translated to an explicit column list of the mapped table rather than SELECT *; the columns listed are exactly the mapped columns of each class.",
    "The schema placeholder {{schema}} is written literally in every SQL text (inside non-interpolated verbatim strings) and replaces the unqualified table names used in the source.",
    "Every query method is a public static method on a static class named after its source repository (OrderRepository, CustomerRepository, ProductRepository), taking the IDbConnection first and then the source parameters under the same names; FindCustomerNames returns List<dynamic> rows with columns CustomerId and Name, matching the source IList<object[]> projection.",
    "Entities keep the Equals/GetHashCode overrides of the input; the 'virtual' modifiers were dropped because Dapper needs no proxying, and non-nullable string properties are initialised with null! so the file compiles warning-free with nullable reference types enabled.",
    "No transaction, isolation level, timeout or connection configuration is set by the translated code; it uses the connection handed to it."
  ]
}
```