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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true" default-lazy="true">

  <class name="Shop.ShopParty" table="ShopParties" schema="{{schema}}" abstract="true">
    <id name="PartyId" column="PartyId">
      <generator class="assigned" />
    </id>
    <discriminator column="PartyType" type="String" />
    <property name="Name" column="Name" length="100" not-null="true" />

    <subclass name="Shop.ShopBuyer" discriminator-value="B">
      <property name="CreditLimit" column="CreditLimit" precision="18" scale="2" />
    </subclass>

    <subclass name="Shop.ShopVendor" discriminator-value="V">
      <property name="SupplierSku" column="SupplierSku" length="32" />
    </subclass>
  </class>

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="CustomerNumber" column="CustomerNumber" not-null="true" unique="true" />
    <property name="Name" column="Name" length="100" not-null="true" />

    <component name="ShipTo" class="Shop.ShopAddress">
      <property name="Street" column="ShipStreet" length="100" />
      <property name="City" column="ShipCity" length="50" />
    </component>

    <bag name="Orders" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="Shop.ShopOrder" />
    </bag>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <id name="OrderId" column="OrderId">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId" not-null="true" />
    <property name="Amount" column="Amount" precision="18" scale="2" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="Shop.ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true" />
    <property name="Amount" column="Amount" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}" where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" length="100" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" precision="18" scale="2" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />

    <set name="Tags" table="ShopProductTags" schema="{{schema}}" lazy="true">
      <key column="ProductId" />
      <element column="Tag" type="String" length="32" not-null="true" />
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
```text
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
```text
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
```text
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
```text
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
```text
select p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p
where p.UnitPrice > :minPrice
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All queries are translated as HQL (CreateQuery), not as LINQ and not as native SQL, so no SqlQuery or CSharpLinqQuery files exist.",
    "Each query class is named <QueryName>Query so that it does not clash with the method name; the method name equals the .jpql file name.",
    "The HQL text is held as a raw string constant in each .cs file and is identical to the matching .hql file.",
    "All HQL entity names are the short class names, resolved through auto-import; the mapping uses the full names Shop.<Class>, and the root element has no assembly attribute.",
    "The entity and component classes are mapped in one document, Shop.hbm.xml, with the single-table hierarchy ShopParty/ShopBuyer/ShopVendor nested in one class element.",
    "The discriminator CHAR(1) column PartyType is mapped with NHibernate type String; the discriminator values are 'B' and 'V'.",
    "@SQLRestriction(\"IsDiscontinued = 0\") is mapped as the where attribute of the ShopProduct class; it applies to HQL queries on ShopProduct as it does in Hibernate.",
    "The ShopAddress embeddable is mapped as a component named ShipTo with columns ShipStreet and ShipCity; the component is null when both columns are null, as in Hibernate.",
    "ShopCustomer.Orders is an inverse bag keyed on ShopOrders.CustomerId, corresponding to mappedBy=\"Customer\".",
    "ShopInvoice.Customer is a many-to-one on ShopInvoices.CustomerNumber with property-ref CustomerNumber, corresponding to referencedColumnName=\"CustomerNumber\".",
    "ShopProduct.Tags is a set mapped to ShopProductTags (key ProductId, element Tag), since the Java field is a Set.",
    "All identifiers are assigned by the application (generator class assigned), since the tables have no identity columns.",
    "The Java java.io.Serializable interface on ShopCustomer is not translated; it has no effect on the mapped data.",
    "Java column constraints (nullable, unique, length, precision) are carried into the mapping only where they affect reads or the NHibernate type; no DDL is generated because the tables already exist.",
    "Nullable database columns map to nullable C# types (decimal?, string?); the ShopBuyer.CreditLimit and ShopVendor.SupplierSku properties are nullable for this reason.",
    "Query parameters are set with SetParameter, letting NHibernate infer the type from the runtime value: string for city and tag, decimal for minPrice.",
    "Rows of the multi-value queries are returned as object[] by the HQL IQuery, in select-list order, as the caller expects.",
    "The schema placeholder {{schema}} is written on every table, class and collection mapping and is not replaced by the translation itself."
  ]
}
```