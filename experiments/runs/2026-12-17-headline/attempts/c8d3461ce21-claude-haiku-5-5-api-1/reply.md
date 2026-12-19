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
    <id name="PartyId" column="PartyId" type="Int32">
      <generator class="assigned" />
    </id>
    <discriminator column="PartyType" type="String" not-null="true" />
    <property name="Name" type="String">
      <column name="Name" length="100" not-null="true" />
    </property>

    <subclass name="ShopBuyer" discriminator-value="B">
      <property name="CreditLimit" type="Decimal">
        <column name="CreditLimit" precision="18" scale="2" not-null="false" />
      </property>
    </subclass>

    <subclass name="ShopVendor" discriminator-value="V">
      <property name="SupplierSku" type="AnsiString">
        <column name="SupplierSku" length="32" not-null="false" />
      </property>
    </subclass>
  </class>

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerNumber" type="Int32">
      <column name="CustomerNumber" not-null="true" unique="true" />
    </property>
    <property name="Name" type="String">
      <column name="Name" length="100" not-null="true" />
    </property>
    <component name="ShipTo" class="ShopAddress">
      <property name="Street" type="String">
        <column name="ShipStreet" length="100" not-null="false" />
      </property>
      <property name="City" type="String">
        <column name="ShipCity" length="50" not-null="false" />
      </property>
    </component>
    <bag name="Orders" inverse="true" lazy="true">
      <key column="CustomerId" />
      <one-to-many class="ShopOrder" />
    </bag>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" />
    <property name="Amount" type="Decimal">
      <column name="Amount" precision="18" scale="2" not-null="true" />
    </property>
    <property name="IsCancelled" type="Boolean">
      <column name="IsCancelled" not-null="true" />
    </property>
  </class>

  <class name="ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true" />
    <property name="Amount" type="Decimal">
      <column name="Amount" precision="18" scale="2" not-null="true" />
    </property>
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}" where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" type="String">
      <column name="ProductName" length="100" not-null="true" />
    </property>
    <property name="UnitPrice" type="Decimal">
      <column name="UnitPrice" precision="18" scale="2" not-null="true" />
    </property>
    <property name="IsDiscontinued" type="Boolean">
      <column name="IsDiscontinued" not-null="true" />
    </property>
    <set name="Tags" table="ShopProductTags" schema="{{schema}}" lazy="true">
      <key column="ProductId" />
      <element type="AnsiString">
        <column name="Tag" length="32" not-null="true" />
      </element>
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
        return session.CreateQuery("""
            select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit
            from ShopBuyer b
            """);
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
        IQuery query = session.CreateQuery("""
            select c.CustomerId as CustomerId, c.ShipTo.Street as Street
            from ShopCustomer c
            where c.ShipTo.City = :city
            """);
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
        return session.CreateQuery("""
            select i.InvoiceId as InvoiceId, c.Name as Name
            from ShopInvoice i
                join i.Customer c
            """);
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
        IQuery query = session.CreateQuery("""
            select distinct p.ProductId as ProductId, p.ProductName as ProductName
            from ShopProduct p
                join p.Tags t
            where t = :tag
            """);
        query.SetParameter("tag", tag);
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
        IQuery query = session.CreateQuery("""
            select p.ProductId as ProductId, p.ProductName as ProductName
            from ShopProduct p
            where p.UnitPrice > :minPrice
            """);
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
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All queries are written in HQL (session.CreateQuery), not with the LINQ provider and not as native SQL, so there are no CSharpLinqQuery or SqlQuery files.",
    "Each query method lives in a public static class named MethodName with the suffix Query (FindBuyersQuery, etc.), because a C# member cannot share the name of its enclosing type. The method name matches the .jpql file name as required.",
    "The HQL text appears once in the .cs file as a raw string literal and once in the .hql file; the two are identical.",
    "Select-list aliases (as PartyId, as Name, ...) are kept in the HQL. They do not change the object[] rows returned, and they are assumed to be accepted by NHibernate's HQL grammar.",
    "Every query method sets its named parameters with the non-generic IQuery.SetParameter(string, object); NHibernate infers the type from the runtime type (string, decimal). The parameter names match the JPQL names (city, tag, minPrice).",
    "One mapping document (Shop.hbm.xml) maps all entities. Its root carries namespace=\"Shop\" and no assembly attribute, so the caller's build supplies the assembly name. Entity names are resolved by NHibernate's default auto-import of the short class names.",
    "ShopParty is mapped as an abstract root of a single-table hierarchy with discriminator column PartyType (String, not-null). ShopBuyer uses discriminator value 'B' and ShopVendor uses 'V'.",
    "ShopProduct's @SQLRestriction(\"IsDiscontinued = 0\") is mapped as the class attribute where=\"IsDiscontinued = 0\", which filters the root entity in the same way. The Tags element collection is not filtered by it, matching Hibernate.",
    "The embedded ShopAddress is a NHibernate component (ShipTo) over ShipStreet and ShipCity. The component is null when both columns are null, which is the usual Hibernate behaviour.",
    "ShopInvoice.Customer is a many-to-one with property-ref=\"CustomerNumber\", reproducing the referencedColumnName of the JPA join. ShopCustomer.Orders is an inverse bag keyed on CustomerId; the bag is never queried by the translated queries.",
    "Types: Java Integer keys and int fields are int with type Int32; NVARCHAR columns use String; VARCHAR columns (SupplierSku, Tag) use AnsiString; DECIMAL(18,2) uses Decimal with precision 18 and scale 2; BIT uses Boolean. Nullability follows the database columns: nullable columns are string?/decimal? in C#.",
    "Identifiers are assigned by the application (generator class assigned), since the input declares no generation strategy.",
    "The Java Serializable interface on ShopCustomer is not carried over, because it has no effect on the mapping or on the queries.",
    "The entity classes carry no attributes and no mapping-specific code, as the answer format requires; all mapping lives in Shop.hbm.xml.",
    "The {{schema}} placeholder is written as the schema of every table: on each class element and on the Tags set element.",
    "Non-nullable reference properties are initialised with null! to satisfy nullable reference types; this has no effect on NHibernate, which assigns values on load.",
    "No native SQL or DDL is emitted; the existing tables are used as they are."
  ]
}
```