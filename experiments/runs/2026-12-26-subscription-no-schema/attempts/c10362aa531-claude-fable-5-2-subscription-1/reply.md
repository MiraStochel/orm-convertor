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
    <discriminator column="PartyType" type="String" length="1" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <subclass name="ShopBuyer" discriminator-value="B">
      <property name="CreditLimit" column="CreditLimit" type="Decimal" precision="18" scale="2" />
    </subclass>
    <subclass name="ShopVendor" discriminator-value="V">
      <property name="SupplierSku" column="SupplierSku" type="String" length="32" />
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
      <element column="Tag" type="String" length="32" />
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
    private const string Hql = "select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit from ShopBuyer b";

    public static IQuery FindBuyers(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = "select c.CustomerId as CustomerId, c.ShipTo.Street as Street from ShopCustomer c where c.ShipTo.City = :city";

    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        return session.CreateQuery(Hql).SetString("city", city);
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
    private const string Hql = "select i.InvoiceId as InvoiceId, c.Name as Name from ShopInvoice i join i.Customer c";

    public static IQuery FindInvoicesWithCustomer(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = "select distinct p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p join p.Tags t where t = :tag";

    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        return session.CreateQuery(Hql).SetString("tag", tag);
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
    private const string Hql = "select p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p where p.UnitPrice > :minPrice";

    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        // Send the parameter as decimal(38, <scale of the value>), as the JDBC driver does for a BigDecimal,
        // so that no fractional digit of the value is cut by NHibernate's default decimal parameter scale.
        int scale = (decimal.GetBits(minPrice)[3] >> 16) & 0xFF;
        var parameterType = NHibernate.Type.TypeFactory.Basic("Decimal(38," + scale + ")") ?? NHibernateUtil.Decimal;

        return session.CreateQuery(Hql).SetParameter("minPrice", minPrice, parameterType);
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt describing its environment (agent identity, working directory, platform, shell, OS version, current date, model name). It was ignored for the translation; only the model name was used, to fill in this report.",
    "The interface attached a system reminder containing the user's e-mail address. It was ignored and is not reproduced here."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate 7 and NHibernate 5 only.",
    "Each query method sits in a public static class named <MethodName>Query (for example FindBuyersQuery.FindBuyers), because a C# member cannot carry the name of its enclosing type; the method names are those of the .jpql files.",
    "All queries are written as HQL; the select aliases of the JPQL are kept, and each row is an object[] in the order of the select list.",
    "No ORDER BY was added, because the JPQL has none; the order of the rows is therefore as undefined as in the input.",
    "The identifiers have no @GeneratedValue, so they are mapped with the generator 'assigned'; Java Integer identifiers and the non-null Integer CustomerNumber are mapped as C# int.",
    "The single-table hierarchy ShopParty/ShopBuyer/ShopVendor is mapped with <discriminator column=\"PartyType\"> and <subclass discriminator-value=\"B\"/\"V\">; the abstract root keeps NHibernate's default discriminator value, which is never queried.",
    "@SQLRestriction(\"IsDiscontinued = 0\") is mapped as where=\"IsDiscontinued = 0\" on the class ShopProduct; NHibernate qualifies the column with the table alias as Hibernate does.",
    "ShopInvoice.Customer is mapped as many-to-one with property-ref=\"CustomerNumber\" (the referenced property is marked unique), so the join is made on ShopInvoices.CustomerNumber = ShopCustomers.CustomerNumber.",
    "ShopCustomer.Orders (a List without an order column) is mapped as an inverse bag; ShopProduct.Tags is mapped as a set of strings on {{schema}}.ShopProductTags.",
    "The JPA default of eager fetching for many-to-one was not reproduced (NHibernate's default lazy proxy is used); the queries select scalar values only, so the rows are not affected.",
    "String columns are mapped with NHibernate's Unicode String type and string parameters are sent as nvarchar, on the assumption that Hibernate with the Microsoft JDBC driver also sends string parameters as Unicode (the driver default sendStringParametersAsUnicode=true).",
    "The parameter minPrice is bound as decimal(38, scale of the value) instead of NHibernate's default decimal parameter (assumed to be precision 28, scale 5), to mirror how the JDBC driver sends a BigDecimal; if the precision-qualified type could not be resolved, the code falls back to NHibernateUtil.Decimal.",
    "Java BigDecimal values are returned as System.Decimal, Java Integer as System.Int32 and Java String as System.String; it is assumed the caller compares these as equal values.",
    "Entity properties for non-null columns are non-nullable (reference types initialised with null!), nullable columns use nullable types, so that the files compile without nullable warnings.",
    "The mapping document has no assembly attribute and uses namespace=\"Shop\" with unqualified class names, relying on the caller's build to supply the assembly name.",
    "{{schema}} is written unquoted as the schema attribute of every class and of the collection table, exactly as the input writes it."
  ]
}
```