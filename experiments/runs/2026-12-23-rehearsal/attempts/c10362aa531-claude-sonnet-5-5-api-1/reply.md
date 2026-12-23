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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" default-lazy="true">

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
      <property name="SupplierSku" column="SupplierSku" type="string" length="32" />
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
      <element column="Tag" type="string" length="32" />
    </set>
  </class>

</hibernate-mapping>
```

FILE: FindBuyers.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindBuyersQueries
{
    public static IQuery FindBuyers(ISession session)
    {
        return session.CreateQuery(
            "select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit " +
            "from ShopBuyer b");
    }
}
```

FILE: FindBuyers.hql | HqlQuery
```
select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit from ShopBuyer b
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQueries
{
    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        var query = session.CreateQuery(
            "select c.CustomerId as CustomerId, c.ShipTo.Street as Street " +
            "from ShopCustomer c " +
            "where c.ShipTo.City = :city");
        query.SetParameter("city", city);
        return query;
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```
select c.CustomerId as CustomerId, c.ShipTo.Street as Street from ShopCustomer c where c.ShipTo.City = :city
```

FILE: FindInvoicesWithCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoicesWithCustomerQueries
{
    public static IQuery FindInvoicesWithCustomer(ISession session)
    {
        return session.CreateQuery(
            "select i.InvoiceId as InvoiceId, c.Name as Name " +
            "from ShopInvoice i join i.Customer c");
    }
}
```

FILE: FindInvoicesWithCustomer.hql | HqlQuery
```
select i.InvoiceId as InvoiceId, c.Name as Name from ShopInvoice i join i.Customer c
```

FILE: FindProductsTagged.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsTaggedQueries
{
    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        var query = session.CreateQuery(
            "select distinct p.ProductId as ProductId, p.ProductName as ProductName " +
            "from ShopProduct p join p.Tags t " +
            "where t = :tag");
        query.SetParameter("tag", tag);
        return query;
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```
select distinct p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p join p.Tags t where t = :tag
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsAbovePriceQueries
{
    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        var query = session.CreateQuery(
            "select p.ProductId as ProductId, p.ProductName as ProductName " +
            "from ShopProduct p " +
            "where p.UnitPrice > :minPrice");
        query.SetParameter("minPrice", minPrice);
        return query;
    }
}
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```
select p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p where p.UnitPrice > :minPrice
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The single mapping document Shop.hbm.xml sets namespace=\"Shop\" and no assembly attribute; HQL uses the auto-imported unqualified class names.",
    "Java Integer ids and not-null columns are mapped to C# int, and the nullable CreditLimit to decimal?. Nullable strings are string?, and non-null strings are initialised with null!.",
    "Ids use the assigned generator, as the Java ids have no generation strategy.",
    "ShopParty is mapped as an abstract class with a string discriminator column PartyType (length 1). Its subclasses use values B and V.",
    "The @SQLRestriction becomes where=\"IsDiscontinued = 0\" on the ShopProduct class. NHibernate qualifies the column with the table alias.",
    "ShopInvoice.Customer is a many-to-one with property-ref=\"CustomerNumber\", matching referencedColumnName. ShopCustomer.CustomerNumber is mapped unique.",
    "ShopCustomer.Orders is an inverse bag keyed by ShopOrders.CustomerId. Its C# type is IList<ShopOrder>.",
    "Tags is a set of strings in ShopProductTags(ProductId, Tag) and is exposed as ISet<string>.",
    "The query class names carry the suffix Queries, because a C# class cannot contain a member with its own name. The method names are those of the input files.",
    "FindProductsTagged uses 'join p.Tags t where t = :tag' in HQL. I assume NHibernate resolves the alias t to the element column of the collection of values.",
    "The decimal parameter minPrice is set with SetParameter, so NHibernate infers the decimal type from the compared property.",
    "ShopCustomer's Serializable interface is not carried over, because entity classes have no attributes and NHibernate does not need it."
  ]
}
```