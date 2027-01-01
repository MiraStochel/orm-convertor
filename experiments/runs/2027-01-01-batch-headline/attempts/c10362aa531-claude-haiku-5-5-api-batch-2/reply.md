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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopParty" table="ShopParties" schema="{{schema}}" abstract="true">
    <id name="PartyId" column="PartyId">
      <generator class="assigned" />
    </id>
    <discriminator column="PartyType" type="String" />
    <property name="Name" not-null="true">
      <column name="Name" length="100" />
    </property>

    <subclass name="ShopBuyer" discriminator-value="B">
      <property name="CreditLimit">
        <column name="CreditLimit" precision="18" scale="2" />
      </property>
    </subclass>

    <subclass name="ShopVendor" discriminator-value="V">
      <property name="SupplierSku">
        <column name="SupplierSku" length="32" />
      </property>
    </subclass>
  </class>

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="CustomerNumber" column="CustomerNumber" not-null="true" unique="true" />
    <property name="Name" not-null="true">
      <column name="Name" length="100" />
    </property>
    <component name="ShipTo" class="ShopAddress">
      <property name="Street">
        <column name="ShipStreet" length="100" />
      </property>
      <property name="City">
        <column name="ShipCity" length="50" />
      </property>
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
    <property name="ProductName" not-null="true">
      <column name="ProductName" length="100" />
    </property>
    <property name="UnitPrice" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
    <set name="Tags" table="ShopProductTags" schema="{{schema}}">
      <key column="ProductId" />
      <element type="String">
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
```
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
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("city", city);
        return query;
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```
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
```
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
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("tag", tag);
        return query;
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```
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
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("minPrice", minPrice);
        return query;
    }
}
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```
select p.ProductId, p.ProductName from ShopProduct p where p.UnitPrice > :minPrice
```

REPORT:

```json
{
  "model": "Claude, large language model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes, the mapping and the query files use the namespace Shop, taken from the package of the input; the mapping uses namespace=\"Shop\" so class names stay short.",
    "Every table name carries the placeholder {{schema}} in the mapping, including the element-collection table ShopProductTags.",
    "Single-table inheritance: ShopParty is the abstract root with discriminator column PartyType of type String; ShopBuyer has discriminator value B and ShopVendor has V. The discriminator length of 1 is not written, because the caller creates no DDL and the length does not affect queries.",
    "The subclass columns CreditLimit and SupplierSku are left nullable in the mapping, since single-table subclass columns hold nulls for the other subclass; not-null is set only on root properties and on the columns that the input declares non-nullable.",
    "The @SQLRestriction(\"IsDiscontinued = 0\") of ShopProduct is translated to the where attribute of the class mapping; NHibernate applies it to ShopProduct in HQL from clauses, as Hibernate applies the restriction there.",
    "The join of p.Tags with alias t is kept as the JPQL has it, relying on NHibernate's support for joining an element collection of values with an alias that denotes the element; the query is not rewritten to elements(), so this is the one construct whose support I could not verify from memory.",
    "Select lists carry no 'as' aliases in HQL, since I was not certain NHibernate's HQL parser accepts them; the object[] rows keep the order of the select list, so the values are the same.",
    "Integer keys are mapped as int with the assigned generator, since the input has no generation strategy; nullable Java types (CreditLimit, SupplierSku, the address fields) are C# nullable, and the other Java fields are non-nullable C# types.",
    "ShopCustomer does not implement Serializable, since the mapping does not depend on it and NHibernate does not require it.",
    "Orders is mapped as an inverse bag keyed by CustomerId, matching mappedBy=\"Customer\"; the bag is an IList, as the Java List is.",
    "ShopInvoice joins ShopCustomer through property-ref CustomerNumber, which is unique in the mapping, matching referencedColumnName=\"CustomerNumber\".",
    "Parameter types are taken from the parameter values (string for city and tag, decimal for minPrice), as NHibernate infers them from the comparison with the mapped property.",
    "Each query class is named <MethodName>Query, because a static class cannot share the name of its method; the method name is the name of the file and of the JPQL file, as the task requires.",
    "Entity files carry the using directive for System.Collections.Generic where they use IList, ISet or HashSet, since the caller's implicit usings apply only to the query files.",
    "The query files use HQL, so no LINQ file and no SQL file are produced."
  ]
}
```