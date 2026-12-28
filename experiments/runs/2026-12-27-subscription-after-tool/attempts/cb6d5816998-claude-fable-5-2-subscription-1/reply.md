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

FILE: FindOrdersSinceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
{
    var parameters = new DynamicParameters();
    parameters.Add("since", since, DbType.DateTime2);
    return connection.Query<ShopOrder>(
        """
        SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.PlacedAt >= @since
        """, parameters).ToList();
}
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

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Interface-supplied context naming the e-mail address of the user: ignored, not used and not reproduced here.",
    "Interface-supplied environment description (working directory, platform, shell, operating system version, current date) and agent instructions: ignored, not used for the translation.",
    "Record of the program, kept as it wrote it: database catalog: Unused"
  ],
  "assumptions": [
    "FindOrdersSince (written here; the program held no query for it): the class ShopOrder carries <filter name=\"tenant\" condition=\"CompanyId = :companyId\">. An NHibernate filter restricts rows only in a session that enabled it with EnableFilter(\"tenant\") and set companyId. The input shows no such call - the repository receives its session from outside - and the method the task prescribes takes only 'since', no companyId. The input therefore does not hold whether the source session filters by tenant, nor by which companyId. Decision: the filter is taken as not enabled, which is the NHibernate default, so the query returns the orders of all companies with PlacedAt >= @since. If the source session does enable the filter, this query returns rows the source leaves out, and the predicate o.CompanyId = @companyId with the session's value has to be added.",
    "FindOrdersSince: the parameter 'since' is sent as DbType.DateTime2 through DynamicParameters instead of Dapper's default DbType.DateTime. NHibernate 5.7 binds the mapping type DateTime as datetime2 under its SQL Server 2008 and later dialects; a datetime parameter would be rounded to 1/300 of a second and would move the boundary of the comparison with the DATETIME2(3) column. Assumes the source runs with such a dialect.",
    "FindCustomerByEmail: not written, because the input does not hold what the query needs. ShopCustomer.Email is mapped with the custom type 'Shop.Infrastructure.EncryptedStringType, Shop.Infrastructure', whose code (algorithm, key, encoding, deterministic or not) is not in the input. The source passes the parameter 'email' through that type before comparing it with the column, and converts the column back when it returns the row. A Dapper query with c.Email = @email that returns the column would compare and return the stored value, so it would give other rows and other Email values than the source. No file was generated rather than a query known to differ; writing it needs the implementation of the type.",
    "FindClearanceProducts: not written, because the input does not hold what the query needs. The method runs the named query \"ShopProduct.Clearance\", and no input file defines it: Shop.hbm.xml holds no <query> or <sql-query> element. Only the parameter 'maxPrice' is known; the conditions and any ordering of the query are not, and they were not invented. Writing it needs the mapping that defines the named query.",
    "The program's files SqlQuery.sql, SqlQuery2.sql and SqlQuery3.sql (role SqlQuery) are left out: the task allows only the roles CSharpEntity and CSharpQuery, with file names ending in .cs. The SQL text of each stands unchanged inside its query file.",
    "FindOrderLines, FindCustomerNames and FindProductsAbovePrice are kept exactly as the program wrote them. Judged from the input they return the same rows as the source: none of them reads the filtered class ShopOrder, and FindCustomerNames reads only CustomerId and Name, not the Email column with the custom type. This is a judgement from the input; no rows were compared.",
    "FindProductsAbovePrice: Dapper sends 'minPrice' with the scale of the value, NHibernate sends decimal parameters with a fixed default precision and scale. The comparison is assumed identical for values with no more decimal places than the 4 of the column UnitPrice.",
    "The entity classes are kept as the program wrote them, without 'virtual' and without the Equals and GetHashCode overrides of the input; no query needs them. Their non-nullable string properties give nullable warnings, not errors. ShopCustomer.Email would hold the stored column value if read with Dapper; no query in this translation returns ShopCustomer rows.",
    "No query of the source has an ORDER BY and none was added; the order of the rows is unspecified on both sides.",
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
    "Failure (ShopCustomer.Email, query FindCustomerByEmail, unit CustomerRepository.cs, artifact CSharpQuery): The query reads the property 'ShopCustomer.Email', whose value the NHibernate type 'Shop.Infrastructure.EncryptedStringType, Shop.Infrastructure' converts between the column and the object, which the query representation does not carry; compared, ordered or returned without it, the value is the stored one, not the one the source works with; no artifact was generated.",
    "Incompleteness (query FindClearanceProducts, unit ProductRepository.cs, artifact CSharpQuery): The code hands NHibernate the named query \"ShopProduct.Clearance\" through GetNamedQuery; a named query is read where its mapping defines it, so the reference yields no query of its own.",
    "Failure (query FindClearanceProducts, unit ProductRepository.cs, artifact CSharpQuery): The query carries no instructions."
  ]
}
```