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
    <discriminator column="PartyType" type="String" length="1" not-null="true" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />

    <subclass name="ShopBuyer" discriminator-value="B">
      <property name="CreditLimit" column="CreditLimit" type="Decimal" precision="18" scale="2" />
    </subclass>

    <subclass name="ShopVendor" discriminator-value="V">
      <property name="SupplierSku" column="SupplierSku" type="AnsiString" length="32" />
    </subclass>
  </class>

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerNumber" column="CustomerNumber" type="Int32" not-null="true" unique="true" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <component name="ShipTo" class="ShopAddress">
      <property name="Street" column="ShipStreet" type="String" length="100" />
      <property name="City" column="ShipCity" type="String" length="50" />
    </component>
    <bag name="Orders" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="ShopOrder" />
    </bag>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" />
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true" />
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}" where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="2" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
    <set name="Tags" table="ShopProductTags" schema="{{schema}}">
      <key column="ProductId" />
      <element column="Tag" type="AnsiString" length="32" not-null="true" />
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
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface containing the user's account e-mail address; it was ignored and not used in the translation.",
    "An environment block from the interface (working directory, platform, shell, OS version, current date, model name); it was ignored and not used in the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate ORM 7 and NHibernate 5 only.",
    "All entities are mapped in one document, Shop.hbm.xml, with namespace=\"Shop\" and no assembly attribute; auto-import is left at its default so the HQL uses unqualified entity names.",
    "The schema placeholder {{schema}} is written unquoted on every class and on the Tags collection table, as the input writes it.",
    "A C# member cannot carry the name of its enclosing type, so each query method sits in a static class named <MethodName>Query (for example FindBuyersQuery.FindBuyers).",
    "The select aliases of the JPQL are kept in the HQL; every query selects several values and returns object[] rows in select-list order.",
    "Parameters are bound with explicit types (SetString, SetDecimal) rather than with types inferred from the mapping. They are then sent as nvarchar(4000) and as a decimal not limited to the scale 2 of the column, which is closest to how Hibernate binds String and BigDecimal over the Microsoft JDBC driver with its default settings.",
    "In FindProductsTagged the explicit SetString also avoids the type that NHibernate would otherwise infer for a parameter compared with the alias of a value collection.",
    "The JPQL has no ORDER BY, so row order is not defined on either side; the HQL keeps the same join shape so that SQL Server is likely to choose the same plan.",
    "@SQLRestriction(\"IsDiscontinued = 0\") is translated to where=\"IsDiscontinued = 0\" on the ShopProduct class.",
    "The @ManyToOne with referencedColumnName=\"CustomerNumber\" is translated to a many-to-one with property-ref=\"CustomerNumber\"; ShopCustomer.CustomerNumber is marked unique.",
    "The @OneToMany(mappedBy) List without an order column is translated to an inverse bag typed IList<ShopOrder>; the element collection Set<String> is translated to a set typed ISet<string>.",
    "Identifiers have no generator in the input, so they are mapped with generator class assigned.",
    "Java Integer identifiers and the NOT NULL CustomerNumber are mapped as int, BigDecimal as decimal (decimal? for the nullable CreditLimit), boolean as bool, and nullable strings as string?.",
    "The VARCHAR columns SupplierSku and Tag are mapped as AnsiString; the CHAR(1) discriminator is mapped as String with the values 'B' and 'V'.",
    "java.io.Serializable on ShopCustomer is not carried over, because the entity classes must have no attributes and NHibernate does not need it for property-ref.",
    "JPA's default eager fetching of @ManyToOne is not reproduced; NHibernate defaults are kept, which does not change the rows of these scalar queries.",
    "Orders is initialised to an empty list (the Java field is uninitialised) and Tags to an empty HashSet, to satisfy nullable reference types.",
    "Entity files that use collections carry an explicit using System.Collections.Generic; although the implicit usings also supply it."
  ]
}
```