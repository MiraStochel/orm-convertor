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
        SELECT o.OrderId AS OrderId, b.Name AS BuyerName
        FROM {{schema}}.Orders AS o
        LEFT JOIN {{schema}}.Customers AS b ON o.BuyerCustomerId = b.CustomerId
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
public static List<dynamic> FindOrdersPaidBy(IDbConnection connection, string name)
{
    return connection.Query(
        """
        SELECT o.OrderId AS OrderId, o.Total AS Total
        FROM {{schema}}.Orders AS o
        INNER JOIN {{schema}}.Customers AS p ON o.PayerCustomerId = p.CustomerId
        WHERE p.Name = @name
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
        SELECT o.OrderId AS OrderId, o.ShipTo_Street AS Street
        FROM {{schema}}.Orders AS o
        WHERE o.ShipTo_City = @city OR (@city IS NULL AND o.ShipTo_City IS NULL)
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
        SELECT c.CustomerId AS CustomerId, c.Name + N' (' + COALESCE(c.City, N'') + N')' AS Label
        FROM {{schema}}.Customers AS c
        """).ToList();
}
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address; it was ignored.",
    "The interface supplied environment details (working directory, platform, shell, operating system, current date) and general instructions for an agent; they were not used for the translation."
  ],
  "assumptions": [
    "FindOrderBuyers: by the EF Core convention for shadow foreign keys (navigation name + principal key name), Order.Buyer goes over the column BuyerCustomerId. The navigation is optional, so the join is a LEFT JOIN and BuyerName is NULL for an order without a buyer. The program's version lacked the BuyerName column and was corrected.",
    "FindOrdersPaidBy: by the same convention, Order.Payer goes over the column PayerCustomerId. The navigation is required and the column is NOT NULL, so the join is an INNER JOIN. Customers.Name is NOT NULL, so a null name returns no rows, as in the source.",
    "FindOrdersShippedTo: the owned type Address is stored in the table Orders in the columns ShipTo_Street and ShipTo_City. EF Core compares with C# null semantics, so a null city matches the rows whose ShipTo_City is NULL; the SQL states this explicitly and the parameter is declared as string?.",
    "FindCustomerLabels: Label is an unmapped computed property that EF Core evaluates on the client in the final projection. C# string concatenation treats a null City as an empty string, so the SQL uses COALESCE(c.City, N'') and a customer without a city gets the label 'Name ()'.",
    "None of the source queries states an order, so none of the translated queries has an ORDER BY and the order of the rows is not defined.",
    "The entity classes stay as the program wrote them. Order has no ShipTo property, there is no Address class and Customer has no Label property; no query needs them, because every query returns dynamic rows and reads the columns in its SQL.",
    "ShopContext is configuration of EF Core and has no counterpart in Dapper; its default schema is written in every SQL text.",
    "The program's file SqlQuery.sql with the role SqlQuery was left out: the form of the answer allows only the roles CSharpEntity and CSharpQuery, and the file only repeated the incomplete SQL text of FindOrderBuyers.",
    "The code was not compiled or run."
  ]
}
```