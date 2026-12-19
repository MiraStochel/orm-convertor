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

FILE: ShopMappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopParty" table="ShopParties" schema="{{schema}}" abstract="true">
    <id name="PartyId" column="PartyId">
      <generator class="assigned" />
    </id>
    <discriminator type="string">
      <column name="PartyType" length="1" />
    </discriminator>
    <property name="Name" not-null="true">
      <column name="Name" length="100" />
    </property>

    <subclass name="ShopBuyer" discriminator-value="B">
      <property name="CreditLimit">
        <column name="CreditLimit" precision="18" scale="2" />
      </property>
    </subclass>

    <subclass name="ShopVendor" discriminator-value="V">
      <property name="SupplierSku">
        <column name="SupplierSku" length="32" />
      </property>
    </subclass>
  </class>

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="CustomerNumber" not-null="true" unique="true" />
    <property name="Name" not-null="true">
      <column name="Name" length="100" />
    </property>
    <component name="ShipTo" class="ShopAddress">
      <property name="Street">
        <column name="ShipStreet" length="100" />
      </property>
      <property name="City">
        <column name="ShipCity" length="50" />
      </property>
    </component>
    <bag name="Orders" inverse="true">
      <key column="CustomerId" />
      <one-to-many class="ShopOrder" />
    </bag>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <id name="OrderId" column="OrderId">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" />
    <property name="Amount" not-null="true">
      <column name="Amount" precision="18" scale="2" />
    </property>
    <property name="IsCancelled" not-null="true" />
  </class>

  <class name="ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true" />
    <property name="Amount" not-null="true">
      <column name="Amount" precision="18" scale="2" />
    </property>
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}" where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" not-null="true">
      <column name="ProductName" length="100" />
    </property>
    <property name="UnitPrice" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" />
    </property>
    <property name="IsDiscontinued" not-null="true" />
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
```text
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
        return session.CreateQuery(hql).SetString("city", city);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```text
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
```text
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
                join p.Tags t
            where t = :tag
            """;
        return session.CreateQuery(hql).SetString("tag", tag);
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```text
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
        const string hql = """
            select p.ProductId as ProductId, p.ProductName as ProductName
            from ShopProduct p
            where p.UnitPrice > :minPrice
            """;
        return session.CreateQuery(hql).SetDecimal("minPrice", minPrice);
    }
}
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```text
select p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p
where p.UnitPrice > :minPrice
```

REPORT:

```json
{
  "model": "Claude (Anthropic model; exact version not identified in this context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity and property names are kept from the Java fields; Integer ids and columns map to int, BigDecimal to decimal (decimal? where the Java field is nullable), boolean to bool. Non-nullable string properties carry a null! initializer.",
    "Java Serializable on ShopCustomer has no C# counterpart in the entity; it is dropped, since no mapping or query depends on it.",
    "No generator is named in the input, so all identifiers are mapped with the 'assigned' generator.",
    "The @SQLRestriction of ShopProduct is translated to the where attribute of the class mapping, which NHibernate applies to entity loads and HQL queries as Hibernate does.",
    "ShopParty is a single-table hierarchy: the discriminator column PartyType of length 1 is declared with a column child element, and ShopBuyer/ShopVendor are subclasses with discriminator values B and V.",
    "@Embedded ShipTo maps to a component whose columns ShipStreet (100) and ShipCity (50) are declared with column child elements; the component is nullable.",
    "ShopInvoice.Customer maps to the CustomerNumber column with property-ref CustomerNumber, since the Java join references that column; ShopCustomer.CustomerNumber is mapped unique.",
    "ShopCustomer.Orders is a List without an order column, mapped as an inverse bag keyed on CustomerId; ShopProduct.Tags is a Set mapped as a set table ShopProductTags with key ProductId and element Tag of length 32.",
    "The mapping uses the namespace attribute on hibernate-mapping so that class names are short, and no assembly attribute is written; unqualified entity names in HQL rely on NHibernate's default auto-import.",
    "All mapped tables, the collection table and the schema attributes of the classes and collections use the placeholder {{schema}}.",
    "Each query method embeds the HQL text as a raw string literal, and the identical text is also given in the .hql file; the query class names carry a Query suffix so that they do not clash with the method names.",
    "Query parameters are bound with SetString for city and tag, and with SetDecimal for minPrice, matching the Java parameter types.",
    "The join on the element collection in FindProductsTagged (join p.Tags t with where t = :tag) is assumed to be supported by NHibernate 5.7 HQL for value collections.",
    "Nullable decimal CreditLimit is left without an explicit type so that NHibernate infers the decimal type from the property.",
    "No native SQL query is used, so no SqlQuery file is produced, and no LINQ query is used, so no CSharpLinqQuery file is produced.",
    "The mapping is written to one file, ShopMappings.hbm.xml, covering all entity classes.",
    "Entity files import System.Collections.Generic explicitly, since the entity role names no implicit usings."
  ]
}
```