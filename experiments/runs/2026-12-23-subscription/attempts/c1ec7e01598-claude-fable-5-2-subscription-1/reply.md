FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Shop;

public abstract class ShopParty
{
    public virtual int PartyId { get; set; }
    public virtual string Name { get; set; } = null!;
}

public class ShopBuyer : ShopParty
{
    public virtual decimal? CreditLimit { get; set; }
}

public class ShopVendor : ShopParty
{
    public virtual string? SupplierSku { get; set; }
}

public class ShopAddress
{
    public virtual string? Street { get; set; }
    public virtual string? City { get; set; }
}

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual int CustomerNumber { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual ShopAddress? ShipTo { get; set; }
    public virtual IList<ShopOrder> Orders { get; set; } = new List<ShopOrder>();
}

public class ShopOrder
{
    public virtual int OrderId { get; set; }
    public virtual ShopCustomer Customer { get; set; } = null!;
    public virtual decimal Amount { get; set; }
    public virtual bool IsCancelled { get; set; }
}

public class ShopInvoice
{
    public virtual int InvoiceId { get; set; }
    public virtual ShopCustomer Customer { get; set; } = null!;
    public virtual decimal Amount { get; set; }
}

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
    <discriminator column="PartyType" type="String" />
    <property name="Name" column="Name" type="String" not-null="true" />
    <subclass name="ShopBuyer" discriminator-value="B">
      <property name="CreditLimit" column="CreditLimit" type="Decimal" />
    </subclass>
    <subclass name="ShopVendor" discriminator-value="V">
      <property name="SupplierSku" column="SupplierSku" type="AnsiString" />
    </subclass>
  </class>
  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerNumber" column="CustomerNumber" type="Int32" not-null="true" unique="true" />
    <property name="Name" column="Name" type="String" not-null="true" />
    <component name="ShipTo" class="ShopAddress">
      <property name="Street" column="ShipStreet" type="String" />
      <property name="City" column="ShipCity" type="String" />
    </component>
    <bag name="Orders" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="ShopOrder" />
    </bag>
  </class>
  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" />
    <property name="Amount" column="Amount" type="Decimal" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>
  <class name="ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true" />
    <property name="Amount" column="Amount" type="Decimal" not-null="true" />
  </class>
  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}" where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
    <set name="Tags" table="ShopProductTags" schema="{{schema}}">
      <key column="ProductId" />
      <element column="Tag" type="AnsiString" not-null="true" />
    </set>
  </class>
</hibernate-mapping>
```

FILE: FindBuyersQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindBuyersQuery
{
    public static IQuery FindBuyers(ISession session)
    {
        return session.CreateQuery(
            "select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit "
            + "from ShopBuyer b");
    }
}
```

FILE: FindBuyers.hql | HqlQuery
```hql
select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit
from ShopBuyer b
```

FILE: FindCustomersInCityQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        return session.CreateQuery(
            "select c.CustomerId as CustomerId, c.ShipTo.Street as Street "
            + "from ShopCustomer c "
            + "where c.ShipTo.City = :city")
            .SetString("city", city);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```hql
select c.CustomerId as CustomerId, c.ShipTo.Street as Street
from ShopCustomer c
where c.ShipTo.City = :city
```

FILE: FindInvoicesWithCustomerQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoicesWithCustomerQuery
{
    public static IQuery FindInvoicesWithCustomer(ISession session)
    {
        return session.CreateQuery(
            "select i.InvoiceId as InvoiceId, c.Name as Name "
            + "from ShopInvoice i "
            + "inner join i.Customer c");
    }
}
```

FILE: FindInvoicesWithCustomer.hql | HqlQuery
```hql
select i.InvoiceId as InvoiceId, c.Name as Name
from ShopInvoice i
inner join i.Customer c
```

FILE: FindProductsTaggedQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsTaggedQuery
{
    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        return session.CreateQuery(
            "select distinct p.ProductId as ProductId, p.ProductName as ProductName "
            + "from ShopProduct p "
            + "where :tag in elements(p.Tags)")
            .SetString("tag", tag);
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```hql
select distinct p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p
where :tag in elements(p.Tags)
```

FILE: FindProductsAbovePriceQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        return session.CreateQuery(
            "select p.ProductId as ProductId, p.ProductName as ProductName "
            + "from ShopProduct p "
            + "where p.UnitPrice > :minPrice")
            .SetDecimal("minPrice", minPrice);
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's account e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of NHibernate 5.x and was not verified against 5.7.0.",
    "FindProductsTagged: the JPQL join over the element collection (join p.Tags t where t = :tag) is written as ':tag in elements(p.Tags)'. I was not sure NHibernate's HQL binds a parameter compared with the alias of a value collection correctly. Together with 'select distinct' over ProductId and ProductName, the correlated subquery returns the same rows as the join.",
    "The @SQLRestriction(\"IsDiscontinued = 0\") of ShopProduct is mapped as the class attribute where=\"IsDiscontinued = 0\", which NHibernate applies to every HQL query over ShopProduct.",
    "The single-table inheritance of ShopParty is mapped with a <discriminator> on column PartyType and <subclass> elements with the values 'B' and 'V'; the abstract root has no discriminator value of its own, as in the input.",
    "ShopInvoice.Customer references the unique, non-key column CustomerNumber and is mapped with property-ref=\"CustomerNumber\", so the join is on ShopInvoices.CustomerNumber = ShopCustomers.CustomerNumber.",
    "String parameters are bound with SetString (NVARCHAR), also for the VARCHAR column Tag, on the assumption that the Hibernate side uses the Microsoft JDBC driver's default sendStringParametersAsUnicode=true.",
    "The decimal parameter minPrice is bound with SetDecimal, so it takes the driver's default decimal precision and scale (28,10 as I recall) rather than the column's (18,2). I assume values of minPrice have no more decimal places than that default scale.",
    "Precision, scale and length attributes are left out of the mapping: they matter only for DDL, which is not generated, and leaving them out keeps parameters from being narrowed to the column's precision.",
    "java.lang.Integer maps to Int32, BigDecimal to System.Decimal, boolean to Boolean; I assume the caller's comparison treats these as equal values.",
    "Nullable columns are mapped to nullable C# properties (decimal? CreditLimit, string? SupplierSku, string? Street, string? City).",
    "The fetch defaults of NHibernate (lazy many-to-one, lazy collections) are kept; Hibernate's eager @ManyToOne is not reproduced, because every query selects scalar values only and the fetch plan does not change the rows.",
    "ShopCustomer implements Serializable in the input; no [Serializable] attribute was added, because NHibernate does not need it for property-ref and the task asks for classes without attributes.",
    "The fields of the input have no accessors; they are translated to public virtual auto-properties of the same names.",
    "The query methods are placed in static classes named <QueryName>Query, in files named <QueryName>Query.cs, following the example.",
    "Rows are returned in no defined order, since no query has an ORDER BY; I assume the caller compares them independently of order."
  ]
}
```