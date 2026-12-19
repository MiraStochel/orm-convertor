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
    <id name="PartyId" column="PartyId" type="int">
      <generator class="assigned" />
    </id>
    <discriminator type="string">
      <column name="PartyType" length="1" />
    </discriminator>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <subclass name="Shop.ShopBuyer" discriminator-value="B">
      <property name="CreditLimit" column="CreditLimit" type="decimal" precision="18" scale="2" />
    </subclass>
    <subclass name="Shop.ShopVendor" discriminator-value="V">
      <property name="SupplierSku" column="SupplierSku" type="string" length="32" />
    </subclass>
  </class>

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="CustomerNumber" column="CustomerNumber" type="int" not-null="true" unique="true" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <component name="ShipTo" class="Shop.ShopAddress">
      <property name="Street" column="ShipStreet" type="string" length="100" />
      <property name="City" column="ShipCity" type="string" length="50" />
    </component>
    <bag name="Orders" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="Shop.ShopOrder" />
    </bag>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="int">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId" not-null="true" />
    <property name="Amount" column="Amount" type="decimal" precision="18" scale="2" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId" type="int">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true" />
    <property name="Amount" column="Amount" type="decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}" where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="18" scale="2" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
    <set name="Tags" table="ShopProductTags" schema="{{schema}}">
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

public static class FindBuyersQuery
{
    private const string hql = "select b.PartyId, b.Name, b.CreditLimit from ShopBuyer b";

    public static IQuery FindBuyers(ISession session)
    {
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
    private const string hql = "select c.CustomerId, c.ShipTo.Street from ShopCustomer c where c.ShipTo.City = :city";

    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        return session.CreateQuery(hql)
            .SetParameter("city", city, NHibernateUtil.String);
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
    private const string hql = "select i.InvoiceId, c.Name from ShopInvoice i join i.Customer c";

    public static IQuery FindInvoicesWithCustomer(ISession session)
    {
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
    private const string hql = "select distinct p.ProductId, p.ProductName from ShopProduct p join p.Tags t where t = :tag";

    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        return session.CreateQuery(hql)
            .SetParameter("tag", tag, NHibernateUtil.String);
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
    private const string hql = "select p.ProductId, p.ProductName from ShopProduct p where p.UnitPrice > :minPrice";

    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        return session.CreateQuery(hql)
            .SetParameter("minPrice", minPrice, NHibernateUtil.Decimal);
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
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All queries are written as HQL through session.CreateQuery; none is a LINQ query and none is native SQL, so there are no SqlQuery files.",
    "The JPQL 'as' aliases in the select lists were dropped in the HQL, since their support in NHibernate 5.7 HQL was not certain; the result is object[] in select-list order, as the caller expects for multi-value queries.",
    "Each query C# class is named <MethodName>Query because a class cannot share the name of its method (CS0542); the method names follow the file names.",
    "The HQL text is embedded as a private const string named hql in each query class, identical to the .hql file; the .hql file is the HQL text alone.",
    "Parameters are set with explicit NHibernateUtil types: String for city and tag, Decimal for minPrice.",
    "Entity mappings use fully qualified class names (Shop.ShopParty etc.) and omit the assembly attribute, which the caller's build supplies. Short names such as ShopBuyer in HQL rely on NHibernate's default auto-import of unqualified names.",
    "Single-table inheritance: ShopParty is mapped abstract with discriminator column PartyType (string, length 1), subclasses ShopBuyer ('B') and ShopVendor ('V'). The discriminator length is given through a column child element.",
    "The JPA @SQLRestriction(\"IsDiscontinued = 0\") is mapped as the class-level where attribute of ShopProduct with the unqualified column name; it applies to entity loads and to HQL queries on ShopProduct.",
    "The element collection Tags is a set of strings in table {{schema}}.ShopProductTags, key ProductId, element column Tag (length 32).",
    "ShopCustomer.Orders is an inverse bag keyed on CustomerId, mirroring mappedBy = \"Customer\".",
    "ShopInvoice.Customer is a many-to-one on CustomerNumber with property-ref CustomerNumber, mirroring the referencedColumnName of the Java input.",
    "Java Integer ids and columns are mapped to C# int and the NHibernate type int; Java boolean to bool; BigDecimal to decimal, with nullable CreditLimit as decimal? and nullable strings as string?.",
    "Identifiers use the generator 'assigned', since the Java input has no @GeneratedValue.",
    "Non-nullable reference properties are initialised with null! to satisfy nullable reference types without changing the mapping.",
    "The Java Serializable marker on ShopCustomer has no counterpart in the C# entity, since it has no effect on the mapping.",
    "The Java field-level initialisers for the collections (new HashSet, list) are translated to property initialisers in the C# entities.",
    "Entity and query files carry their own using directives: the entity files carry System.Collections.Generic where they use its types, and each query file carries using NHibernate; the implicit usings are not relied on for entity files.",
    "The single HQL 'join p.Tags t where t = :tag' relies on NHibernate supporting an alias for a collection of basic values; this was assumed and not verified.",
    "The entity files, the mapping and the queries use the names of the Java classes and properties unchanged, and {{schema}} is written on every table name in the mapping and in the element collection table."
  ]
}
```