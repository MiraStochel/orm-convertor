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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopParty" table="ShopParties" schema="{{schema}}" abstract="true">
    <id name="PartyId" column="PartyId">
      <generator class="assigned" />
    </id>
    <discriminator column="PartyType" type="string" />
    <property name="Name" column="Name" not-null="true" length="100" />

    <subclass name="ShopBuyer" discriminator-value="B">
      <property name="CreditLimit" column="CreditLimit" precision="18" scale="2" />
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
    <property name="Name" column="Name" not-null="true" length="100" />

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
    <property name="Amount" column="Amount" not-null="true" precision="18" scale="2" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true" />
    <property name="Amount" column="Amount" not-null="true" precision="18" scale="2" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}" where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" length="100" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" precision="18" scale="2" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />

    <set name="Tags" table="ShopProductTags" schema="{{schema}}">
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
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep the input names. ShopParty is kept abstract; the Java Integer ids are int, since they are assigned ids. Nullable Java/SQL columns (CreditLimit, SupplierSku, ShipTo street and city) are nullable in C#; the NOT NULL columns are non-nullable.",
    "The Java Serializable interface of ShopCustomer is dropped, since it has no effect on the mapping.",
    "Both the HQL text and the .hql file hold the query. The C# method embeds the HQL in a local constant and passes it to session.CreateQuery, because the input gives no other source for the text.",
    "The C# static class of each query is named <MethodName>Query, because a C# method cannot carry the name of its enclosing class. The method itself carries the name of the file, as required.",
    "The select aliases (`as PartyId` and so on) of the JPQL are dropped from the HQL, because NHibernate's HQL does not take them as result names. The rows still come back as object[] in select-list order, as the caller expects.",
    "Only one mapping file (Shop.hbm.xml) holds all classes, with namespace=\"Shop\" and no assembly attribute. Class references use the short names, which the namespace attribute resolves.",
    "Single-table inheritance: ShopParty is the root with discriminator column PartyType (type string); ShopBuyer has discriminator 'B' and ShopVendor 'V'. The discriminator length (1) is left out, because it does not affect queries and the DDL is not generated.",
    "@SQLRestriction(\"IsDiscontinued = 0\") on ShopProduct is mapped as the class attribute where=\"IsDiscontinued = 0\". The unqualified column is assumed to be qualified by NHibernate with the entity's alias. The restriction applies to HQL queries on ShopProduct, including the join to Tags, and not to the Tags collection itself.",
    "ShopProduct.Tags is a set of strings, mapped as a set with table ShopProductTags, key ProductId and element column Tag of length 32.",
    "ShopCustomer.Orders is a bag (IList) with the inverse side (mappedBy=\"Customer\"), key column CustomerId.",
    "ShopInvoice.Customer is a many-to-one on the CustomerNumber column with property-ref=\"CustomerNumber\", which points to the unique CustomerNumber of ShopCustomer.",
    "The Java boolean columns (IsCancelled, IsDiscontinued) are bool in C# and are mapped as not-null. Amount and UnitPrice are decimal with precision 18 and scale 2.",
    "Lazy loading is left at NHibernate's default. All mapped properties and classes are virtual or non-sealed, so proxies work.",
    "Query parameters are set with SetParameter under the JPQL names (city, tag, minPrice), with the types of the C# parameters (string, string, decimal)."
  ]
}
```