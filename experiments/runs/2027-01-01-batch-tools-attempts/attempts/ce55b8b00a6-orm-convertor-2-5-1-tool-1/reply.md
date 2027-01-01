FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; }

    public string Email { get; set; }

}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }

    public string ProductName { get; set; }

    public string Sku { get; set; }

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

}
```

FILE: FindOrderLinesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
{
    return connection.Query<ShopOrderLine>(
        """
        SELECT *
        FROM {{schema}}.ShopOrderLines AS l
        WHERE l.CompanyId = @companyId AND l.OrderId = @orderId
        """, new { companyId, orderId }).ToList();
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.ShopOrderLines AS l
WHERE l.CompanyId = @companyId AND l.OrderId = @orderId
```

FILE: FindCustomerNamesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
public static List<dynamic> FindCustomerNames(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT c.CustomerId, c.Name
        FROM {{schema}}.ShopCustomers AS c
        """).ToList();
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT c.CustomerId, c.Name
FROM {{schema}}.ShopCustomers AS c
```

FILE: FindProductsAbovePriceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
{
    return connection.Query<ShopProduct>(
        """
        SELECT *
        FROM {{schema}}.ShopProducts AS p
        WHERE p.UnitPrice > @minPrice
        """, new { minPrice }).ToList();
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.ShopProducts AS p
WHERE p.UnitPrice > @minPrice
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Unused"
  ],
  "assumptions": [
    "Convention (unit OrderRepository.cs, artifact CSharp): The class 'OrderRepository' hands a query over to the framework in its member 'FindOrdersSince', so it is read as the code around its queries and not as an entity.",
    "Convention (unit CustomerRepository.cs, artifact CSharp): The class 'CustomerRepository' hands a query over to the framework in its member 'FindCustomerByEmail', so it is read as the code around its queries and not as an entity.",
    "Convention (unit ProductRepository.cs, artifact CSharp): The class 'ProductRepository' hands a query over to the framework in its member 'FindProductsAbovePrice', so it is read as the code around its queries and not as an entity.",
    "Loss (unit Shop.hbm.xml): The parser reads only the flat class, so <filter-def name=\"tenant\"> and everything it states are dropped (decision 030).",
    "Incompleteness (ShopCustomer.Email, unit Shop.hbm.xml): The type 'Shop.Infrastructure.EncryptedStringType, Shop.Infrastructure' has no family in the neutral vocabulary; its literal spelling is kept on the escape path and no family is claimed (decision 019).",
    "Loss (ShopOrder, unit Shop.hbm.xml): The parser reads only the flat class, so <filter name=\"tenant\"> and everything it states are dropped (decision 030).",
    "Loss (ShopCustomer): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Email): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Email): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Email): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductName): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.Sku): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.UnitPrice): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.IsDiscontinued): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductName): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.Sku): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.UnitPrice): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.IsDiscontinued): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.Sku): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.UnitPrice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.IsDiscontinued): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CompanyId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.OrderId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CustomerId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.PlacedAt): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.IsCancelled): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CompanyId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.OrderId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CustomerId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.PlacedAt): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.IsCancelled): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CustomerId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.PlacedAt): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.IsCancelled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CompanyId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.CompanyId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.OrderId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.LineNumber): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.ProductId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.Quantity): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.UnitPrice): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.CompanyId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.OrderId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.LineNumber): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.ProductId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.Quantity): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.UnitPrice): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.ProductId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.Quantity): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.UnitPrice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.CompanyId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.LineNumber): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Failure (query FindOrdersSince, unit OrderRepository.cs, artifact CSharpQuery): The query reads the entity 'ShopOrder', whose rows the source filters by <filter name=\"tenant\"> of its <class>, which applies whenever a session enables it, which the query representation does not carry; a query emitted without it would return rows the source leaves out; no artifact was generated.",
    "Failure (ShopCustomer.Email, query FindCustomerByEmail, unit CustomerRepository.cs, artifact CSharpQuery): The query reads the property 'ShopCustomer.Email', whose value the NHibernate type 'Shop.Infrastructure.EncryptedStringType, Shop.Infrastructure' converts between the column and the object, which the query representation does not carry; compared, ordered or returned without it, the value is the stored one, not the one the source works with; no artifact was generated.",
    "Incompleteness (query FindClearanceProducts, unit ProductRepository.cs, artifact CSharpQuery): The code hands NHibernate the named query \"ShopProduct.Clearance\" through GetNamedQuery; a named query is read where its mapping defines it, so the reference yields no query of its own.",
    "Failure (query FindClearanceProducts, unit ProductRepository.cs, artifact CSharpQuery): The query carries no instructions."
  ]
}
```
