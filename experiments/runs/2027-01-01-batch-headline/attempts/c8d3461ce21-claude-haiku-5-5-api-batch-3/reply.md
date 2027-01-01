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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopParty" table="ShopParties" schema="{{schema}}" abstract="true">
    <id name="PartyId" column="PartyId" type="int">
      <generator class="assigned" />
    </id>
    <discriminator column="PartyType" type="string" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <subclass name="Shop.ShopBuyer" discriminator-value="B">
      <property name="CreditLimit" column="CreditLimit" type="decimal" precision="18" scale="2" />
    </subclass>
    <subclass name="Shop.ShopVendor" discriminator-value="V">
      <property name="SupplierSku" column="SupplierSku" type="string" length="32" />
    </subclass>
  </class>

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="CustomerNumber" column="CustomerNumber" type="int" not-null="true" unique="true" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <component name="ShipTo" class="Shop.ShopAddress">
      <property name="Street" column="ShipStreet" type="string" length="100" />
      <property name="City" column="ShipCity" type="string" length="50" />
    </component>
    <bag name="Orders" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Shop.ShopOrder" />
    </bag>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="int">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId" not-null="true" />
    <property name="Amount" column="Amount" type="decimal" precision="18" scale="2" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId" type="int">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true" />
    <property name="Amount" column="Amount" type="decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}" where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="18" scale="2" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
    <set name="Tags" table="ShopProductTags" schema="{{schema}}">
      <key column="ProductId" />
      <element column="Tag" type="string" length="32" />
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
        string hql = @"select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit
from Shop.ShopBuyer b";
        return session.CreateQuery(hql);
    }
}
```
FILE: FindBuyers.hql | HqlQuery
```text
select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit
from Shop.ShopBuyer b
```
FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        string hql = @"select c.CustomerId as CustomerId, c.ShipTo.Street as Street
from Shop.ShopCustomer c
where c.ShipTo.City = :city";
        return session.CreateQuery(hql).SetParameter("city", city);
    }
}
```
FILE: FindCustomersInCity.hql | HqlQuery
```text
select c.CustomerId as CustomerId, c.ShipTo.Street as Street
from Shop.ShopCustomer c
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
        string hql = @"select i.InvoiceId as InvoiceId, c.Name as Name
from Shop.ShopInvoice i
    join i.Customer c";
        return session.CreateQuery(hql);
    }
}
```
FILE: FindInvoicesWithCustomer.hql | HqlQuery
```text
select i.InvoiceId as InvoiceId, c.Name as Name
from Shop.ShopInvoice i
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
        string hql = @"select distinct p.ProductId as ProductId, p.ProductName as ProductName
from Shop.ShopProduct p
    join p.Tags t
where t = :tag";
        return session.CreateQuery(hql).SetParameter("tag", tag);
    }
}
```
FILE: FindProductsTagged.hql | HqlQuery
```text
select distinct p.ProductId as ProductId, p.ProductName as ProductName
from Shop.ShopProduct p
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
        string hql = @"select p.ProductId as ProductId, p.ProductName as ProductName
from Shop.ShopProduct p
where p.UnitPrice > :minPrice";
        return session.CreateQuery(hql).SetParameter("minPrice", minPrice);
    }
}
```
FILE: FindProductsAbovePrice.hql | HqlQuery
```text
select p.ProductId as ProductId, p.ProductName as ProductName
from Shop.ShopProduct p
where p.UnitPrice > :minPrice
```
REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes are in namespace Shop; mapped class names are fully qualified (Shop.ShopX) and no namespace attribute is set on hibernate-mapping, so the mapping does not depend on its handling.",
    "HQL queries use the fully qualified entity names (Shop.ShopBuyer etc.) rather than relying on auto-import of unqualified names.",
    "The HQL text is written inline in each C# query method and is identical to the accompanying .hql file; no file is read at run time.",
    "Select-clause aliases written with 'as' (e.g. 'select b.Name as Name') are accepted by NHibernate's HQL parser and are only labels; the rows come back as object[] in select-list order.",
    "ShopParty is mapped as a single-table hierarchy with a string discriminator on the CHAR(1) column PartyType; ShopBuyer uses 'B' and ShopVendor uses 'V'. The HQL from Shop.ShopBuyer adds the discriminator filter, as JPQL does.",
    "The JPA @SQLRestriction('IsDiscontinued = 0') on ShopProduct is mapped as the class-level where attribute; it applies to the ShopProduct root of HQL queries, and not to the ShopProductTags collection join, as in Hibernate.",
    "ShopInvoice.Customer is a many-to-one on column CustomerNumber with property-ref CustomerNumber, so 'join i.Customer c' joins ShopCustomers on CustomerNumber, matching the JPA join-column referencedColumnName.",
    "ShopOrder.Customer is a many-to-one on CustomerId to the ShopCustomer primary key; ShopCustomer.Orders is an inverse bag. No query uses it.",
    "The embedded ShopAddress is a component of ShopCustomer with columns ShipStreet and ShipCity; the HQL paths c.ShipTo.Street and c.ShipTo.City are used as written.",
    "Java 'Integer' primary keys and non-null columns are mapped to non-nullable C# int; nullable columns (CreditLimit, SupplierSku, ShipStreet, ShipCity) are nullable C# types.",
    "The Java boolean fields are mapped to C# bool with NHibernate type 'boolean' (bit column).",
    "The decimal parameters (minPrice) are bound with SetParameter using the runtime type decimal; the precision of the bound parameter is assumed to be adequate for the comparison against DECIMAL(18,2).",
    "Parameters are passed as string and decimal as in the task's description; the queries return IQuery with the parameters already set.",
    "The Tags element collection is mapped as a set of strings with schema {{schema}} on the set element; the query joins it as a collection and compares the element alias t to the tag parameter.",
    "The query classes are named <MethodName>Query to avoid a member named like its enclosing type; each holds only the one public static method.",
    "Entity properties are public virtual with get/set accessors as NHibernate needs for proxies; non-nullable reference properties are initialised with null! to satisfy nullable reference types.",
    "No ORDER BY is present in the JPQL, so the row order is whatever SQL Server returns; the translation adds no ordering.",
    "All tables are written with schema {{schema}} in the mapping; no SQL text is used, so no SqlQuery files are needed.",
    "The mapping document is a single file, Shop.hbm.xml, with no assembly attribute on the root element."
  ]
}
```