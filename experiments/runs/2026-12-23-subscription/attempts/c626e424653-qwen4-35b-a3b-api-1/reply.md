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

    // Left unmapped on purpose: NHibernate's <many-to-one> always joins the
    // foreign key column to the primary key of the target class, and this
    // association points at the non-primary unique column
    // {{schema}}.ShopCustomers.CustomerNumber. The rows of
    // FindInvoicesWithCustomer are produced by the native SQL query instead.
    public virtual ShopCustomer? Customer { get; set; }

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">

  <class name="Shop.ShopParty" table="{{schema}}.ShopParties" abstract="true">
    <id name="PartyId" column="PartyId" type="Int32">
      <generator class="native"/>
    </id>
    <discriminator column="PartyType" type="String"/>
    <property name="Name" column="Name" type="String" length="100" not-null="true"/>

    <subclass name="Shop.ShopBuyer" discriminator-value="B">
      <property name="CreditLimit" column="CreditLimit" type="Decimal" precision="18" scale="2"/>
    </subclass>

    <subclass name="Shop.ShopVendor" discriminator-value="V">
      <property name="SupplierSku" column="SupplierSku" type="String" length="32"/>
    </subclass>
  </class>

  <class name="Shop.ShopCustomer" table="{{schema}}.ShopCustomers">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="native"/>
    </id>
    <property name="CustomerNumber" column="CustomerNumber" type="Int32" not-null="true" unique="true"/>
    <property name="Name" column="Name" type="String" length="100" not-null="true"/>
    <component name="ShipTo" class="Shop.ShopAddress">
      <property name="Street" column="ShipStreet" type="String" length="100"/>
      <property name="City" column="ShipCity" type="String" length="50"/>
    </component>
    <bag name="Orders" inverse="true" lazy="true">
      <key column="CustomerId"/>
      <one-to-many class="Shop.ShopOrder"/>
    </bag>
  </class>

  <class name="Shop.ShopOrder" table="{{schema}}.ShopOrders">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="native"/>
    </id>
    <many-to-one name="Customer" class="Shop.ShopCustomer" column="CustomerId" not-null="true"/>
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true"/>
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true"/>
  </class>

  <class name="Shop.ShopInvoice" table="{{schema}}.ShopInvoices">
    <id name="InvoiceId" column="InvoiceId" type="Int32">
      <generator class="native"/>
    </id>
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true"/>
  </class>

  <class name="Shop.ShopProduct" table="{{schema}}.ShopProducts">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="native"/>
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true"/>
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="2" not-null="true"/>
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true"/>
    <set name="Tags" table="{{schema}}.ShopProductTags" lazy="true">
      <key column="ProductId"/>
      <element column="Tag" type="String" length="32"/>
    </set>
  </class>

</hibernate-mapping>
```

FILE: FindBuyers.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

// The enclosing type is named FindBuyersQueries, not FindBuyers: C# forbids a
// member whose name equals that of its enclosing type (CS0542), and the method
// keeps the name the JPQL file gives it.
public static class FindBuyersQueries
{
    public static IQuery FindBuyers(ISession session)
    {
        return session.CreateQuery(
            "select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit " +
            "from ShopBuyer b");
    }
}
```

FILE: FindBuyers.hql | HqlQuery
```
select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit
from ShopBuyer b
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQueries
{
    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        return session.CreateQuery(
            "select c.CustomerId as CustomerId, c.ShipTo.Street as Street " +
            "from ShopCustomer c " +
            "where c.ShipTo.City = :city")
            .SetString("city", city);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```
select c.CustomerId as CustomerId, c.ShipTo.Street as Street
from ShopCustomer c
where c.ShipTo.City = :city
```

FILE: FindInvoicesWithCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoicesWithCustomerQueries
{
    public static IQuery FindInvoicesWithCustomer(ISession session)
    {
        return session.CreateSQLQuery(
            "select i.[InvoiceId] as [InvoiceId], c.[Name] as [Name] " +
            "from [{{schema}}].[ShopInvoices] as i " +
            "inner join [{{schema}}].[ShopCustomers] as c on c.[CustomerNumber] = i.[CustomerNumber]");
    }
}
```

FILE: FindInvoicesWithCustomer.sql | SqlQuery
```sql
select i.[InvoiceId] as [InvoiceId], c.[Name] as [Name]
from [{{schema}}].[ShopInvoices] as i
inner join [{{schema}}].[ShopCustomers] as c on c.[CustomerNumber] = i.[CustomerNumber]
```

FILE: FindProductsTagged.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsTaggedQueries
{
    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        return session.CreateQuery(
            "select distinct p.ProductId as ProductId, p.ProductName as ProductName " +
            "from ShopProduct p " +
            "join p.Tags t " +
            "where t = :tag and p.IsDiscontinued = 0")
            .SetString("tag", tag);
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```
select distinct p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p
    join p.Tags t
where t = :tag
  and p.IsDiscontinued = 0
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsAbovePriceQueries
{
    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        return session.CreateQuery(
            "select p.ProductId as ProductId, p.ProductName as ProductName " +
            "from ShopProduct p " +
            "where p.IsDiscontinued = 0 and p.UnitPrice > :minPrice")
            .SetDecimal("minPrice", minPrice);
    }
}
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```
select p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p
where p.IsDiscontinued = 0
  and p.UnitPrice > :minPrice
```

REPORT:

```json
{
  "model": "Claude Opus 4 (claude-opus-4-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The enclosing static class of each query method is named '<MethodName>Queries' (for example FindBuyersQueries), because C# forbids a member whose name is the same as its enclosing type's name (CS0542) and the method itself must keep the name the .jpql file gives it. The method names, their parameters and the .cs file names are unchanged.",
    "NHibernate 5.7 mapping XML has no equivalent of JPA @SQLRestriction, so the restriction 'IsDiscontinued = 0' that Hibernate applies to every ShopProduct query is written explicitly into the two HQL queries over ShopProduct; the returned rows are the same.",
    "NHibernate's <many-to-one> always joins its column to the primary key of the target class and offers no property-ref / referenced-column equivalent, so ShopInvoice.Customer (foreign key to the non-primary unique column ShopCustomers.CustomerNumber) cannot be mapped as an association. The CLR property is kept but left unmapped, and FindInvoicesWithCustomer is written as native T-SQL (session.CreateSQLQuery) that performs the same inner join on CustomerNumber and returns object[] rows in the JPQL select-list order.",
    "Java Integer identifiers (NOT NULL primary keys) are typed as non-nullable int with the NHibernate 'native' generator; no inserts/updates are performed, so the generator is irrelevant to the results. BigDecimal maps to decimal / decimal?, boolean to bool, String to string / string?.",
    "ShopAddress is mapped as an NHibernate <component> named ShipTo, so the JPQL paths c.ShipTo.Street and c.ShipTo.City translate directly.",
    "ShopProduct.Tags (Set<String>, @ElementCollection) is mapped as a lazy <set> of <element> in {{schema}}.ShopProductTags keyed on ProductId; the JPQL 'join p.Tags t' is kept as an HQL inner join aliasing the element.",
    "The single-table hierarchy uses <discriminator column=\"PartyType\" type=\"String\"/> on the abstract root with <subclass> discriminator values 'B' and 'V'; no length attribute is given because NHibernate's discriminator element has no such attribute and it only affects schema generation, which the caller does not perform.",
    "The HQL uses short entity names, relying on auto-import=\"true\" set on the mapping root (all entities live in the namespace Shop).",
    "The placeholder {{schema}} is written into every table reference (class table attributes, collection table attribute and the native SQL), enclosed in brackets as in the input DDL.",
    "Select-list aliases (as PartyId, as Name, ...) are kept from the JPQL; they do not change the object[] result shape.",
    "No ORDER BY was added: the JPQL queries have none, so row order is left to the database for both the original and the translation.",
    "I used no tool: no search, no link, no repository, no code execution, no file reading or writing; no context beyond this message was supplied by my interface."
  ]
}
```