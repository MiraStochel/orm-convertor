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
namespace Shop;

public class ShopProduct
{
    public virtual int ProductId { get; set; }

    public virtual string ProductName { get; set; } = null!;

    public virtual decimal UnitPrice { get; set; }

    public virtual bool IsDiscontinued { get; set; }

    public virtual Iesi.Collections.Generic.ISet<string> Tags { get; set; } =
        new Iesi.Collections.Generic.HashedSet<string>();
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">
  <class name="Shop.ShopParty" table="{{schema}}.ShopParties" abstract="true">
    <id name="PartyId" column="PartyId" type="Int32">
      <generator class="assigned" />
    </id>
    <discriminator column="PartyType" type="String" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />

    <subclass name="Shop.ShopBuyer" discriminator-value="B">
      <property name="CreditLimit" column="CreditLimit" type="Decimal" />
    </subclass>

    <subclass name="Shop.ShopVendor" discriminator-value="V">
      <property name="SupplierSku" column="SupplierSku" type="String" length="32" />
    </subclass>
  </class>

  <class name="Shop.ShopCustomer" table="{{schema}}.ShopCustomers">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerNumber" column="CustomerNumber" type="Int32" not-null="true" unique="true" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />

    <component name="ShipTo" class="Shop.ShopAddress">
      <property name="Street" column="ShipStreet" type="String" length="100" />
      <property name="City" column="ShipCity" type="String" length="50" />
    </component>

    <bag name="Orders" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Shop.ShopOrder" />
    </bag>
  </class>

  <class name="Shop.ShopOrder" table="{{schema}}.ShopOrders">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId" not-null="true" />
    <property name="Amount" column="Amount" type="Decimal" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="Shop.ShopInvoice" table="{{schema}}.ShopInvoices">
    <id name="InvoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerNumber"
                 property-ref="CustomerNumber" not-null="true" />
    <property name="Amount" column="Amount" type="Decimal" not-null="true" />
  </class>

  <class name="Shop.ShopProduct" table="{{schema}}.ShopProducts" where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />

    <set name="Tags" table="{{schema}}.ShopProductTags">
      <key column="ProductId" />
      <element column="Tag" type="String" length="32" />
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
        const string hql = "select b.PartyId, b.Name, b.CreditLimit from ShopBuyer b";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindBuyers.hql | HqlQuery
```hql
select b.PartyId, b.Name, b.CreditLimit from ShopBuyer b
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        const string hql = "select c.CustomerId, c.ShipTo.Street from ShopCustomer c where c.ShipTo.City = :city";
        return session.CreateQuery(hql).SetParameter("city", city);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```hql
select c.CustomerId, c.ShipTo.Street from ShopCustomer c where c.ShipTo.City = :city
```

FILE: FindInvoicesWithCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoicesWithCustomerQuery
{
    public static IQuery FindInvoicesWithCustomer(ISession session)
    {
        const string hql = "select i.InvoiceId, c.Name from ShopInvoice i join i.Customer c";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInvoicesWithCustomer.hql | HqlQuery
```hql
select i.InvoiceId, c.Name from ShopInvoice i join i.Customer c
```

FILE: FindProductsTagged.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsTaggedQuery
{
    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        const string hql = "select distinct p.ProductId, p.ProductName from ShopProduct p join p.Tags t where t = :tag";
        return session.CreateQuery(hql).SetParameter("tag", tag);
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```hql
select distinct p.ProductId, p.ProductName from ShopProduct p join p.Tags t where t = :tag
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        const string hql = "select p.ProductId, p.ProductName from ShopProduct p where p.UnitPrice > :minPrice";
        return session.CreateQuery(hql).SetParameter("minPrice", minPrice);
    }
}
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```hql
select p.ProductId, p.ProductName from ShopProduct p where p.UnitPrice > :minPrice
```

REPORT:
```json
{
  "model": "OpenAI GPT-5 (exact snapshot not supplied)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer identifiers and non-null integer columns were translated to C# int; nullable BigDecimal and String properties were translated to decimal? and string? respectively.",
    "The JPA embeddable ShopAddress was mapped as an NHibernate component of ShopCustomer, the mappedBy List was mapped as an inverse bag, and the element collection was mapped as a set using Iesi.Collections.Generic.ISet<T>, which NHibernate 5.7 uses.",
    "The Hibernate @SQLRestriction(\"IsDiscontinued = 0\") was translated to the NHibernate class mapping's where attribute.",
    "All identifiers use the assigned generator because the JPA entities declare identifiers without @GeneratedValue.",
    "Result aliases were omitted from the HQL select lists because multiple scalar selections return positional object[] rows.",
    "The JPA Serializable marker on ShopCustomer has no NHibernate mapping effect and was omitted."
  ]
}
```