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
    <id name="PartyId" column="PartyId" type="Int32">
      <generator class="assigned" />
    </id>
    <discriminator column="PartyType" type="String" not-null="true" />
    <property name="Name" column="Name" type="String" not-null="true" />
    <subclass name="ShopBuyer" discriminator-value="B">
      <property name="CreditLimit" column="CreditLimit" type="Decimal" />
    </subclass>
    <subclass name="ShopVendor" discriminator-value="V">
      <property name="SupplierSku" column="SupplierSku" type="String" />
    </subclass>
  </class>

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerNumber" column="CustomerNumber" type="Int32" not-null="true" unique="true" />
    <property name="Name" column="Name" type="String" not-null="true" />
    <component name="ShipTo" class="ShopAddress">
      <property name="Street" column="ShipStreet" type="String" />
      <property name="City" column="ShipCity" type="String" />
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
    <property name="Amount" column="Amount" type="Decimal" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true" />
    <property name="Amount" column="Amount" type="Decimal" not-null="true" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}" where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
    <set name="Tags" table="ShopProductTags" schema="{{schema}}" lazy="true">
      <key column="ProductId" />
      <element column="Tag" type="String" />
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
        const string hql =
            "select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit " +
            "from ShopBuyer b";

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
        const string hql =
            "select c.CustomerId as CustomerId, c.ShipTo.Street as Street " +
            "from ShopCustomer c " +
            "where c.ShipTo.City = :city";

        return session.CreateQuery(hql)
            .SetString("city", city);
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
        const string hql =
            "select i.InvoiceId as InvoiceId, c.Name as Name " +
            "from ShopInvoice i " +
            "join i.Customer c";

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
        const string hql =
            "select distinct p.ProductId as ProductId, p.ProductName as ProductName " +
            "from ShopProduct p " +
            "join p.Tags t " +
            "where t = :tag";

        return session.CreateQuery(hql)
            .SetString("tag", tag);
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
        const string hql =
            "select p.ProductId as ProductId, p.ProductName as ProductName " +
            "from ShopProduct p " +
            "where p.UnitPrice > :minPrice";

        return session.CreateQuery(hql)
            .SetDecimal("minPrice", minPrice);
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
  "model": "Fable 5.2 (model ID claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (agent identity, model name and ID, working directory, platform, shell, OS version, current date): only the model name was used, to fill in the 'model' field; everything else was ignored.",
    "A system reminder attached by the interface with the e-mail address of the user's account: ignored and not used."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of Hibernate ORM 7 and NHibernate 5 only.",
    "Each query method sits in a static class named <MethodName>Query (e.g. FindBuyersQuery.FindBuyers), because C# does not allow a member to carry the name of its enclosing type.",
    "All classes are mapped in one document, Shop.hbm.xml, with namespace=\"Shop\" and no assembly attribute.",
    "The identifiers have no @GeneratedValue, so they are mapped with generator 'assigned'.",
    "Java Integer identifiers and non-nullable Integer columns become int; nullable BigDecimal becomes decimal?; non-nullable BigDecimal becomes decimal; boolean becomes bool; nullable strings become string?.",
    "The abstract root ShopParty is mapped with abstract=\"true\" and no discriminator value; ShopBuyer and ShopVendor are <subclass> elements with the values 'B' and 'V' on the column PartyType.",
    "The List<ShopOrder> without an order column is mapped as an inverse <bag> (IList<ShopOrder>) keyed on CustomerId; the Set<String> is mapped as a <set> of <element> (ISet<string>) on {{schema}}.ShopProductTags.",
    "ShopInvoice.Customer is mapped with property-ref=\"CustomerNumber\", so the join goes over ShopInvoices.CustomerNumber = ShopCustomers.CustomerNumber as in the input.",
    "@SQLRestriction(\"IsDiscontinued = 0\") is translated to the class attribute where=\"IsDiscontinued = 0\", which NHibernate applies to the HQL queries over ShopProduct.",
    "'implements Serializable' on ShopCustomer is not carried over: NHibernate does not need it and the entity classes must carry no attributes.",
    "DDL-only metadata (column lengths, precision and scale) is left out of the mapping: no schema is generated, and leaving it out keeps NHibernate from narrowing parameter types to the column size.",
    "String parameters are bound with SetString (nvarchar, Unicode, as the Microsoft JDBC driver sends them by default); minPrice is bound with SetDecimal, which NHibernate sends as decimal(28,10), so minPrice is assumed to have at most 10 fractional digits.",
    "The select aliases of the JPQL are kept in the HQL; each row is an object[] in the order of the select list.",
    "In FindProductsTagged the alias of the joined value collection (join p.Tags t where t = :tag) is assumed to resolve to the element column Tag in NHibernate HQL, as it does in Hibernate.",
    "No query of the input has an ORDER BY, so the order of the rows is undefined on both sides; the comparison is assumed not to depend on it.",
    "None of the table or column names is a T-SQL reserved word, so nothing is quoted."
  ]
}
```