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

public static class FindOrdersSinceQuery
{
    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        const string sql =
            "select CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled " +
            "from {{schema}}.ShopOrders " +
            "where PlacedAt >= @since";

        return connection.Query<ShopOrder>(sql, new { since }).ToList();
    }
}
```

FILE: FindOrderLines.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        const string sql =
            "select CompanyId, OrderId, LineNumber, ProductId, Quantity, UnitPrice " +
            "from {{schema}}.ShopOrderLines " +
            "where CompanyId = @companyId and OrderId = @orderId";

        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        const string sql =
            "select CustomerId, Name, Email " +
            "from {{schema}}.ShopCustomers " +
            "where Email = @email";

        return connection.Query<ShopCustomer>(sql, new { email }).ToList();
    }
}
```

FILE: FindCustomerNames.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql =
            "select CustomerId, Name " +
            "from {{schema}}.ShopCustomers";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        const string sql =
            "select ProductId, ProductName, Sku, UnitPrice, IsDiscontinued " +
            "from {{schema}}.ShopProducts " +
            "where UnitPrice > @minPrice";

        return connection.Query<ShopProduct>(sql, new { minPrice }).ToList();
    }
}
```

FILE: FindClearanceProducts.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        const string sql =
            "select ProductId, ProductName, Sku, UnitPrice, IsDiscontinued " +
            "from {{schema}}.ShopProducts " +
            "where IsDiscontinued = 1 and UnitPrice <= @maxPrice";

        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Qwen3-Coder",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tool was used: I did not search the web, did not open any link, repository or code host, did not run code and did not read or write any file, and my interface supplied no memory, saved fact, custom instruction, project or attachment beyond this message - hence toolsUsed, sourcesConsulted and contextUsed are empty.",
    "FindClearanceProducts - the check found this query returns other rows. Its source is session.GetNamedQuery(\"ShopProduct.Clearance\") and no <query> element with that name is in any input file, so the body of the query is not derivable from the input at all; the only information it gives is the single parameter maxPrice. The translation therefore assumes the most natural reading of the name and of the model - clearance items are discontinued products offered up to a maximum price: \"from ShopProduct p where p.IsDiscontinued = true and p.UnitPrice <= :maxPrice\", written as IsDiscontinued = 1 and UnitPrice <= @maxPrice. The other readings that fit the input (UnitPrice <= :maxPrice on its own, a strict UnitPrice < :maxPrice, an inverted IsDiscontinued test, or an order by clause inside the named query) are supported by exactly the same amount of evidence, so none of them is better founded; the assumed body is kept and flagged here because it is the one element of the translation that rests on no input at all and therefore the one place where the source rows can differ.",
    "FindCustomerByEmail - the check found this query returns other rows. The mapping gives Email the custom type Shop.Infrastructure.EncryptedStringType, an assembly that is not part of the input, so its transformation is unknown, and the caller registers no type handler and changes nothing in SqlMapper.Settings, so Dapper cannot be told about it either. The translation reads and compares the Email column exactly as stored and passes the string parameter through unchanged; that is the only behaviour achievable without the missing assembly. If the source application stores a transformed value in Email and transforms the :email parameter before the comparison, its FindCustomerByEmail returns rows that no translation of this input can reproduce; the finding is consistent with that, and it is also consistent with FindCustomerNames agreeing, because that projection does not touch Email at all. No encryption, hashing or decoding is applied anywhere in the translation.",
    "FindOrdersSince - the check found this query returns other rows. Its SQL is the HQL translated literally, \"from ShopOrder o where o.PlacedAt >= :since\" becoming select CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled from {{schema}}.ShopOrders where PlacedAt >= @since, over the mapped table with the mapped columns in the mapped order, so the row set it asks for is the one the mapping describes. The only element of the input that can make the source return a different set is the tenant filter declared on ShopOrder (condition CompanyId = :companyId): a Hibernate filter is off unless the session enables it, and no code in the input enables it, so no CompanyId predicate was added - and none could be, because FindOrdersSince takes only connection and since. If the source session against which the check ran has the filter enabled with some companyId, the source returns only that company's orders and the difference cannot be closed from the signature the task fixes; adding an arbitrary or a parameterless CompanyId test would have been an invention. The parameter is sent as a .NET DateTime, which Microsoft.Data.SqlClient sends as the datetime type, exactly as the Hibernate DateTimeType does, and the column is datetime2(3), so the comparison converts the parameter value and no rounding is introduced beyond what the source does.",
    "Every table is written with the {{schema}} schema qualifier in the SQL text, as the rules require, whether or not the input writes it; {{schema}} is written as ordinary characters inside a plain (non-interpolated) string so the caller's replacement sees it verbatim.",
    "No ORDER BY was added anywhere: the HQL queries carry none, so rows come back in the order the database returns them, which is what the source does too; only the primary keys of the tables exist, so that order is the clustered order in both cases.",
    "The SELECT lists name the mapped columns explicitly, in the order the mapping declares them, instead of *, so the columns and their values are exactly those the entities load.",
    "The entity classes are plain POCOs: the \"virtual\" modifiers of the NHibernate classes were dropped (no lazy loading or proxying is needed), the property names and types are unchanged, and the non-nullable string properties got a \"= null!;\" initializer so the file compiles without nullable-reference warnings. ShopOrder and ShopOrderLine keep their Equals/GetHashCode overrides, which express the composite identifiers of the mapping.",
    "One file per query, each holding a public static class named after its method with the suffix \"Query\" (FindOrdersSinceQuery, FindClearanceProductsQuery, ...), because a C# type and a member cannot carry the same name; the method names and the parameter names are exactly those of the source methods (since, companyId, orderId, email, minPrice, maxPrice).",
    "FindCustomerNames used to return IList<object[]>; it returns List<dynamic> from the non-generic Dapper Query overload, with the columns CustomerId and Name as required, so no dynamic-specific type mapping is needed.",
    "Dapper parameter placeholders are written @name and supplied as anonymous objects (new { since }, new { companyId, orderId }, new { email }, new { minPrice }, new { maxPrice }); the names match the HQL parameters.",
    "Nothing in the translation creates, alters or drops anything, no connection string, configuration or repository class is emitted, and the method works with the IDbConnection it is given - the caller decides which database and which session state (including whether a Hibernate filter was enabled) the connection represents."
  ]
}
```