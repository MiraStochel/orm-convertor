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
    <id name="PartyId" column="PartyId" type="Int32">
      <generator class="assigned" />
    </id>
    <discriminator column="PartyType" type="AnsiString" length="1" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <subclass name="ShopBuyer" discriminator-value="B">
      <property name="CreditLimit" column="CreditLimit" type="Decimal" precision="18" scale="2" />
    </subclass>
    <subclass name="ShopVendor" discriminator-value="V">
      <property name="SupplierSku" column="SupplierSku" type="AnsiString" length="32" />
    </subclass>
  </class>

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerNumber" column="CustomerNumber" type="Int32" not-null="true" unique="true" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <component name="ShipTo" class="ShopAddress">
      <property name="Street" column="ShipStreet" type="String" length="100" />
      <property name="City" column="ShipCity" type="String" length="50" />
    </component>
    <bag name="Orders" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="ShopOrder" />
    </bag>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" lazy="false" fetch="join" />
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true" lazy="false" fetch="join" />
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}" where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="2" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
    <set name="Tags" table="ShopProductTags" schema="{{schema}}" lazy="true">
      <key column="ProductId" />
      <element column="Tag" type="AnsiString" length="32" not-null="true" />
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
    private const string Hql = """
        select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit
        from ShopBuyer b
        """;

    public static IQuery FindBuyers(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindBuyers.hql | HqlQuery
```sql
select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit
from ShopBuyer b
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    private const string Hql = """
        select c.CustomerId as CustomerId, c.ShipTo.Street as Street
        from ShopCustomer c
        where c.ShipTo.City = :city
        """;

    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        return session.CreateQuery(Hql)
            .SetParameter("city", city, NHibernateUtil.String);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```sql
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
    private const string Hql = """
        select i.InvoiceId as InvoiceId, c.Name as Name
        from ShopInvoice i
            join i.Customer c
        """;

    public static IQuery FindInvoicesWithCustomer(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindInvoicesWithCustomer.hql | HqlQuery
```sql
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
    private const string Hql = """
        select distinct p.ProductId as ProductId, p.ProductName as ProductName
        from ShopProduct p
            join p.Tags t
        where t = :tag
        """;

    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        // Bound as Unicode, as the JDBC driver sends strings by default.
        return session.CreateQuery(Hql)
            .SetParameter("tag", tag, NHibernateUtil.String);
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```sql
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
    private const string Hql = """
        select p.ProductId as ProductId, p.ProductName as ProductName
        from ShopProduct p
        where p.UnitPrice > :minPrice
        """;

    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        // The explicit type keeps the scale of the value instead of that of the column.
        return session.CreateQuery(Hql)
            .SetParameter("minPrice", minPrice, NHibernateUtil.Decimal);
    }
}
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```sql
select p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p
where p.UnitPrice > :minPrice
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about writing speed and time estimates; it had no effect on the translation"
  ],
  "assumptions": [
    "The code was neither compiled nor run; it is written from knowledge of NHibernate 5.7.0.",
    "The private Java fields become public virtual properties with the same names. Columns that are NOT NULL map to non-nullable types, nullable columns to nullable types.",
    "The identifiers have no generator in the input, so they are mapped with the generator 'assigned'.",
    "The single-table hierarchy is mapped with a discriminator on PartyType (CHAR(1), type AnsiString) and the values B and V; ShopParty is abstract and has no discriminator value of its own.",
    "ShopInvoice.Customer refers to the unique column CustomerNumber and not to the primary key, so it is mapped with property-ref=\"CustomerNumber\".",
    "@SQLRestriction(\"IsDiscontinued = 0\") is mapped as the where attribute of the class ShopProduct, which NHibernate adds to both product queries.",
    "The VARCHAR columns SupplierSku and Tag are mapped as AnsiString. The parameter tag is bound as a Unicode string on purpose, because the Microsoft JDBC driver sends string parameters as Unicode by default, so the comparison follows the same rules as in the original application.",
    "The parameter minPrice is bound with NHibernateUtil.Decimal, without precision and scale, so that a value with more than two decimals is not rounded to the scale of the column.",
    "The many-to-one associations are eager by default in JPA, so they are mapped with lazy=\"false\" and fetch=\"join\"; the collections stay lazy. This does not affect the five queries, which select only scalar values.",
    "The List of ShopCustomer.Orders has no order column and is mapped as an inverse bag.",
    "The static class of each query carries the suffix Query, because a C# class cannot have a method with its own name; the methods are named after the JPQL files."
  ]
}
```