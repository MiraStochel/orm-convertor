FILE: ShopParty.cs | CSharpEntity
```csharp
namespace Shop;

public abstract class ShopParty
{
    public virtual int PartyId { get; set; }

    public virtual string Name { get; set; } = string.Empty;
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

    public virtual string Name { get; set; } = string.Empty;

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

    public virtual string ProductName { get; set; } = string.Empty;

    public virtual decimal UnitPrice { get; set; }

    public virtual bool IsDiscontinued { get; set; }

    public virtual ISet<string> Tags { get; set; } = new HashSet<string>();
}
```

FILE: ShopMappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopParty, CallerAssembly"
         table="ShopParties"
         schema="{{schema}}"
         abstract="true">
    <id name="PartyId" column="PartyId" type="Int32">
      <generator class="assigned" />
    </id>
    <discriminator column="PartyType" type="AnsiString" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <subclass name="Shop.ShopBuyer, CallerAssembly" discriminator-value="B">
      <property name="CreditLimit" column="CreditLimit" type="Decimal" precision="18" scale="2" />
    </subclass>
    <subclass name="Shop.ShopVendor, CallerAssembly" discriminator-value="V">
      <property name="SupplierSku" column="SupplierSku" type="AnsiString" length="32" />
    </subclass>
  </class>

  <class name="Shop.ShopCustomer, CallerAssembly"
         table="ShopCustomers"
         schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerNumber" column="CustomerNumber" type="Int32" not-null="true" unique="true" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <component name="ShipTo" class="Shop.ShopAddress, CallerAssembly">
      <property name="Street" column="ShipStreet" type="String" length="100" />
      <property name="City" column="ShipCity" type="String" length="50" />
    </component>
    <bag name="Orders" inverse="true" lazy="true">
      <key column="CustomerId" not-null="true" />
      <one-to-many class="Shop.ShopOrder, CallerAssembly" />
    </bag>
  </class>

  <class name="Shop.ShopOrder, CallerAssembly"
         table="ShopOrders"
         schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer"
                 class="Shop.ShopCustomer, CallerAssembly"
                 column="CustomerId"
                 not-null="true" />
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="Shop.ShopInvoice, CallerAssembly"
         table="ShopInvoices"
         schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer"
                 class="Shop.ShopCustomer, CallerAssembly"
                 column="CustomerNumber"
                 property-ref="CustomerNumber"
                 not-null="true" />
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Shop.ShopProduct, CallerAssembly"
         table="ShopProducts"
         schema="{{schema}}"
         where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="2" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
    <set name="Tags"
         table="ShopProductTags"
         schema="{{schema}}"
         lazy="true">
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
        const string hql = "select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit from Shop.ShopBuyer b";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindBuyers.hql | HqlQuery
```text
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
        return session.CreateQuery(hql).SetParameter("city", city);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```text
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
        const string hql = "select i.InvoiceId as InvoiceId, c.Name as Name from Shop.ShopInvoice i join i.Customer c";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInvoicesWithCustomer.hql | HqlQuery
```text
select i.InvoiceId as InvoiceId, c.Name as Name from Shop.ShopInvoice i join i.Customer c
```

FILE: FindProductsTagged.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsTaggedQuery
{
    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        const string hql = "select distinct p.ProductId as ProductId, p.ProductName as ProductName from Shop.ShopProduct p join p.Tags t where p.IsDiscontinued = false and t = :tag";
        return session.CreateQuery(hql).SetParameter("tag", tag);
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```text
select distinct p.ProductId as ProductId, p.ProductName as ProductName from Shop.ShopProduct p join p.Tags t where p.IsDiscontinued = false and t = :tag
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        const string hql = "select p.ProductId as ProductId, p.ProductName as ProductName from Shop.ShopProduct p where p.UnitPrice > :minPrice and p.IsDiscontinued = false";
        return session.CreateQuery(hql).SetParameter("minPrice", minPrice);
    }
}
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```text
select p.ProductId as ProductId, p.ProductName as ProductName from Shop.ShopProduct p where p.UnitPrice > :minPrice and p.IsDiscontinued = false
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact model name and version not disclosed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder assembly name CallerAssembly in assembly-qualified HBM class names is replaced by the caller's actual assembly name; the hibernate-mapping root has no assembly attribute.",
    "Java wrapper types over non-null primary and foreign keys are represented as C# int values, while nullable database columns are represented with nullable C# types.",
    "SQL Server nvarchar columns use NHibernate String types, and varchar columns use NHibernate AnsiString types.",
    "The ShopAddress embeddable is represented as a C# component class in a CSharpEntity file because the output roles provide no separate embeddable role.",
    "The SQLRestriction on ShopProduct is mapped with the HBM class where attribute and is also stated explicitly in the two product HQL queries.",
    "The C# query files contain the same HQL text as their companion .hql files so that each C# file compiles independently.",
    "HQL uses fully qualified mapped class names to avoid dependence on HQL imports or short-name resolution."
  ]
}
```