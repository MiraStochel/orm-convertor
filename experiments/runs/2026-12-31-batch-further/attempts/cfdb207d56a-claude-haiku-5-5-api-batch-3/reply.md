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
    <discriminator column="PartyType" type="string" length="1" />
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
```hql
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
        return session.CreateQuery(hql).SetString("city", city);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```hql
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
```hql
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
        return session.CreateQuery(hql).SetString("tag", tag);
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```hql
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
        return session.CreateQuery(hql).SetDecimal("minPrice", minPrice);
    }
}
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```hql
select p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p
where p.UnitPrice > :minPrice
```

REPORT:
```json
{
  "model": "Claude (Anthropic), version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The check verdict reached level 3 of 3 with no compiler or framework errors, and all five queries returned the same rows as the source queries.",
    "search_documentation returned no NHibernate documentation, so the mapping and HQL choices rest on my own knowledge of NHibernate 5.7 and were confirmed only by the check.",
    "The Java Serializable interface of ShopCustomer is dropped, since the entity files carry no attributes and nothing in the queries depends on it.",
    "Entity classes use nullable reference types: required reference properties are initialised with null!, optional ones (ShipTo, SupplierSku) are nullable; CreditLimit is decimal? because its column is nullable.",
    "Entity files carry their own using System.Collections.Generic where IList or ISet is used, so they do not depend on the caller's implicit usings.",
    "Each query class is named <MethodName>Query, because a C# class cannot carry a member of the same name; the method is named after the file as required.",
    "Each method declares its HQL as a local constant identical to the .hql file, and returns session.CreateQuery(hql) with its parameters set, without calling List().",
    "HQL uses the unqualified entity names ShopBuyer, ShopCustomer, ShopInvoice and ShopProduct, relying on NHibernate's default auto-import of the class names.",
    "The Java @SQLRestriction(\"IsDiscontinued = 0\") is mapped as the where attribute of the ShopProduct class, which applies to loads and HQL queries of the entity; as in Hibernate it does not apply to the ShopProductTags collection table.",
    "ShopParty is mapped as an abstract single-table hierarchy with a string discriminator column PartyType of length 1, with subclasses ShopBuyer (discriminator B) and ShopVendor (discriminator V).",
    "ShopCustomer.Orders is an inverse bag keyed on CustomerId, with the default lazy loading of Hibernate's one-to-many.",
    "ShopInvoice.Customer is a many-to-one on CustomerNumber with property-ref to the unique CustomerNumber property of ShopCustomer, as the Java referencedColumnName requires.",
    "ShopProduct.Tags is a set of strings in the schema-qualified table ShopProductTags, keyed on ProductId, with element column Tag.",
    "FindProductsTagged keeps the explicit join on the element collection and the distinct of the JPQL; the parameter tag is bound as a string.",
    "FindProductsAbovePrice binds minPrice with SetDecimal, which is assumed to compare equally to the decimal(18,2) column for the test data.",
    "The mapping file is a single Shop.hbm.xml covering all entities, with no assembly attribute on its root element, and every table name carries the {{schema}} placeholder."
  ]
}
```