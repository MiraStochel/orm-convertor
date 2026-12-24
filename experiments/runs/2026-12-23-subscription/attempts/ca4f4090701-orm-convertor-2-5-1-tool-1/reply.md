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

FILE: Payment.cs | CSharpEntity
```csharp
namespace Shop;

public class Payment
{
    public int PaymentId { get; set; }

    public int CustomerId { get; set; }

    public decimal Amount { get; set; }

    public DateTime PaidAt { get; set; }

}
```

FILE: CardPayment.cs | CSharpEntity
```csharp
namespace Shop;

public class CardPayment
{
    public string CardLast4 { get; set; }

}
```

FILE: BankTransfer.cs | CSharpEntity
```csharp
namespace Shop;

public class BankTransfer
{
    public string Iban { get; set; }

}
```

FILE: FindPremiumProductsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
public static List<ShopProduct> FindPremiumProducts(IDbConnection connection, decimal PricingPolicy_PremiumThreshold)
{
    return connection.Query<ShopProduct>(
        """
        SELECT *
        FROM {{schema}}.ShopProducts AS p
        WHERE p.IsDiscontinued = 0 AND p.UnitPrice >= @PricingPolicy_PremiumThreshold
        """, new { PricingPolicy_PremiumThreshold }).ToList();
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0 AND p.UnitPrice >= @PricingPolicy_PremiumThreshold
```

FILE: FindDiscontinuedProductsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
{
    return connection.Query<ShopProduct>(
        """
        SELECT *
        FROM {{schema}}.ShopProducts AS p
        WHERE p.IsDiscontinued = 1
        """).ToList();
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 1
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
    "Incompleteness (ShopCustomer, unit Shop.cs, artifact CSharpEntity): The model of the entity may be completed by a configuration the input does not hold - the source states ApplyConfigurationsFromAssembly in 'ShopContext', which applies every configuration of the application's assembly, and the input holds none for the entity -, so the mapping carries what the input states, and a query over the entity is refused (decision 251).",
    "Incompleteness (Payment, unit Shop.cs, artifact CSharpEntity): The model of the entity may be completed by a configuration the input does not hold - the source states ApplyConfigurationsFromAssembly in 'ShopContext', which applies every configuration of the application's assembly, and the input holds none for the entity -, so the mapping carries what the input states, and a query over the entity is refused (decision 251).",
    "Incompleteness (CardPayment, unit Shop.cs, artifact CSharpEntity): The model of the entity may be completed by a configuration the input does not hold - the source states ApplyConfigurationsFromAssembly in 'ShopContext', which applies every configuration of the application's assembly, and the input holds none for the entity -, so the mapping carries what the input states, and a query over the entity is refused (decision 251).",
    "Incompleteness (BankTransfer, unit Shop.cs, artifact CSharpEntity): The model of the entity may be completed by a configuration the input does not hold - the source states ApplyConfigurationsFromAssembly in 'ShopContext', which applies every configuration of the application's assembly, and the input holds none for the entity -, so the mapping carries what the input states, and a query over the entity is refused (decision 251).",
    "Loss (unit ShopContext.cs, artifact CSharp): The class 'ShopContext' is the EF Core context, not an entity; its DbSet properties and OnModelCreating are read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (unit ShopProductConfiguration.cs, artifact CSharp): The class 'ShopProductConfiguration' is an EF Core entity type configuration, not an entity; its Configure method is read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (CardPayment): The class CardPayment derives from Payment, which is an entity of this conversion, so the source maps a hierarchy over the two. The intermediate representation has no place for inheritance (decision 048), so both are translated as unrelated entities: what the base declares reaches the target on the base entity alone, and a target that would map the hierarchy by convention - one table for the whole hierarchy - is given nothing to map.",
    "Loss (BankTransfer): The class BankTransfer derives from Payment, which is an entity of this conversion, so the source maps a hierarchy over the two. The intermediate representation has no place for inheritance (decision 048), so both are translated as unrelated entities: what the base declares reaches the target on the base entity alone, and a target that would map the hierarchy by convention - one table for the whole hierarchy - is given nothing to map.",
    "Loss (ShopCustomer): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Email): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.Sku): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.Sku): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.UnitPrice): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.Sku): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.UnitPrice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.IsDiscontinued): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment.PaymentId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment.CustomerId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment.Amount): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment.PaidAt): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Payment.PaymentId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CardPayment): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CardPayment): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (CardPayment.CardLast4): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (BankTransfer): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (BankTransfer): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (BankTransfer.Iban): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Failure (query FindCardPayments, unit FindCardPayments.query.cs, artifact CSharpQuery): The query reads the entity 'CardPayment', whose rows the source reads through the hierarchy the source maps over it and its base class 'Payment', which the query representation does not carry; the table the entity would be read from as a flat class holds other rows, or does not exist; no artifact was generated.",
    "Failure (query FindCustomersByName, unit FindCustomersByName.query.cs, artifact CSharpQuery): The query reads the entity 'ShopCustomer', whose model the source may complete by a configuration the input does not hold (ApplyConfigurationsFromAssembly in 'ShopContext', which applies every configuration of the application's assembly, and the input holds none for the entity); what it states - the table, a column, a filter, a conversion - may make the source return other rows than the model read here; no artifact was generated.",
    "Failure (query FindProductPage, unit FindProductPage.query.cs, artifact CSharpQuery): The query calls Page(), a step the reading does not know, so it cannot tell whether an artifact without it would return other rows; no artifact was generated.",
    "Failure (query FindPaymentsOfCustomer, unit FindPaymentsOfCustomer.query.cs, artifact CSharpQuery): The query reads the entity 'Payment', whose model the source may complete by a configuration the input does not hold (ApplyConfigurationsFromAssembly in 'ShopContext', which applies every configuration of the application's assembly, and the input holds none for the entity); what it states - the table, a column, a filter, a conversion - may make the source return other rows than the model read here; no artifact was generated.",
    "Failure (query FindCustomerIdsByEmail, unit FindCustomerIdsByEmail.query.cs, artifact CSharpQuery): The query reads the entity 'ShopCustomer', whose model the source may complete by a configuration the input does not hold (ApplyConfigurationsFromAssembly in 'ShopContext', which applies every configuration of the application's assembly, and the input holds none for the entity); what it states - the table, a column, a filter, a conversion - may make the source return other rows than the model read here; no artifact was generated."
  ]
}
```
