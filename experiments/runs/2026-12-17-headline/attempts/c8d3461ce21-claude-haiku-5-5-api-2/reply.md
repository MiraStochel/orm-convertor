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
    <id name="PartyId" column="PartyId">
      <generator class="assigned" />
    </id>
    <discriminator column="PartyType" type="String" not-null="true" />
    <property name="Name" column="Name" length="100" not-null="true" />

    <subclass name="ShopBuyer" discriminator-value="B">
      <property name="CreditLimit">
        <column name="CreditLimit" precision="18" scale="2" />
      </property>
    </subclass>

    <subclass name="ShopVendor" discriminator-value="V">
      <property name="SupplierSku" column="SupplierSku" length="32" />
    </subclass>
  </class>

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="CustomerNumber" column="CustomerNumber" not-null="true" unique="true" />
    <property name="Name" column="Name" length="100" not-null="true" />
    <component name="ShipTo" class="ShopAddress">
      <property name="Street" column="ShipStreet" length="100" />
      <property name="City" column="ShipCity" length="50" />
    </component>
    <bag name="Orders" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="ShopOrder" />
    </bag>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <id name="OrderId" column="OrderId">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" />
    <property name="Amount" not-null="true">
      <column name="Amount" precision="18" scale="2" />
    </property>
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true" />
    <property name="Amount" not-null="true">
      <column name="Amount" precision="18" scale="2" />
    </property>
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}" where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" length="100" not-null="true" />
    <property name="UnitPrice" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
    <set name="Tags" table="ShopProductTags" schema="{{schema}}">
      <key column="ProductId" />
      <element column="Tag" type="String" length="32" not-null="true" />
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
    private const string Hql = """
        select b.PartyId, b.Name, b.CreditLimit
        from ShopBuyer b
        """;

    public static IQuery FindBuyers(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindBuyers.hql | HqlQuery
```
select b.PartyId, b.Name, b.CreditLimit
from ShopBuyer b
```

FILE: FindCustomersInCityQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    private const string Hql = """
        select c.CustomerId, c.ShipTo.Street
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
```
select c.CustomerId, c.ShipTo.Street
from ShopCustomer c
where c.ShipTo.City = :city
```

FILE: FindInvoicesWithCustomerQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoicesWithCustomerQuery
{
    private const string Hql = """
        select i.InvoiceId, c.Name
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
```
select i.InvoiceId, c.Name
from ShopInvoice i
    join i.Customer c
```

FILE: FindProductsTaggedQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsTaggedQuery
{
    private const string Hql = """
        select distinct p.ProductId, p.ProductName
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
```
select distinct p.ProductId, p.ProductName
from ShopProduct p
    join p.Tags t
where t = :tag
```

FILE: FindProductsAbovePriceQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    private const string Hql = """
        select p.ProductId, p.ProductName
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
```
select p.ProductId, p.ProductName
from ShopProduct p
where p.UnitPrice > :minPrice
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every query is translated as HQL (CreateQuery), not as LINQ or native SQL, so no SqlQuery or CSharpLinqQuery files are present.",
    "The select aliases of the JPQL (as PartyId, etc.) are dropped in HQL; object[] rows keep the select-list order, so the rows compare equal.",
    "The C# query class names carry a Query suffix (FindBuyersQuery, ...) because a C# member cannot share the name of its enclosing class; the public static method names equal the JPQL file names as required.",
    "Each query's HQL text is held in a private const string in its C# file and is also written unchanged to the matching .hql file.",
    "Parameters are set with SetString for strings and SetDecimal for the decimal parameter, under the JPQL parameter names.",
    "Entity ids are int with the assigned generator, since the Java @Id fields carry no @GeneratedValue.",
    "Nullable database columns (CreditLimit, SupplierSku, ShipStreet, ShipCity) map to nullable C# types; NOT NULL columns map to non-nullable types with null! initialisers for reference types.",
    "The Java field names are kept as public virtual C# properties; the Java package Shop becomes the namespace Shop.",
    "The Serializable interface of ShopCustomer is not carried over, since it has no effect on the mapping.",
    "ShopParty is mapped as a single-table hierarchy with discriminator column PartyType (type String, not-null); the length attribute of the Java annotation is omitted because the discriminator attribute set does not include it, and the column type is taken from the existing table.",
    "The Java discriminator values B and V map to ShopBuyer and ShopVendor.",
    "@SQLRestriction(\"IsDiscontinued = 0\") is mapped as the where attribute of the ShopProduct class, which NHibernate applies to HQL queries as well as to loads.",
    "ShopInvoice's many-to-one to ShopCustomer uses property-ref CustomerNumber, relying on the unique CustomerNumber property of ShopCustomer.",
    "ShopCustomer.Orders is mapped as an inverse bag keyed on CustomerId, and ShopProduct.Tags as a set of strings keyed on ProductId with element column Tag.",
    "The HQL join 'join p.Tags t' with 'where t = :tag' is assumed to be supported by NHibernate for a collection of basic values, with t referring to the element.",
    "The ShipTo component is mapped with its columns ShipStreet and ShipCity; it is null when both are null.",
    "The mapping root omits the assembly attribute, as required; the namespace attribute is set to Shop so that class names resolve to the entity classes.",
    "Decimal columns carry precision 18 and scale 2 on the column element; the schema attribute {{schema}} is written on every class, set and table reference."
  ]
}
```