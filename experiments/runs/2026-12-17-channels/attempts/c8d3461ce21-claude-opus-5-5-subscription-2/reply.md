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
    <set name="Tags" table="ShopProductTags" schema="{{schema}}" lazy="true">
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
    private const string Hql =
        "select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit " +
        "from ShopBuyer b";

    public static IQuery FindBuyers(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindBuyers.hql | HqlQuery
```sql
select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit
from ShopBuyer b
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    private const string Hql =
        "select c.CustomerId as CustomerId, c.ShipTo.Street as Street " +
        "from ShopCustomer c " +
        "where c.ShipTo.City = :city";

    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        return session.CreateQuery(Hql)
            .SetParameter("city", city, NHibernateUtil.String);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```sql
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
    private const string Hql =
        "select i.InvoiceId as InvoiceId, c.Name as Name " +
        "from ShopInvoice i " +
        "join i.Customer c";

    public static IQuery FindInvoicesWithCustomer(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindInvoicesWithCustomer.hql | HqlQuery
```sql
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
    private const string Hql =
        "select distinct p.ProductId as ProductId, p.ProductName as ProductName " +
        "from ShopProduct p " +
        "where :tag in elements(p.Tags)";

    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        return session.CreateQuery(Hql)
            .SetParameter("tag", tag, NHibernateUtil.String);
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```sql
select distinct p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p
where :tag in elements(p.Tags)
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    private const string Hql =
        "select p.ProductId as ProductId, p.ProductName as ProductName " +
        "from ShopProduct p " +
        "where p.UnitPrice > :minPrice";

    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        return session.CreateQuery(Hql)
            .SetParameter("minPrice", minPrice, NHibernateUtil.Decimal);
    }
}
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```sql
select p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p
where p.UnitPrice > :minPrice
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address as automatic context (a 'userEmail' system reminder); it was ignored and its value is not repeated here.",
    "The interface supplied a description of the environment (working directory C:\\exp-client, platform win32/Windows 11, PowerShell/Bash shells, the model name and the current date); it was ignored for the translation."
  ],
  "assumptions": [
    "Each query method lives in a public static class named <MethodName>Query, because C# forbids a member to have the same name as its enclosing type (CS0542); the method names keep the names of the JPQL files.",
    "All entities are mapped in one document, Shop.hbm.xml, with namespace=\"Shop\" and no assembly attribute; entity names in HQL are resolved through NHibernate's default auto-import.",
    "Ids without @GeneratedValue are mapped with the 'assigned' generator; Java Integer ids become C# int, since every key column is NOT NULL.",
    "The single-table hierarchy uses a String discriminator of length 1 on PartyType with the values 'B' and 'V'. ShopParty is mapped abstract=\"true\", so querying ShopBuyer filters on PartyType = 'B' as Hibernate does.",
    "@SQLRestriction(\"IsDiscontinued = 0\") is translated to the class-level where attribute of ShopProduct; it applies to the product rows only, not to the tag table, as in Hibernate.",
    "The many-to-one ShopInvoice.Customer that references the non-key unique column CustomerNumber is mapped with property-ref=\"CustomerNumber\". 'join i.Customer c' then joins on ShopInvoices.CustomerNumber = ShopCustomers.CustomerNumber.",
    "FindProductsTagged uses ':tag in elements(p.Tags)' instead of joining the value collection and comparing the join alias. Because ProductId is unique, this returns the same distinct (ProductId, ProductName) rows as the JPQL join with distinct.",
    "String parameters are bound as NHibernateUtil.String (nvarchar), which mirrors the Microsoft JDBC driver's default sendStringParametersAsUnicode=true; the VARCHAR columns are mapped as AnsiString.",
    "minPrice is bound as NHibernateUtil.Decimal. NHibernate's SQL Server driver may give a decimal parameter without declared precision its default precision and scale (scale 5), so a minPrice with more than 5 fractional digits could be rounded. For comparisons against DECIMAL(18,2) values this gives the same rows except in contrived edge cases; I assumed the callers pass prices with few decimals.",
    "The embedded ShopAddress is mapped as a component. NHibernate returns a null component when both columns are null, Hibernate does the same; the queries select its columns directly, so the rows are unaffected.",
    "Nullable reference types: NOT NULL string and entity properties are non-nullable and initialised with null!; nullable columns map to string? and decimal?.",
    "Java's Serializable on ShopCustomer has no counterpart needed in NHibernate and was dropped. The Orders collection is mapped as an inverse lazy bag (IList<ShopOrder>) keyed on ShopOrders.CustomerId."
  ]
}
```