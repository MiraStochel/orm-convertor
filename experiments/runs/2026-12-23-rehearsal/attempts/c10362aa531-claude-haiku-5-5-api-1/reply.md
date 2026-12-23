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

    public virtual ShopAddress ShipTo { get; set; } = new ShopAddress();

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopParty" table="ShopParties" schema="{{schema}}" abstract="true">
    <id name="PartyId" type="int">
      <column name="PartyId" />
      <generator class="assigned" />
    </id>
    <discriminator column="PartyType" type="string" />
    <property name="Name" type="string">
      <column name="Name" length="100" not-null="true" />
    </property>
    <subclass name="Shop.ShopBuyer" discriminator-value="B">
      <property name="CreditLimit" type="decimal">
        <column name="CreditLimit" precision="18" scale="2" />
      </property>
    </subclass>
    <subclass name="Shop.ShopVendor" discriminator-value="V">
      <property name="SupplierSku" type="string">
        <column name="SupplierSku" length="32" />
      </property>
    </subclass>
  </class>

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" type="int">
      <column name="CustomerId" />
      <generator class="assigned" />
    </id>
    <property name="CustomerNumber" type="int">
      <column name="CustomerNumber" not-null="true" unique="true" />
    </property>
    <property name="Name" type="string">
      <column name="Name" length="100" not-null="true" />
    </property>
    <component name="ShipTo" class="Shop.ShopAddress">
      <property name="Street" type="string">
        <column name="ShipStreet" length="100" />
      </property>
      <property name="City" type="string">
        <column name="ShipCity" length="50" />
      </property>
    </component>
    <bag name="Orders" inverse="true" cascade="none">
      <key column="CustomerId" />
      <one-to-many class="Shop.ShopOrder" />
    </bag>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <id name="OrderId" type="int">
      <column name="OrderId" />
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId" not-null="true" />
    <property name="Amount" type="decimal">
      <column name="Amount" precision="18" scale="2" not-null="true" />
    </property>
    <property name="IsCancelled" type="boolean">
      <column name="IsCancelled" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" type="int">
      <column name="InvoiceId" />
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true" />
    <property name="Amount" type="decimal">
      <column name="Amount" precision="18" scale="2" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}" where="{alias}.IsDiscontinued = 0">
    <id name="ProductId" type="int">
      <column name="ProductId" />
      <generator class="assigned" />
    </id>
    <property name="ProductName" type="string">
      <column name="ProductName" length="100" not-null="true" />
    </property>
    <property name="UnitPrice" type="decimal">
      <column name="UnitPrice" precision="18" scale="2" not-null="true" />
    </property>
    <property name="IsDiscontinued" type="boolean">
      <column name="IsDiscontinued" not-null="true" />
    </property>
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
    private const string Hql = """
        select b.PartyId, b.Name, b.CreditLimit
        from Shop.ShopBuyer b
        """;

    public static IQuery FindBuyers(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindBuyers.hql | HqlQuery
```text
select b.PartyId, b.Name, b.CreditLimit
from Shop.ShopBuyer b
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    private const string Hql = """
        select c.CustomerId, c.ShipTo.Street
        from Shop.ShopCustomer c
        where c.ShipTo.City = :city
        """;

    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        return session.CreateQuery(Hql).SetParameter("city", city);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```text
select c.CustomerId, c.ShipTo.Street
from Shop.ShopCustomer c
where c.ShipTo.City = :city
```

FILE: FindInvoicesWithCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoicesWithCustomerQuery
{
    private const string Hql = """
        select i.InvoiceId, c.Name
        from Shop.ShopInvoice i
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
select i.InvoiceId, c.Name
from Shop.ShopInvoice i
    join i.Customer c
```

FILE: FindProductsTagged.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsTaggedQuery
{
    private const string Hql = """
        select distinct p.ProductId, p.ProductName
        from Shop.ShopProduct p
            join p.Tags t
        where t = :tag
        """;

    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        return session.CreateQuery(Hql).SetParameter("tag", tag);
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```text
select distinct p.ProductId, p.ProductName
from Shop.ShopProduct p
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
        select p.ProductId, p.ProductName
        from Shop.ShopProduct p
        where p.UnitPrice > :minPrice
        """;

    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        return session.CreateQuery(Hql).SetParameter("minPrice", minPrice);
    }
}
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```text
select p.ProductId, p.ProductName
from Shop.ShopProduct p
where p.UnitPrice > :minPrice
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Queries are written as HQL (CSharpQuery plus HqlQuery files), not as LINQ or native SQL, so no SqlQuery or CSharpLinqQuery files exist.",
    "Each C# query class is named <MethodName>Query because a member cannot carry the name of its enclosing type; the public static method carries the JPQL file name.",
    "The HQL text is embedded in each C# file as a private constant (C# raw string literal) with the same text as the .hql file.",
    "Select aliases (as PartyId, as Name, ...) were dropped from the HQL, since the caller compares object[] values by position and the aliases do not change the rows; the HQL select lists keep the original order.",
    "Entity names in HQL are fully qualified (Shop.ShopBuyer and so on), so no reliance on auto-import.",
    "ShopProduct's @SQLRestriction(\"IsDiscontinued = 0\") is mapped as the class attribute where=\"{alias}.IsDiscontinued = 0\", which NHibernate substitutes with the query alias; the restriction applies to ShopProduct in the queries, and not to the ShopProductTags collection table.",
    "ShopParty is an abstract single-table hierarchy with discriminator column PartyType (type string); the discriminator length of 1 is not written in the mapping because it only affects DDL, which the caller never runs.",
    "The Java Integer and BigDecimal fields are mapped to int and decimal in C#; the nullable columns (CreditLimit, SupplierSku, Street, City) are nullable in C# (decimal?, string?). The Java primitives boolean become bool.",
    "Ids are assigned (no @GeneratedValue in the input), so the generator is 'assigned'.",
    "ShopCustomer.Orders is a bag, inverse, keyed by ShopOrders.CustomerId, which references the primary key of ShopCustomers.",
    "ShopOrder.Customer is a many-to-one on CustomerId, referencing the primary key.",
    "ShopInvoice.Customer is a many-to-one on CustomerNumber with property-ref=\"CustomerNumber\", since the JPA JoinColumn references the unique column CustomerNumber and not the primary key.",
    "ShopProduct.Tags is a set of strings mapped to the table ShopProductTags with key ProductId and element column Tag (length 32).",
    "The Java Serializable interface of ShopCustomer was not carried over, because it has no effect on the mapping or the queries.",
    "The ShipTo embedded address is a component of class Shop.ShopAddress, with columns ShipStreet and ShipCity.",
    "Collections are declared as IList (bag) and ISet (set) with initializers; the entity classes contain no attributes, as required.",
    "The mapping file root carries no assembly attribute, as required; all table references use the placeholder {{schema}}.",
    "Parameters are set with SetParameter under the JPQL parameter names (city, tag, minPrice), with the type inferred from the .NET parameter type (string, decimal).",
    "The Java model name is not known to me exactly; the model is named as Claude by Anthropic."
  ]
}
```