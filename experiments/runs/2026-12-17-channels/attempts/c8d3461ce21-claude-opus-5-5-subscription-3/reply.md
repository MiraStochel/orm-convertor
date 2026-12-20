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
    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        const string hql =
            "select c.CustomerId as CustomerId, c.ShipTo.Street as Street " +
            "from ShopCustomer c " +
            "where c.ShipTo.City = :city";
        var query = session.CreateQuery(hql);
        query.SetParameter("city", city, NHibernateUtil.String);
        return query;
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
    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        const string hql =
            "select distinct p.ProductId as ProductId, p.ProductName as ProductName " +
            "from ShopProduct p " +
            "where :tag in elements(p.Tags)";
        var query = session.CreateQuery(hql);
        query.SetParameter("tag", tag, NHibernateUtil.String);
        return query;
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
    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        const string hql =
            "select p.ProductId as ProductId, p.ProductName as ProductName " +
            "from ShopProduct p " +
            "where p.UnitPrice > :minPrice";
        var query = session.CreateQuery(hql);
        query.SetParameter("minPrice", minPrice, NHibernateUtil.Decimal);
        return query;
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
    "The interface attached a 'userEmail' context item (the user's email address, marked as private and not reproduced here); it was ignored and not used in the translation.",
    "The interface attached an environment description (working directory, platform, OS version, shell, current date, model name); it was ignored for the translation except for naming the model in this report."
  ],
  "assumptions": [
    "All entities and mappings live in one hbm.xml file (Shop.hbm.xml) with namespace=\"Shop\" and no assembly attribute.",
    "Java Integer identifiers and integer columns are mapped to C# int with the 'assigned' generator, because the tables have no identity columns and the input declares no generator.",
    "The abstract ShopParty root is mapped with abstract=\"true\" and no explicit discriminator-value; ShopBuyer and ShopVendor use the discriminator values 'B' and 'V' on the CHAR(1) column PartyType, typed String with length 1.",
    "VARCHAR columns (SupplierSku, Tag) are mapped as AnsiString and NVARCHAR columns as String; query string parameters are bound as String (nvarchar), as the Microsoft JDBC driver does by default.",
    "The ShopAddress embeddable becomes an NHibernate component named ShipTo with the properties Street (ShipStreet) and City (ShipCity).",
    "ShopInvoice.Customer, which references the non-primary-key column CustomerNumber, is mapped as a many-to-one with property-ref=\"CustomerNumber\". The HQL inner join over it joins on CustomerNumber, as Hibernate does.",
    "Hibernate's @SQLRestriction(\"IsDiscontinued = 0\") is translated into the class-level where=\"IsDiscontinued = 0\", which NHibernate applies to HQL queries over ShopProduct.",
    "In FindProductsTagged, 'join p.Tags t where t = :tag' combined with 'select distinct' is rewritten as 'where :tag in elements(p.Tags)'. This avoids depending on NHibernate's resolution of a bare value-collection alias. Because the select is distinct, the rows returned are the same.",
    "FindProductsAbovePrice binds minPrice as NHibernateUtil.Decimal. NHibernate's default decimal parameter scale may round a minPrice that has more fractional digits than that scale; such values are assumed not to occur.",
    "ShopCustomer's Java 'implements Serializable' has no counterpart in the C# class, because the classes must carry no attributes and NHibernate does not need it here.",
    "Each query class is named <MethodName>Query, because C# does not allow a member to have the same name as its enclosing type; the file is named <MethodName>.cs.",
    "Each query selects several values, so it returns one object[] per row, in the order of the select list. The select aliases are kept as in the JPQL."
  ]
}
```