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
    public virtual ShopAddress? ShipTo { get; set; }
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
select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit from ShopBuyer b
```

FILE: FindCustomersInCityQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        var query = session.CreateQuery(
            "select c.CustomerId as CustomerId, c.ShipTo.Street as Street from ShopCustomer c where c.ShipTo.City = :city");
        query.SetParameter("city", city);
        return query;
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```hql
select c.CustomerId as CustomerId, c.ShipTo.Street as Street from ShopCustomer c where c.ShipTo.City = :city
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
select i.InvoiceId as InvoiceId, c.Name as Name from ShopInvoice i join i.Customer c
```

FILE: FindProductsTaggedQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsTaggedQuery
{
    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        var query = session.CreateQuery(
            "select distinct p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p join p.Tags t where t = :tag");
        query.SetParameter("tag", tag);
        return query;
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```hql
select distinct p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p join p.Tags t where t = :tag
```

FILE: FindProductsAbovePriceQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        var query = session.CreateQuery(
            "select p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p where p.UnitPrice > :minPrice");
        query.SetParameter("minPrice", minPrice);
        return query;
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
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity names in HQL are the unqualified class names (ShopBuyer, ShopCustomer, ...), resolved through the namespace attribute of the mapping and NHibernate's default auto-import.",
    "ShopParty is mapped as the root of a single-table hierarchy with abstract=\"true\", discriminator column PartyType of type String with length 1; ShopBuyer uses discriminator value B and ShopVendor uses V. FindBuyers gets the discriminator restriction from NHibernate.",
    "The Java @SQLRestriction(\"IsDiscontinued = 0\") is mapped as the where attribute of the ShopProduct class. I assume NHibernate applies it to HQL queries and to loads of ShopProduct, as Hibernate does, and qualifies the unqualified column name with the table alias.",
    "FindProductsTagged uses 'join p.Tags t where t = :tag' with the alias t denoting the element of the value collection (ShopProductTags.Tag). I assume NHibernate's HQL accepts a value-collection alias in a where comparison; this is the least certain point of the translation.",
    "VARCHAR columns (SupplierSku, Tag) are mapped with type AnsiString and NVARCHAR columns with type String, following the worked example. The comparison in FindProductsTagged therefore binds the tag as varchar.",
    "Decimal columns carry precision 18 and scale 2 as in the Java source; DECIMAL values are mapped to C# decimal, and CreditLimit and SupplierSku are nullable in C#.",
    "The Java embeddable ShopAddress is mapped as a component named ShipTo with the columns ShipStreet and ShipCity; the C# class ShopAddress has virtual properties Street and City, and the ShipTo property is nullable.",
    "The Java OneToMany Orders (mappedBy Customer) is mapped as an inverse bag keyed by CustomerId, with default laziness. It is not used by any query.",
    "ShopInvoice.Customer is a many-to-one with property-ref to CustomerNumber, which is unique on ShopCustomer, so the join in FindInvoicesWithCustomer is on CustomerNumber as in the Java mapping.",
    "The Java field Tags, initialized to a new HashSet, is mapped as a set of strings with ISet<string> initialized to a HashSet in C#; the element column Tag is not-null, and the set table is ShopProductTags in the same schema.",
    "The Java entity classes implement Serializable; the translation drops that interface and adds no attributes, following the rule that entity classes carry no attributes. The entities carry no Equals or GetHashCode overrides because no composite keys are mapped.",
    "Non-nullable reference properties are initialized with null! to satisfy nullable reference types; the initializer is not part of the mapping.",
    "Each query class is named <FileName>Query and the method is named after the JPQL file. The HQL text in each C# file is identical to the matching .hql file. Each query method sets its named parameters with SetParameter and returns the IQuery.",
    "No native SQL query and no LINQ query is written, so no SqlQuery or CSharpLinqQuery file exists.",
    "The schema placeholder {{schema}} is written in the schema attribute of each class and set mapping, as the rules require."
  ]
}
```