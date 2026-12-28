FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public int OrderId { get; set; }

    public decimal Total { get; set; }

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

}
```

FILE: FindOrderBuyersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
public static List<dynamic> FindOrderBuyers(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT o.[OrderId] AS [OrderId], c.[Name] AS [BuyerName]
        FROM [{{schema}}].[Orders] AS o
        LEFT JOIN [{{schema}}].[Customers] AS c ON o.[BuyerCustomerId] = c.[CustomerId]
        """).ToList();
}
}
```

FILE: FindOrdersPaidByQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPaidByQuery
{
public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string? name)
{
    return connection.Query(
        """
        SELECT o.[OrderId] AS [OrderId], o.[Total] AS [Total]
        FROM [{{schema}}].[Orders] AS o
        INNER JOIN [{{schema}}].[Customers] AS c ON o.[PayerCustomerId] = c.[CustomerId]
        WHERE c.[Name] = @name
        """,
        new { name }).ToList();
}
}
```

FILE: FindOrdersShippedToQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersShippedToQuery
{
public static List<dynamic> FindOrdersShippedTo(IDbConnection connection, string? city)
{
    return connection.Query(
        """
        SELECT o.[OrderId] AS [OrderId], o.[ShipTo_Street] AS [Street]
        FROM [{{schema}}].[Orders] AS o
        WHERE o.[ShipTo_City] = @city OR (o.[ShipTo_City] IS NULL AND @city IS NULL)
        """,
        new { city }).ToList();
}
}
```

FILE: FindCustomerLabelsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerLabelsQuery
{
public static List<dynamic> FindCustomerLabels(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT c.[CustomerId] AS [CustomerId],
               c.[Name] + N' (' + COALESCE(c.[City], N'') + N')' AS [Label]
        FROM [{{schema}}].[Customers] AS c
        """).ToList();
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
    "The interface supplied an account context holding the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model identity); it was ignored except for the model name reported above."
  ],
  "assumptions": [
    "FindOrderBuyers (corrected): the program's query dropped BuyerName and so did not return the rows of the source. By EF Core convention the optional navigation Order.Buyer goes over the shadow foreign key BuyerCustomerId (navigation name + principal key name), which is the nullable column Orders.BuyerCustomerId with the constraint FK_Orders_Customers_BuyerCustomerId. The query now LEFT JOINs Customers on it and returns OrderId and BuyerName, with BuyerName NULL for an order without a buyer, as EF Core returns it.",
    "FindOrdersPaidBy (written): by the same convention the required navigation Order.Payer goes over PayerCustomerId (NOT NULL, FK_Orders_Customers_PayerCustomerId), so the query INNER JOINs Customers on it and filters on Customers.Name = @name. A null name returns no rows, as in the source, because Name is NOT NULL.",
    "FindOrdersShippedTo (written): Address is an owned type that EF Core maps into the Orders table as the columns ShipTo_Street and ShipTo_City, which the given table definition confirms. The projection member o.ShipTo.Street is returned under the name Street. The filter reproduces the C# null semantics of EF Core: a null city matches the rows whose ShipTo_City IS NULL.",
    "FindCustomerLabels (written): Customer.Label is an unmapped computed property that EF Core evaluates on the client in the final projection as Name + \" (\" + City + \")\", where a null City concatenates as an empty string. The query computes the same string in T-SQL with COALESCE(City, N''), and returns the columns CustomerId and Label.",
    "The input, together with the given table definitions and the EF Core conventions, holds what every query needs; no query lacks information.",
    "The string parameters name and city are declared as string? so that a null argument compiles without a warning; the parameter names are those of the source. Dapper sends them as nvarchar(4000), which compares with the NVARCHAR columns under the database collation as the EF Core parameters do.",
    "Query files, classes and methods follow the naming of the program's translation, which compiled and was called: file <Query>Query.cs, static class <Query>Query, method <Query>.",
    "The program's file SqlQuery.sql with the role SqlQuery is not carried over: the task's form allows only the roles CSharpEntity and CSharpQuery with the extension .cs, and the SQL text of every query stands in its query file.",
    "Schema, table and column names are written in brackets, with {{schema}} as the schema of every table. No ORDER BY is added, since the source queries state none.",
    "The entity classes Customer and Order are left as the program wrote them, because no query needs a change: the computed property Customer.Label, the owned class Address and the property Order.ShipTo are not carried into the entity classes; their columns are read directly in the SQL of FindCustomerLabels and FindOrdersShippedTo.",
    "ShopContext is the EF Core context and not an entity, so it has no counterpart in the Dapper translation; its default schema is written as {{schema}} in every SQL text.",
    "Lengths, precision, nullability, primary keys and table and schema names of the source mapping have no place in plain Dapper classes; they stay in the existing tables and are not recorded in the output."
  ]
}
```