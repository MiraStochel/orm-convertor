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
        SELECT o.OrderId AS OrderId
        FROM {{schema}}.Orders AS o
        """).ToList();
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT o.OrderId AS OrderId
FROM {{schema}}.Orders AS o
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (unit ShopContext.cs, artifact CSharp): The class 'ShopContext' is the EF Core context, not an entity; its DbSet properties and OnModelCreating are read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (Address): [Owned] makes Address a value type of the entities holding it, not an entity; the intermediate representation carries only flat classes (excluded area 2), so the class is not translated and the properties typed by it leave with it (decision 177).",
    "Loss (Order.ShipTo): The type 'Address' of the property is a value type of the source, which the intermediate representation does not carry (excluded area 2); the property is left out of the entity (decision 177).",
    "Loss (Customer): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.City): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.CustomerId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.City): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.CustomerId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.Total): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.OrderId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.Total): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.Buyer): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.Payer): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (query FindOrderBuyers, unit FindOrderBuyers.query.cs, artifact CSharpQuery): The projected expression 'o.Buyer.Name' uses 'o.Buyer' in the path 'o.Buyer.Name', whose relation to 'Customer' states no foreign key columns and the database catalog supplied none, so the implicit join could not be derived, and was dropped.",
    "Incompleteness (Order.Buyer, query FindOrderBuyers, unit FindOrderBuyers.query.cs): The catalog holds 2 foreign keys from '{{schema}}.Orders' to '{{schema}}.Customers' (FK_Orders_Customers_BuyerCustomerId, FK_Orders_Customers_PayerCustomerId) and nothing in the source says which of them the relation 'Buyer' of 'Order' towards 'Customer' goes over, so none was supplied (decision 262).",
    "Failure (query FindOrdersPaidBy, unit FindOrdersPaidBy.query.cs, artifact CSharpQuery): The predicate 'o.Payer.Name == name' uses 'o.Payer' in the path 'o.Payer.Name', whose relation to 'Customer' states no foreign key columns and the database catalog supplied none, so the implicit join could not be derived, and a query emitted without its filter would return different rows; no artifact was generated.",
    "Incompleteness (Order.Payer, query FindOrdersPaidBy, unit FindOrdersPaidBy.query.cs): The catalog holds 2 foreign keys from '{{schema}}.Orders' to '{{schema}}.Customers' (FK_Orders_Customers_BuyerCustomerId, FK_Orders_Customers_PayerCustomerId) and nothing in the source says which of them the relation 'Payer' of 'Order' towards 'Customer' goes over, so none was supplied (decision 262).",
    "Failure (query FindOrdersShippedTo, unit FindOrdersShippedTo.query.cs, artifact CSharpQuery): The predicate 'o.ShipTo.City == city' uses a construct the condition tree cannot carry, and a query emitted without its filter would return different rows; no artifact was generated.",
    "Loss (query FindOrdersShippedTo, unit FindOrdersShippedTo.query.cs, artifact CSharpQuery): The projected expression 'o.ShipTo.Street' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Failure (Customer.Label, query FindCustomerLabels, unit FindCustomerLabels.query.cs, artifact CSharpQuery): The query names 'Customer.Label', a member the entity does not carry in the model: it is mapped by code of the class: it is a computed property without a setter, which no framework maps to a column. The entity has no column of that name, and a query emitted over it would name a column no table has; no artifact was generated."
  ]
}
```
