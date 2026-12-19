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

FILE: ShopMappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true" default-lazy="true">

  <class name="Shop.ShopParty" table="ShopParties" schema="{{schema}}" abstract="true">
    <id name="PartyId" column="PartyId">
      <generator class="assigned" />
    </id>
    <discriminator column="PartyType" type="string" />
    <property name="Name" not-null="true">
      <column name="Name" length="100" not-null="true" />
    </property>

    <subclass name="Shop.ShopBuyer" discriminator-value="B">
      <property name="CreditLimit">
        <column name="CreditLimit" precision="18" scale="2" />
      </property>
    </subclass>

    <subclass name="Shop.ShopVendor" discriminator-value="V">
      <property name="SupplierSku">
        <column name="SupplierSku" length="32" />
      </property>
    </subclass>
  </class>

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="CustomerNumber" unique="true" not-null="true">
      <column name="CustomerNumber" not-null="true" />
    </property>
    <property name="Name" not-null="true">
      <column name="Name" length="100" not-null="true" />
    </property>
    <component name="ShipTo" class="Shop.ShopAddress">
      <property name="Street">
        <column name="ShipStreet" length="100" />
      </property>
      <property name="City">
        <column name="ShipCity" length="50" />
      </property>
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
    <property name="Amount" not-null="true">
      <column name="Amount" precision="18" scale="2" not-null="true" />
    </property>
    <property name="IsCancelled" not-null="true">
      <column name="IsCancelled" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true" />
    <property name="Amount" not-null="true">
      <column name="Amount" precision="18" scale="2" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}" where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" not-null="true">
      <column name="ProductName" length="100" not-null="true" />
    </property>
    <property name="UnitPrice" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" not-null="true" />
    </property>
    <property name="IsDiscontinued" not-null="true">
      <column name="IsDiscontinued" not-null="true" />
    </property>
    <set name="Tags" table="ShopProductTags" schema="{{schema}}" lazy="true">
      <key column="ProductId" />
      <element type="string">
        <column name="Tag" length="32" />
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
    private const string hql = """
        select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit
        from ShopBuyer b
        """;

    public static IQuery FindBuyers(ISession session)
    {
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
    private const string hql = """
        select c.CustomerId as CustomerId, c.ShipTo.Street as Street
        from ShopCustomer c
        where c.ShipTo.City = :city
        """;

    public static IQuery FindCustomersInCity(ISession session, string city)
    {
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
    private const string hql = """
        select i.InvoiceId as InvoiceId, c.Name as Name
        from ShopInvoice i
            join i.Customer c
        """;

    public static IQuery FindInvoicesWithCustomer(ISession session)
    {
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
    private const string hql = """
        select distinct p.ProductId as ProductId, p.ProductName as ProductName
        from ShopProduct p
            join p.Tags t
        where t = :tag
        """;

    public static IQuery FindProductsTagged(ISession session, string tag)
    {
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
    private const string hql = """
        select p.ProductId as ProductId, p.ProductName as ProductName
        from ShopProduct p
        where p.UnitPrice > :minPrice
        """;

    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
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
  "model": "Claude (Anthropic); exact version not known to me with certainty",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity files carry their own using directives (only System.Collections.Generic where needed), since the entity shape names no implicit usings.",
    "The java.io.Serializable marker of ShopCustomer is dropped; NHibernate does not need it.",
    "Single-table hierarchy: ShopParty is abstract with discriminator column PartyType of type string (values B and V); the discriminator length is omitted because it is schema-only and the tables already exist.",
    "Java Integer ids map to int, BigDecimal to decimal, boolean to bool; nullable database columns (CreditLimit, SupplierSku, ShipStreet, ShipCity) map to nullable C# types; NOT NULL columns map to non-nullable types with null! initializers for reference types.",
    "Ids are assigned (no generator in the input), so generator class 'assigned' is used.",
    "ShopCustomer.Orders is an inverse bag keyed on CustomerId, matching mappedBy 'Customer'; ShopInvoice.Customer is a many-to-one on CustomerNumber with property-ref CustomerNumber, matching referencedColumnName.",
    "ShopCustomer.CustomerNumber is unique in the database; the unique attribute is written only for schema documentation and has no effect on the existing tables.",
    "The embedded ShopAddress is a NHibernate component with properties Street and City mapped to ShipStreet and ShipCity.",
    "ShopProduct's @SQLRestriction is mapped as the where attribute of the class element; it is assumed to apply to HQL queries on ShopProduct, as in Hibernate.",
    "ShopProduct.Tags is a set of strings in table ShopProductTags (schema {{schema}}), key ProductId, element column Tag of length 32.",
    "Java List and Set become IList and ISet with bag and set mappings; Java lazy defaults are kept as lazy collections. NHibernate's default lazy proxies for many-to-one differ from JPA's eager default; this does not change the returned rows.",
    "The HQL queries are kept as written; the NHibernate HQL grammar is assumed to accept the 'as' aliases in the select clause and the 'join p.Tags t' alias over an element collection, with 't' denoting the element.",
    "Each query class is named <MethodName>Query, because a static class cannot share the name of its method; the method has the name of the .jpql file and takes the parameters under their JPQL names.",
    "The HQL text is held as a private const in each query class and also written to the .hql file; the query methods use the const.",
    "Parameters are bound with the generic SetParameter<T>; decimal minPrice is bound with NHibernate's default decimal type, whose SQL type may differ from the BigDecimal binding of Hibernate; for comparisons on the decimal(18,2) column the result rows are expected to be the same.",
    "Query results are object[] for multi-value selects and the scalar value otherwise, following the HQL select list order; no LINQ queries are used and no SqlQuery file is needed.",
    "The mapping file contains all classes in one document; class names are fully qualified (Shop.ShopParty etc.) and the root element carries no assembly attribute.",
    "All table and set schema attributes are written as {{schema}}."
  ]
}
```