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
}

public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

FILE: FindOrdersSinceQuery.cs | CSharpQuery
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
        // The filter "tenant" of ShopOrder is not applied: the input never enables it (see the report).
        const string sql = @"
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.PlacedAt >= @since";

        // NHibernate binds a DateTime as datetime2 on SQL Server; Dapper's default is datetime,
        // which rounds to 1/300 s and would change the comparison with the DATETIME2(3) column.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).ToList();
    }
}
```

FILE: FindOrderLinesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = @"
            SELECT l.CompanyId, l.OrderId, l.LineNumber, l.ProductId, l.Quantity, l.UnitPrice
            FROM [{{schema}}].[ShopOrderLines] AS l
            WHERE l.CompanyId = @companyId AND l.OrderId = @orderId";

        return connection.Query<ShopOrderLine>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindCustomerByEmailQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        // WARNING: the source maps Email with the custom type Shop.Infrastructure.EncryptedStringType,
        // whose code is not part of the input. Its transformation of the parameter and of the
        // column value cannot be reproduced here; the value is compared and returned as stored
        // (see the report).
        const string sql = @"
            SELECT c.CustomerId, c.Name, c.Email
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.Email = @email";

        return connection.Query<ShopCustomer>(sql, new { email }).ToList();
    }
}
```

FILE: FindCustomerNamesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        const string sql = @"
            SELECT c.CustomerId AS CustomerId, c.Name AS Name
            FROM [{{schema}}].[ShopCustomers] AS c";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindProductsAbovePriceQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.UnitPrice > @minPrice";

        return connection.Query<ShopProduct>(sql, new { minPrice }).ToList();
    }
}
```

FILE: FindClearanceProductsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindClearanceProductsQuery
{
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        // WARNING: the named query "ShopProduct.Clearance" is not defined anywhere in the input.
        // The WHERE clause below is a guess from the name of the query and of its parameter,
        // not a translation. Replace it with the real definition (see the report).
        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.IsDiscontinued = 1 AND p.UnitPrice <= @maxPrice";

        return connection.Query<ShopProduct>(sql, new { maxPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's e-mail address. It was ignored and is not used anywhere in the answer.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name). Only the model name was used, for the field 'model' of this report."
  ],
  "assumptions": [
    "NOT TRANSLATABLE FROM THE INPUT - named query: FindClearanceProducts calls the named query 'ShopProduct.Clearance', but Shop.hbm.xml defines no <query> or <sql-query> of that name, and no other mapping file is given. As given, NHibernate would throw a MappingException for it. The SQL in FindClearanceProductsQuery.cs (IsDiscontinued = 1 AND UnitPrice <= @maxPrice) is a guess from the names 'Clearance' and 'maxPrice', not a translation. Its rows are not guaranteed to match the source, and it must be replaced with the real definition.",
    "NOT TRANSLATABLE FROM THE INPUT - custom type: ShopCustomer.Email is mapped with the user type Shop.Infrastructure.EncryptedStringType, whose code is not in the input. In NHibernate this type would transform the :email parameter before the comparison and the column value when it is read. The transformation and its key are unknown, so the Dapper code compares the column with the parameter as given and returns Email exactly as stored. If the type really encrypts, FindCustomerByEmail will return different rows and a different Email value than the source.",
    "E-mail parameter type: @email is sent as Dapper's default nvarchar(4000), on the assumption that the unknown user type declares an NHibernate String SQL type. If it declares AnsiString, the comparison with the VARCHAR(200) column could differ for non-ASCII characters.",
    "Filter 'tenant': the mapping declares the filter 'tenant' (CompanyId = :companyId) on ShopOrder, but no input file calls session.EnableFilter, and FindOrdersSince has no companyId parameter. NHibernate filters are off unless enabled, so the filter is assumed disabled and FindOrdersSince has no CompanyId restriction. If the real application enables it on the injected session, the source returns only the orders of one company and the translation returns the orders of all.",
    "DateTime parameter: NHibernate 5.7 is assumed to run with an MsSql2008-or-later dialect and its SqlClient driver, which binds a DateTime parameter as datetime2. The parameter 'since' is therefore bound with DbType.DateTime2 through DynamicParameters, instead of Dapper's default datetime, whose 1/300-second rounding would change the comparison with the DATETIME2(3) column.",
    "Decimal parameters: minPrice and maxPrice are sent with the precision and scale of the value. As far as I recall, NHibernate's SqlClient driver sends them as decimal(28,10); the results can differ only for an argument with more than 10 decimal places.",
    "The repository classes (OrderRepository, CustomerRepository, ProductRepository) are replaced by one public static class per query, named <MethodName>Query, as the required form and the example prescribe. Method and parameter names are kept.",
    "The entity classes drop 'virtual' and the Equals/GetHashCode overrides for the composite ids, as in the example. The string properties are initialised with null! only to avoid nullable warnings.",
    "FindCustomerNames returns dynamic rows with the columns CustomerId and Name, as the task prescribes, instead of the object[] rows of the HQL projection.",
    "No query has an ORDER BY in the source, so none is added; the row order is undefined in both versions."
  ]
}
```