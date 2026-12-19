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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" default-access="property">

  <class name="ShopParty" table="ShopParties" schema="{{schema}}" abstract="true">
    <id name="PartyId" column="PartyId" type="int">
      <generator class="assigned" />
    </id>
    <discriminator column="PartyType" type="string" length="1" not-null="true" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />

    <subclass name="ShopBuyer" discriminator-value="B">
      <property name="CreditLimit" column="CreditLimit" type="decimal" precision="18" scale="2" />
    </subclass>

    <subclass name="ShopVendor" discriminator-value="V">
      <property name="SupplierSku" column="SupplierSku" type="AnsiString" length="32" />
    </subclass>
  </class>

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="CustomerNumber" column="CustomerNumber" type="int" not-null="true" unique="true" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <component name="ShipTo" class="ShopAddress">
      <property name="Street" column="ShipStreet" type="string" length="100" />
      <property name="City" column="ShipCity" type="string" length="50" />
    </component>
    <bag name="Orders" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="ShopOrder" />
    </bag>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="int">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" />
    <property name="Amount" column="Amount" type="decimal" precision="18" scale="2" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId" type="int">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true" />
    <property name="Amount" column="Amount" type="decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}" where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="18" scale="2" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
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
    public static IQuery FindBuyers(ISession session)
    {
        var hql = "select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit\n" +
                  "from ShopBuyer b";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindBuyers.hql | HqlQuery
```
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
        var hql = "select c.CustomerId as CustomerId, c.ShipTo.Street as Street\n" +
                  "from ShopCustomer c\n" +
                  "where c.ShipTo.City = :city";
        var query = session.CreateQuery(hql);
        query.SetParameter("city", city);
        return query;
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```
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
        var hql = "select i.InvoiceId as InvoiceId, c.Name as Name\n" +
                  "from ShopInvoice i\n" +
                  "    join i.Customer c";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInvoicesWithCustomer.hql | HqlQuery
```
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
        var hql = "select distinct p.ProductId as ProductId, p.ProductName as ProductName\n" +
                  "from ShopProduct p\n" +
                  "    join p.Tags t\n" +
                  "where t = :tag";
        var query = session.CreateQuery(hql);
        query.SetParameter("tag", tag, NHibernateUtil.AnsiString);
        return query;
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```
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
        var hql = "select p.ProductId as ProductId, p.ProductName as ProductName\n" +
                  "from ShopProduct p\n" +
                  "where p.UnitPrice > :minPrice";
        var query = session.CreateQuery(hql);
        query.SetParameter("minPrice", minPrice);
        return query;
    }
}
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```
select p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p
where p.UnitPrice > :minPrice
```

REPORT:

```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All mappings are in one hbm.xml document with namespace=\"Shop\" and no assembly attribute.",
    "Integer ids and non-null Java wrappers map to C# int. CreditLimit is decimal? and SupplierSku is string?. Properties of nullable columns are nullable.",
    "Ids use the assigned generator because the Java input has no generator.",
    "ShopParty is mapped abstract with a string discriminator column PartyType (length 1). ShopBuyer uses 'B' and ShopVendor uses 'V'.",
    "@SQLRestriction(\"IsDiscontinued = 0\") is translated to where=\"IsDiscontinued = 0\" on the ShopProduct class.",
    "The Tags element collection is a set over ShopProductTags, with the VARCHAR column mapped as AnsiString. The :tag parameter is bound as AnsiString to match the VARCHAR column.",
    "ShopInvoice.Customer joins on CustomerNumber through property-ref. CustomerNumber is declared unique in the ShopCustomer mapping.",
    "ShopCustomer.Orders is an inverse bag keyed on ShopOrders.CustomerId.",
    "The Java Serializable marker on ShopCustomer is omitted because the rules forbid attributes on entities.",
    "I kept the JPQL text unchanged as HQL, assuming NHibernate HQL accepts 'join p.Tags t' on an element collection with t standing for the element. I did not run it.",
    "Query classes are named <Method>Query so the static class name does not clash with the method name. Method names, parameter names and aliases are as in the input.",
    "Decimal parameter minPrice is set with SetParameter and an inferred type. The comparison with DECIMAL(18,2) should be equivalent."
  ]
}
```