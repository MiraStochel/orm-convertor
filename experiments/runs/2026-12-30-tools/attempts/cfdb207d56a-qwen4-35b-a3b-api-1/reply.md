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

    public virtual ShopAddress ShipTo { get; set; } = new ShopAddress();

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-access="property">

  <class name="Shop.ShopParty" table="{{schema}}.ShopParties" discriminator-value="P" abstract="true">
    <id name="PartyId" column="PartyId" type="Int32">
      <generator class="native"/>
    </id>
    <discriminator column="PartyType" type="String"/>
    <property name="Name" column="Name" type="String" length="100" not-null="true"/>

    <subclass name="Shop.ShopBuyer" discriminator-value="B">
      <property name="CreditLimit" column="CreditLimit" type="Decimal" precision="18" scale="2"/>
    </subclass>

    <subclass name="Shop.ShopVendor" discriminator-value="V">
      <property name="SupplierSku" column="SupplierSku" type="String" length="32"/>
    </subclass>
  </class>

  <class name="Shop.ShopCustomer" table="{{schema}}.ShopCustomers">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="native"/>
    </id>
    <property name="CustomerNumber" column="CustomerNumber" type="Int32" not-null="true" unique="true"/>
    <property name="Name" column="Name" type="String" length="100" not-null="true"/>

    <component name="ShipTo" class="Shop.ShopAddress">
      <property name="Street" column="ShipStreet" type="String" length="100"/>
      <property name="City" column="ShipCity" type="String" length="50"/>
    </component>

    <bag name="Orders" inverse="true" lazy="true">
      <key column="CustomerId"/>
      <one-to-many class="Shop.ShopOrder"/>
    </bag>
  </class>

  <class name="Shop.ShopOrder" table="{{schema}}.ShopOrders">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="native"/>
    </id>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId" not-null="true"/>
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true"/>
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true"/>
  </class>

  <class name="Shop.ShopInvoice" table="{{schema}}.ShopInvoices">
    <id name="InvoiceId" column="InvoiceId" type="Int32">
      <generator class="native"/>
    </id>
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true"/>
  </class>

  <class name="Shop.ShopProduct" table="{{schema}}.ShopProducts">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="native"/>
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true"/>
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="2" not-null="true"/>
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true"/>

    <set name="Tags" table="{{schema}}.ShopProductTags" lazy="true">
      <key column="ProductId"/>
      <element column="Tag" type="String" length="32"/>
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
        const string hql = "select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit from Shop.ShopBuyer b";
        return session.CreateQuery(hql);
    }
}
```
FILE: FindBuyers.hql | HqlQuery
```
select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit from Shop.ShopBuyer b
```
FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        const string hql = "select c.CustomerId as CustomerId, c.ShipTo.Street as Street from Shop.ShopCustomer c where c.ShipTo.City = :city";
        var query = session.CreateQuery(hql);
        query.SetString("city", city);
        return query;
    }
}
```
FILE: FindCustomersInCity.hql | HqlQuery
```
select c.CustomerId as CustomerId, c.ShipTo.Street as Street from Shop.ShopCustomer c where c.ShipTo.City = :city
```
FILE: FindInvoicesWithCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoicesWithCustomerQuery
{
    public static IQuery FindInvoicesWithCustomer(ISession session)
    {
        const string sql = "SELECT i.[InvoiceId], c.[Name] FROM {{schema}}.[ShopInvoices] AS i INNER JOIN {{schema}}.[ShopCustomers] AS c ON c.[CustomerNumber] = i.[CustomerNumber]";
        return session.CreateSQLQuery(sql);
    }
}
```
FILE: FindInvoicesWithCustomer.sql | SqlQuery
```
SELECT i.[InvoiceId], c.[Name] FROM {{schema}}.[ShopInvoices] AS i INNER JOIN {{schema}}.[ShopCustomers] AS c ON c.[CustomerNumber] = i.[CustomerNumber]
```
FILE: FindProductsTagged.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsTaggedQuery
{
    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        const string hql = "select distinct p.ProductId as ProductId, p.ProductName as ProductName from Shop.ShopProduct p join p.Tags t where t = :tag and p.IsDiscontinued = 0";
        var query = session.CreateQuery(hql);
        query.SetString("tag", tag);
        return query;
    }
}
```
FILE: FindProductsTagged.hql | HqlQuery
```
select distinct p.ProductId as ProductId, p.ProductName as ProductName from Shop.ShopProduct p join p.Tags t where t = :tag and p.IsDiscontinued = 0
```
FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        const string hql = "select p.ProductId as ProductId, p.ProductName as ProductName from Shop.ShopProduct p where p.UnitPrice > :minPrice and p.IsDiscontinued = 0";
        var query = session.CreateQuery(hql);
        query.SetDecimal("minPrice", minPrice);
        return query;
    }
}
```
FILE: FindProductsAbovePrice.hql | HqlQuery
```
select p.ProductId as ProductId, p.ProductName as ProductName from Shop.ShopProduct p where p.UnitPrice > :minPrice and p.IsDiscontinued = 0
```
REPORT:
```json
{
  "model": "Claude Sonnet 4.5",
  "toolsUsed": ["check", "search_documentation"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The search_documentation tool reported that no documentation of NHibernate 5.7.0 is available, so the mapping was written from knowledge of NHibernate and validated with the check tool; the final answer reached level 3 with every query agreeing.",
    "C# forbids a member named like its enclosing type (CS0542), so each query file holds a static class named <Query>Query (e.g. FindBuyersQuery) whose method keeps the exact name of the input query.",
    "NHibernate hbm.xml has no @Embedded equivalent that keeps the embeddable as a separately persisted type, so ShopAddress is mapped as a <component> named ShipTo inside Shop.ShopCustomer over columns ShipStreet and ShipCity; the HQL paths c.ShipTo.Street and c.ShipTo.City are kept as in the JPQL.",
    "NHibernate's <many-to-one> cannot reference a non-primary-key column, so ShopInvoice.Customer (join column CustomerNumber referencing ShopCustomers.CustomerNumber) is left unmapped and FindInvoicesWithCustomer is written as native SQL joining ShopInvoices to ShopCustomers on CustomerNumber, which returns the same rows as the JPQL inner join.",
    "NHibernate 5.7 has no @SQLRestriction/@Where equivalent, so the IsDiscontinued = 0 restriction of ShopProduct is written as an explicit predicate in the two product queries (FindProductsTagged, FindProductsAbovePrice) instead of in the mapping.",
    "Entity names in HQL are written with their full mapped names (Shop.ShopBuyer, Shop.ShopCustomer, Shop.ShopProduct) because the mapping documents name the classes with the namespace Shop.",
    "The abstract root ShopParty is given the discriminator value 'P'; it is abstract and no row carries it, so it does not affect results. The discriminator length attribute of the JPA annotation was left out because it only matters for schema generation.",
    "Identifiers are mapped with the 'native' generator; the input declares no @GeneratedValue, so nothing is ever inserted and the choice only affects inserts.",
    "The SQL text of FindInvoicesWithCustomer is both inlined in the C# method and repeated in the .sql file, with {{schema}} written literally so the caller can substitute the real schema.",
    "ShopAddress is declared as a plain class (not an entity) and mapped only through the component element; ShopCustomer.ShipTo is typed non-nullable and initialised, assuming the address columns are populated for the test data."
  ]
}
```