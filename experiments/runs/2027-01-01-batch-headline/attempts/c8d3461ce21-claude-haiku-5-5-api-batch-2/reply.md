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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="true">

  <class name="Shop.ShopParty" table="ShopParties" schema="{{schema}}" abstract="true">
    <id name="PartyId" type="int" column="PartyId">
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
    <id name="CustomerId" type="int" column="CustomerId">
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
    <id name="OrderId" type="int" column="OrderId">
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
    <id name="InvoiceId" type="int" column="InvoiceId">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true" />
    <property name="Amount" type="decimal">
      <column name="Amount" precision="18" scale="2" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}" where="IsDiscontinued = 0">
    <id name="ProductId" type="int" column="ProductId">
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
    <set name="Tags" table="ShopProductTags" schema="{{schema}}" lazy="true">
      <key column="ProductId" />
      <element type="string">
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
        const string hql = "select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit from ShopBuyer b";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindBuyers.hql | HqlQuery
```hql
select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit from ShopBuyer b
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        const string hql = "select c.CustomerId as CustomerId, c.ShipTo.Street as Street from ShopCustomer c where c.ShipTo.City = :city";
        return session.CreateQuery(hql).SetParameter("city", city);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```hql
select c.CustomerId as CustomerId, c.ShipTo.Street as Street from ShopCustomer c where c.ShipTo.City = :city
```

FILE: FindInvoicesWithCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoicesWithCustomerQuery
{
    public static IQuery FindInvoicesWithCustomer(ISession session)
    {
        const string hql = "select i.InvoiceId as InvoiceId, c.Name as Name from ShopInvoice i join i.Customer c";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInvoicesWithCustomer.hql | HqlQuery
```hql
select i.InvoiceId as InvoiceId, c.Name as Name from ShopInvoice i join i.Customer c
```

FILE: FindProductsTagged.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsTaggedQuery
{
    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        const string hql = "select distinct p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p join p.Tags t where t = :tag";
        return session.CreateQuery(hql).SetParameter("tag", tag);
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```hql
select distinct p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p join p.Tags t where t = :tag
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        const string hql = "select p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p where p.UnitPrice > :minPrice";
        return session.CreateQuery(hql).SetParameter("minPrice", minPrice);
    }
}
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```hql
select p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p where p.UnitPrice > :minPrice
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes keep the Java names and are placed in namespace Shop; the NHibernate entity names are the full class names (Shop.ShopBuyer and so on), and HQL uses the short names through auto-import, which is the default.",
    "ShopParty is mapped as an abstract root of a single-table hierarchy with discriminator column PartyType (type string); ShopBuyer has discriminator value B and ShopVendor has V, as in the Java code.",
    "All identifiers are mapped with the assigned generator, since the Java code has no generation strategy.",
    "Java Integer and boolean types are mapped to C# int and bool, with NHibernate types int and boolean; nullable columns (CreditLimit, SupplierSku, ShipStreet, ShipCity) are nullable in C#; the Java Serializable interface on ShopCustomer was not carried over because it has no effect on mapping or queries.",
    "ShopCustomer.ShipTo is a component over the ShipStreet and ShipCity columns, so the HQL paths c.ShipTo.City and c.ShipTo.Street are used.",
    "ShopCustomer.Orders is an inverse bag keyed on CustomerId; ShopOrder.Customer is a many-to-one on CustomerId.",
    "ShopInvoice.Customer is a many-to-one on the CustomerNumber column with property-ref CustomerNumber, because the foreign key references ShopCustomers.CustomerNumber and not the primary key.",
    "ShopProduct's @SQLRestriction(\"IsDiscontinued = 0\") is mapped as the where attribute of the class, which NHibernate applies to ShopProduct in HQL queries, including its use in the join to the tags.",
    "Tags is a set of strings in the table ShopProductTags, with key ProductId and element column Tag (length 32).",
    "The HQL keeps the select aliases of the JPQL; they do not change the object[] rows.",
    "Each query class is named MethodName followed by Query, because a class may not have the same name as its method; the method takes ISession and then one parameter per named parameter of the JPQL.",
    "The HQL text is embedded as a local constant in each .cs file, and the identical text is also given as the .hql file.",
    "The parameter minPrice is set with SetParameter without an explicit type; NHibernate takes the expected type from the comparison with UnitPrice (decimal(18,2)), so the parameter is compared at the column's scale.",
    "The mapping uses the attribute name column only where a child column element cannot carry the length or precision; all lengths and precisions are given in child column elements.",
    "The mapping document has no assembly attribute on the root element, and all table and collection references carry the schema placeholder {{schema}}.",
    "No native SQL query is needed, so no SqlQuery file is given.",
    "The discriminator is mapped with the type string and the column PartyType; no length or sql-type is given in the mapping, since no DDL is generated."
  ]
}
```