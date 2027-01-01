FILE: Shop.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Shop;

public abstract class ShopParty
{
    public virtual int PartyId { get; set; }
    public virtual string Name { get; set; } = null!;
}

public class ShopBuyer : ShopParty
{
    public virtual decimal? CreditLimit { get; set; }
}

public class ShopVendor : ShopParty
{
    public virtual string? SupplierSku { get; set; }
}

public class ShopAddress
{
    public virtual string? Street { get; set; }
    public virtual string? City { get; set; }
}

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual int CustomerNumber { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual ShopAddress ShipTo { get; set; } = new ShopAddress();
    public virtual IList<ShopOrder> Orders { get; set; } = new List<ShopOrder>();
}

public class ShopOrder
{
    public virtual int OrderId { get; set; }
    public virtual ShopCustomer Customer { get; set; } = null!;
    public virtual decimal Amount { get; set; }
    public virtual bool IsCancelled { get; set; }
}

public class ShopInvoice
{
    public virtual int InvoiceId { get; set; }
    public virtual ShopCustomer Customer { get; set; } = null!;
    public virtual decimal Amount { get; set; }
}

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
    <discriminator column="PartyType" type="String" />
    <property name="Name" column="Name" type="String" not-null="true" />
    <subclass name="ShopBuyer" discriminator-value="B">
      <property name="CreditLimit" type="Decimal">
        <column name="CreditLimit" precision="18" scale="2" />
      </property>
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
    <property name="Amount" type="Decimal" not-null="true">
      <column name="Amount" precision="18" scale="2" />
    </property>
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>
  <class name="ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true" />
    <property name="Amount" type="Decimal" not-null="true">
      <column name="Amount" precision="18" scale="2" />
    </property>
  </class>
  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}" where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" not-null="true" />
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
    <set name="Tags" table="ShopProductTags" schema="{{schema}}">
      <key column="ProductId" />
      <element type="AnsiString">
        <column name="Tag" length="32" />
      </element>
    </set>
  </class>
</hibernate-mapping>
```

FILE: FindBuyersQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindBuyersQuery
{
    public static IQuery FindBuyers(ISession session)
    {
        return session.CreateQuery(
            "select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit from ShopBuyer b");
    }
}
```

FILE: FindBuyers.hql | HqlQuery
```hql
select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit
from ShopBuyer b
```

FILE: FindCustomersInCityQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        return session.CreateQuery(
                "select c.CustomerId as CustomerId, c.ShipTo.Street as Street from ShopCustomer c where c.ShipTo.City = :city")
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

FILE: FindInvoicesWithCustomerQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoicesWithCustomerQuery
{
    public static IQuery FindInvoicesWithCustomer(ISession session)
    {
        return session.CreateQuery(
            "select i.InvoiceId as InvoiceId, c.Name as Name from ShopInvoice i join i.Customer c");
    }
}
```

FILE: FindInvoicesWithCustomer.hql | HqlQuery
```hql
select i.InvoiceId as InvoiceId, c.Name as Name
from ShopInvoice i
    join i.Customer c
```

FILE: FindProductsTaggedQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsTaggedQuery
{
    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        return session.CreateQuery(
                "select distinct p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p join p.Tags t where t = :tag")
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

FILE: FindProductsAbovePriceQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        return session.CreateQuery(
                "select p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p where p.UnitPrice > :minPrice")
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
  "model": "Claude, a large language model made by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are in namespace Shop and the mapping root uses namespace=\"Shop\", so HQL refers to entities by their short names through NHibernate's default auto-import.",
    "ShopParty is mapped as a single-table hierarchy (abstract root, discriminator column PartyType read as String, values B and V), matching the Java SINGLE_TABLE strategy.",
    "The Java entities have no generator annotation, so every identifier is mapped with the assigned generator; the translation only reads rows, so this does not change any query.",
    "ShopAddress is a component of ShopCustomer (columns ShipStreet and ShipCity), so c.ShipTo.City and c.ShipTo.Street are valid HQL paths.",
    "ShopCustomer.Orders is an inverse bag keyed on CustomerId, the counterpart of the Java mappedBy association; ShopOrder.Customer is a many-to-one on CustomerId.",
    "ShopInvoice.Customer is a many-to-one on CustomerNumber with property-ref=CustomerNumber, because the Java JoinColumn references the unique CustomerNumber column rather than the primary key; the foreign key in the database confirms this.",
    "The @SQLRestriction of ShopProduct is translated as the where attribute of its class mapping (IsDiscontinued = 0), which NHibernate applies to HQL queries over ShopProduct.",
    "The element collection Tags is a set with element type AnsiString (VARCHAR(32)) on table ShopProductTags, with key ProductId; the property is typed ISet<string>.",
    "The query 'join p.Tags t where t = :tag' relies on NHibernate allowing an alias of a join over a collection of scalar elements to be compared directly; I did not verify this against NHibernate 5.7.0 and it is the main risk of the translation.",
    "Parameters are bound with SetString for the string parameters and SetDecimal for minPrice, so that their types do not depend on inference.",
    "Decimal properties carry precision 18 and scale 2 through column children, matching DECIMAL(18,2) in the database.",
    "Entity properties are declared with the null-forgiving initializer where the Java field is non-nullable and with nullable reference types where the database column is nullable; no attributes are used, as the rules require.",
    "Entity-side properties of ShopCustomer and ShopAddress are initialized with new instances so that the classes compile without nullable warnings; NHibernate replaces them when loading.",
    "Query classes are named after their queries with a Query suffix (for example FindBuyersQuery), and the HQL text is kept identical in the C# string and in the .hql file.",
    "The Java Serializable marker on ShopCustomer and the Java equals and hashCode of the composite keys have no counterpart in the entity files, because attributes and extra members are not part of the required shape and the translated keys are single-column."
  ]
}
```