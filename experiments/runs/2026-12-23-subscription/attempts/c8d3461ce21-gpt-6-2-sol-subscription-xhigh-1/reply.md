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
    <bag name="Orders" inverse="true">
      <key column="CustomerId" not-null="true" />
      <one-to-many class="ShopOrder" />
    </bag>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" lazy="false" />
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerNumber"
                 property-ref="CustomerNumber" not-null="true" lazy="false" />
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}" where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="2" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
    <set name="Tags" table="ShopProductTags" schema="{{schema}}">
      <key column="ProductId" not-null="true" />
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

        return session.CreateQuery(hql)
            .SetParameter("city", city, NHibernateUtil.String);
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
            where :tag in elements(p.Tags)
            """;

        return session.CreateQuery(hql)
            .SetParameter("tag", tag, NHibernateUtil.AnsiString);
    }
}
```
FILE: FindProductsTagged.hql | HqlQuery
```hql
select distinct p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p
where :tag in elements(p.Tags)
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

        return session.CreateQuery(hql)
            .SetParameter("minPrice", minPrice, NHibernateUtil.Decimal);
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
  "model": "Codex, based on GPT-6. The interface did not supply a more specific model version.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex developer instructions, workspace and permission settings, approved command prefixes, tool and skill descriptions, and agent settings. I ignored them as sources for the translation."
  ],
  "assumptions": [
    "The caller supplies the mapping assembly name at build time as described, so the XML uses namespace-relative class names.",
    "Orders has no persistent list index or specified ordering, so it is mapped as an inverse bag backed by IList<ShopOrder>.",
    "A shipping address with both columns null may be materialized as a null ShipTo component.",
    "Tag membership is equivalent to the distinct inner join because the projection contains only product fields and the predicate requires a matching tag.",
    "The translation was reviewed by inspection only. Compilation, mapping initialization and query results were not verified by execution."
  ]
}
```