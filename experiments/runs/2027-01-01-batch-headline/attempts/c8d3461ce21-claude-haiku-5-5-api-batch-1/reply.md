FILE: ShopParty.cs | CSharpEntity
```csharp
namespace Shop;

public abstract class ShopParty
{
    public virtual int PartyId { get; set; }

    public virtual string Name { get; set; } = null!;
}
```

FILE: ShopBuyer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopBuyer : ShopParty
{
    public virtual decimal? CreditLimit { get; set; }
}
```

FILE: ShopVendor.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopVendor : ShopParty
{
    public virtual string? SupplierSku { get; set; }
}
```

FILE: ShopAddress.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopAddress
{
    public virtual string? Street { get; set; }

    public virtual string? City { get; set; }
}
```

FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }

    public virtual int CustomerNumber { get; set; }

    public virtual string Name { get; set; } = null!;

    public virtual ShopAddress? ShipTo { get; set; }

    public virtual IList<ShopOrder> Orders { get; set; } = new List<ShopOrder>();
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public virtual int OrderId { get; set; }

    public virtual ShopCustomer Customer { get; set; } = null!;

    public virtual decimal Amount { get; set; }

    public virtual bool IsCancelled { get; set; }
}
```

FILE: ShopInvoice.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopInvoice
{
    public virtual int InvoiceId { get; set; }

    public virtual ShopCustomer Customer { get; set; } = null!;

    public virtual decimal Amount { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Shop;

public class ShopProduct
{
    public virtual int ProductId { get; set; }

    public virtual string ProductName { get; set; } = null!;

    public virtual decimal UnitPrice { get; set; }

    public virtual bool IsDiscontinued { get; set; }

    public virtual ISet<string> Tags { get; set; } = new HashSet<string>();
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopParty" table="ShopParties" schema="{{schema}}" abstract="true">
    <id name="PartyId" column="PartyId">
      <generator class="assigned" />
    </id>
    <discriminator column="PartyType" type="string" />
    <property name="Name" column="Name" length="100" not-null="true" />

    <subclass name="ShopBuyer" discriminator-value="B">
      <property name="CreditLimit" column="CreditLimit" precision="18" scale="2" />
    </subclass>

    <subclass name="ShopVendor" discriminator-value="V">
      <property name="SupplierSku" column="SupplierSku" type="AnsiString" length="32" />
    </subclass>
  </class>

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="CustomerNumber" column="CustomerNumber" not-null="true" unique="true" />
    <property name="Name" column="Name" length="100" not-null="true" />
    <component name="ShipTo" class="ShopAddress">
      <property name="Street" column="ShipStreet" length="100" />
      <property name="City" column="ShipCity" length="50" />
    </component>
    <bag name="Orders" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="ShopOrder" />
    </bag>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <id name="OrderId" column="OrderId">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" />
    <property name="Amount" column="Amount" precision="18" scale="2" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true" />
    <property name="Amount" column="Amount" precision="18" scale="2" not-null="true" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}" where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" length="100" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" precision="18" scale="2" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
    <set name="Tags" table="ShopProductTags" schema="{{schema}}">
      <key column="ProductId" />
      <element column="Tag" type="AnsiString" length="32" />
    </set>
  </class>

</hibernate-mapping>
```

FILE: FindBuyers.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindBuyersQuery
{
    public static IQuery FindBuyers(ISession session)
    {
        const string hql = """
            select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit
            from ShopBuyer b
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindBuyers.hql | HqlQuery
```hql
select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit
from ShopBuyer b
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        const string hql = """
            select c.CustomerId as CustomerId, c.ShipTo.Street as Street
            from ShopCustomer c
            where c.ShipTo.City = :city
            """;
        return session.CreateQuery(hql).SetParameter("city", city);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```hql
select c.CustomerId as CustomerId, c.ShipTo.Street as Street
from ShopCustomer c
where c.ShipTo.City = :city
```

FILE: FindInvoicesWithCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoicesWithCustomerQuery
{
    public static IQuery FindInvoicesWithCustomer(ISession session)
    {
        const string hql = """
            select i.InvoiceId as InvoiceId, c.Name as Name
            from ShopInvoice i
                join i.Customer c
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInvoicesWithCustomer.hql | HqlQuery
```hql
select i.InvoiceId as InvoiceId, c.Name as Name
from ShopInvoice i
    join i.Customer c
```

FILE: FindProductsTagged.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsTaggedQuery
{
    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        const string hql = """
            select distinct p.ProductId as ProductId, p.ProductName as ProductName
            from ShopProduct p
                join p.Tags t
            where t = :tag
            """;
        return session.CreateQuery(hql).SetParameter("tag", tag);
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```hql
select distinct p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p
    join p.Tags t
where t = :tag
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        const string hql = """
            select p.ProductId as ProductId, p.ProductName as ProductName
            from ShopProduct p
            where p.UnitPrice > :minPrice
            """;
        return session.CreateQuery(hql).SetParameter("minPrice", minPrice);
    }
}
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```hql
select p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p
where p.UnitPrice > :minPrice
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not determined)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All queries are translated as HQL, so there are no CSharpLinqQuery or SqlQuery files. Each query method is in a static class named <MethodName>Query, because a class cannot share the name of its method.",
    "Each .cs query file embeds the HQL text as a raw string literal, identical to the matching .hql file, and returns session.CreateQuery(hql) with its parameter set via SetParameter.",
    "Entity classes are in namespace Shop. The mapping document sets namespace=\"Shop\" on hibernate-mapping, so class names resolve to Shop.* with no assembly attribute, and HQL names such as ShopBuyer are auto-imported.",
    "ShopParty is mapped as an abstract single-table root with discriminator column PartyType (type string, read from CHAR(1)). ShopBuyer uses discriminator 'B' and ShopVendor uses 'V'. Subclass columns CreditLimit and SupplierSku are nullable, as single-table mapping requires.",
    "Java Integer ids and columns are mapped to int. Nullable DECIMAL and NVARCHAR columns are mapped to nullable C# types (decimal?, string?). Non-null reference properties are initialised with null! so the nullable build has no warnings.",
    "The Java Serializable interface on ShopCustomer has no counterpart in the translation and is dropped, since the entity files carry no attributes and .NET has no Serializable interface.",
    "ShopCustomer.ShipTo is a component (ShopAddress) over ShipStreet and ShipCity. The HQL paths c.ShipTo.City and c.ShipTo.Street are assumed to be supported for component properties in both where and select clauses.",
    "ShopCustomer.Orders is an inverse bag keyed on CustomerId, lazy by default, as mappedBy implies. It is not used by any query.",
    "ShopOrder.Customer is a non-optional many-to-one on CustomerId. ShopInvoice.Customer is a non-optional many-to-one on CustomerNumber with property-ref=\"CustomerNumber\", matching the referenced column of ShopCustomers.",
    "The class-level @SQLRestriction(\"IsDiscontinued = 0\") is mapped as the class where attribute, unqualified, on ShopProduct. It is assumed to apply to HQL queries over ShopProduct and to its loads. The restriction is not qualified with an alias, since no other table in the generated queries has an IsDiscontinued column.",
    "The Tags element collection is a set in table ShopProductTags (schema {{schema}}), keyed on ProductId, with element column Tag typed AnsiString (VARCHAR) and length 32. It is an ISet<string>, initialised with an empty HashSet.",
    "The join p.Tags t with the where clause t = :tag relies on NHibernate accepting an element alias of a value collection in the where clause. This is assumed, and it is the least certain part of the translation.",
    "The tag and city parameters are bound as strings and minPrice as decimal, using the generic SetParameter overloads, so the parameter types follow the mapped property types.",
    "The 'as' aliases in the select lists are accepted by NHibernate's HQL grammar and are kept, so the result object[] carries the same values in the same order as the JPQL.",
    "The mapping's unique=\"true\" on CustomerNumber and precision/scale attributes are metadata only. The caller creates no schema, so they do not affect the rows returned.",
    "No session factory, configuration or connection string is included, as required. The caller sets the dialect and driver."
  ]
}
```