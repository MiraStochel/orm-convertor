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
        const string hql = """
            select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit
            from ShopBuyer b
            """;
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
        const string hql = """
            select c.CustomerId as CustomerId, c.ShipTo.Street as Street
            from ShopCustomer c
            where c.ShipTo.City = :city
            """;
        return session.CreateQuery(hql)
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
    public static IQuery FindInvoicesWithCustomer(ISession session)
    {
        const string hql = """
            select i.InvoiceId as InvoiceId, c.Name as Name
            from ShopInvoice i
                join i.Customer c
            """;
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
        const string hql = """
            select distinct p.ProductId as ProductId, p.ProductName as ProductName
            from ShopProduct p
            where :tag in elements(p.Tags)
            """;
        return session.CreateQuery(hql)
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
using System.Data;
using NHibernate;
using NHibernate.SqlTypes;
using NHibernate.Type;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        const string hql = """
            select p.ProductId as ProductId, p.ProductName as ProductName
            from ShopProduct p
            where p.UnitPrice > :minPrice
            """;
        var parameterType = new DecimalType(new SqlType(DbType.Decimal, (byte)38, minPrice.Scale));
        return session.CreateQuery(hql)
            .SetParameter("minPrice", minPrice, parameterType);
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
    "The interface attached a system reminder carrying the user's account email address. It was not used, and it is not repeated here.",
    "The interface supplied environment details: working directory, platform, OS version, shell, current date and model identity. Only the model identity was used, for the 'model' field of this report."
  ],
  "assumptions": [
    "All entities use assigned identifiers (int), because the input declares @Id without @GeneratedValue.",
    "Every query class is named <MethodName>Query (for example FindBuyersQuery). C# forbids a member named like its enclosing class. The method names are exactly the JPQL file names.",
    "The abstract root ShopParty is mapped with abstract=\"true\" and no explicit discriminator value. Queries on ShopBuyer/ShopVendor filter on PartyType = 'B' / 'V', as Hibernate's single-table mapping does.",
    "The discriminator is mapped as String of length 1 on the CHAR(1) column PartyType.",
    "SupplierSku and Tag are mapped as AnsiString, matching their VARCHAR columns. Name, ShipStreet and ShipCity are mapped as String, matching their NVARCHAR columns.",
    "Hibernate's @SQLRestriction(\"IsDiscontinued = 0\") on ShopProduct is translated to the class-level where=\"IsDiscontinued = 0\". Like the original, it applies to entity queries and not to the tag collection table.",
    "The ShipTo embeddable is mapped as an NHibernate component on the columns ShipStreet and ShipCity.",
    "The ManyToOne from ShopInvoice to ShopCustomer over the non-primary-key column CustomerNumber is mapped with property-ref=\"CustomerNumber\". CustomerNumber is marked unique.",
    "The Orders one-to-many (mappedBy Customer) is mapped as an inverse bag keyed on CustomerId. Java's Serializable marker on ShopCustomer has no NHibernate counterpart and is dropped, because entity classes carry no attributes.",
    "FindProductsTagged writes the JPQL 'join p.Tags t where t = :tag' as ':tag in elements(p.Tags)' and keeps 'distinct'. This returns the same distinct (ProductId, ProductName) rows: each product that has the tag, restricted to non-discontinued products.",
    "The string parameters city and tag are bound as NHibernate String (nvarchar). This mirrors the Hibernate/mssql-jdbc default of sending string parameters as Unicode.",
    "minPrice is bound as a decimal of precision 38 with the scale of the value passed. NHibernate therefore does not round it to the mapped scale of UnitPrice (2) or to a default scale before the comparison, matching JDBC's BigDecimal binding.",
    "Non-null string properties are declared as non-nullable string initialised with null!. Nullable columns use string? or decimal?. The ShipTo component is declared nullable, because NHibernate sets it to null when both of its columns are null.",
    "No query has an ORDER BY, so row order is assumed not to matter for the comparison."
  ]
}
```