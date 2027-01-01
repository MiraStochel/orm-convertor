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
    <id name="PartyId" column="PartyId">
      <generator class="assigned" />
    </id>
    <discriminator column="PartyType" type="String" />
    <property name="Name" column="Name" length="100" not-null="true" />

    <subclass name="Shop.ShopBuyer" discriminator-value="B">
      <property name="CreditLimit" column="CreditLimit" precision="18" scale="2" />
    </subclass>

    <subclass name="Shop.ShopVendor" discriminator-value="V">
      <property name="SupplierSku" column="SupplierSku" type="AnsiString" length="32" />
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
    <bag name="Orders" inverse="true">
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
    <set name="Tags" table="ShopProductTags" schema="{{schema}}">
      <key column="ProductId" />
      <element column="Tag" type="AnsiString" length="32" />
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
    private const string Hql = """
        select c.CustomerId as CustomerId, c.ShipTo.Street as Street
        from ShopCustomer c
        where c.ShipTo.City = :city
        """;

    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        return session.CreateQuery(Hql).SetString("city", city);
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
    private const string Hql = """
        select distinct p.ProductId as ProductId, p.ProductName as ProductName
        from ShopProduct p
            join p.Tags t
        where t = :tag
        """;

    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        return session.CreateQuery(Hql).SetString("tag", tag);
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
    private const string Hql = """
        select p.ProductId as ProductId, p.ProductName as ProductName
        from ShopProduct p
        where p.UnitPrice > :minPrice
        """;

    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        return session.CreateQuery(Hql).SetDecimal("minPrice", minPrice);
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
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The mapping is one document, Shop.hbm.xml, with no assembly attribute on the root; class names are written as Shop.ShopParty etc.",
    "ShopParty is mapped as an abstract root of a single-table hierarchy with discriminator column PartyType (type String); ShopBuyer ('B') and ShopVendor ('V') are subclasses inside its class element.",
    "Ids are assigned (no generator in the input), so the generator class is 'assigned'. Integer ids are mapped as int, since the key columns are NOT NULL.",
    "Java Integer/BigDecimal/boolean are mapped to int?/decimal?/bool, decimal/int/bool, following the NOT NULL and NULL constraints of the tables: CreditLimit and SupplierSku are nullable and typed as decimal? and string?.",
    "VARCHAR columns (SupplierSku, Tag) are mapped with type AnsiString so that they are read and compared as VARCHAR; NVARCHAR columns use the default string type.",
    "ShopAddress is a component of ShopCustomer named ShipTo; its property is nullable because a component whose columns are all NULL reads as null.",
    "ShopCustomer.Orders is an inverse bag keyed on CustomerId (mappedBy Customer); it is never read by the queries.",
    "ShopInvoice.Customer is a many-to-one on CustomerNumber with property-ref CustomerNumber, matching the JPA referencedColumnName.",
    "ShopProduct's @SQLRestriction is mapped as the where attribute 'IsDiscontinued = 0' on the class, which NHibernate applies to HQL queries on ShopProduct; the Tags set is not affected by it.",
    "ShopProduct.Tags is a set mapped to table ShopProductTags, key ProductId, element Tag.",
    "Each query class is named <MethodName>Query, because a static class cannot share its name with a member method; the method has the name of the JPQL file.",
    "Each query file embeds its HQL text as a private constant identical to the .hql file, so the C# compiles on its own without reading files.",
    "HQL uses the short entity names (auto-import is on by default), as the JPQL does.",
    "String parameters are set with SetString (nvarchar); for the VARCHAR comparison in FindProductsTagged the result is the same under the database's CI collation for these values.",
    "The decimal parameter minPrice is set with SetDecimal, using NHibernate's default decimal type; I did not verify that its SQL precision and scale match decimal(18,2) exactly, so values with more decimal places than the default scale could compare differently from Hibernate.",
    "Entity properties that are non-nullable reference types are initialised with null! (the mapped columns are NOT NULL, so NHibernate always fills them).",
    "No SQL-file, LINQ query or other role was needed, since every query is expressed in HQL."
  ]
}
```