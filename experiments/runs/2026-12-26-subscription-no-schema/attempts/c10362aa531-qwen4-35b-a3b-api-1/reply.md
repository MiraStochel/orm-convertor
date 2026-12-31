FILE: ShopParty.cs | CSharpEntity
```
namespace Shop;

public abstract class ShopParty
{
    public virtual int PartyId { get; set; }

    public virtual string Name { get; set; } = null!;
}
```

FILE: ShopBuyer.cs | CSharpEntity
```
namespace Shop;

public class ShopBuyer : ShopParty
{
    public virtual decimal? CreditLimit { get; set; }
}
```

FILE: ShopVendor.cs | CSharpEntity
```
namespace Shop;

public class ShopVendor : ShopParty
{
    public virtual string? SupplierSku { get; set; }
}
```

FILE: ShopAddress.cs | CSharpEntity
```
namespace Shop;

public class ShopAddress
{
    public virtual string? Street { get; set; }

    public virtual string? City { get; set; }
}
```

FILE: ShopCustomer.cs | CSharpEntity
```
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
```
namespace Shop;

public class ShopOrder
{
    public virtual int OrderId { get; set; }

    public virtual ShopCustomer? Customer { get; set; }

    public virtual decimal Amount { get; set; }

    public virtual bool IsCancelled { get; set; }
}
```

FILE: ShopInvoice.cs | CSharpEntity
```
namespace Shop;

public class ShopInvoice
{
    public virtual int InvoiceId { get; set; }

    public virtual ShopCustomer? Customer { get; set; }

    public virtual decimal Amount { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```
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
```
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">

  <class name="ShopParty" table="ShopParties" schema="{{schema}}" abstract="true">
    <id name="PartyId" column="PartyId" type="Int32">
      <generator class="assigned"/>
    </id>
    <discriminator column="PartyType" type="String" length="1" not-null="true"/>
    <property name="Name" column="Name" type="String" length="100" not-null="true"/>
    <subclass name="ShopBuyer" extends="ShopParty" discriminator-value="B">
      <property name="CreditLimit" column="CreditLimit" type="Decimal" precision="18" scale="2"/>
    </subclass>
    <subclass name="ShopVendor" extends="ShopParty" discriminator-value="V">
      <property name="SupplierSku" column="SupplierSku" type="String" length="32"/>
    </subclass>
  </class>

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="CustomerNumber" column="CustomerNumber" type="Int32" not-null="true" unique="true"/>
    <property name="Name" column="Name" type="String" length="100" not-null="true"/>
    <component name="ShipTo" class="ShopAddress">
      <property name="Street" column="ShipStreet" type="String" length="100"/>
      <property name="City" column="ShipCity" type="String" length="50"/>
    </component>
    <bag name="Orders" inverse="true">
      <key column="CustomerId"/>
    </bag>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned"/>
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true"/>
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true"/>
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true"/>
  </class>

  <class name="ShopInvoice" table="ShopInvoices" schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned"/>
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true"/>
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true"/>
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true"/>
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="2" not-null="true"/>
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true"/>
    <set name="Tags" table="ShopProductTags" schema="{{schema}}">
      <key column="ProductId"/>
      <element column="Tag" type="String" length="32"/>
    </set>
  </class>

</hibernate-mapping>
```

FILE: FindBuyers.cs | CSharpQuery
```
using NHibernate;

namespace Shop;

public static class FindBuyersQuery
{
    public static IQuery FindBuyers(ISession session)
    {
        return session.CreateQuery("select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit from ShopBuyer b");
    }
}
```

FILE: FindBuyers.hql | HqlQuery
```
select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit from ShopBuyer b
```

FILE: FindCustomersInCity.cs | CSharpQuery
```
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        return session.CreateQuery("select c.CustomerId as CustomerId, c.ShipTo.Street as Street from ShopCustomer c where c.ShipTo.City = :city")
            .SetParameter("city", city);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```
select c.CustomerId as CustomerId, c.ShipTo.Street as Street from ShopCustomer c where c.ShipTo.City = :city
```

FILE: FindInvoicesWithCustomer.cs | CSharpQuery
```
using NHibernate;

namespace Shop;

public static class FindInvoicesWithCustomerQuery
{
    public static IQuery FindInvoicesWithCustomer(ISession session)
    {
        return session.CreateQuery("select i.InvoiceId as InvoiceId, c.Name as Name from ShopInvoice i join i.Customer c");
    }
}
```

FILE: FindInvoicesWithCustomer.hql | HqlQuery
```
select i.InvoiceId as InvoiceId, c.Name as Name from ShopInvoice i join i.Customer c
```

FILE: FindProductsTagged.cs | CSharpQuery
```
using NHibernate;

namespace Shop;

public static class FindProductsTaggedQuery
{
    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        return session.CreateQuery("select distinct p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p join p.Tags t where t = :tag and p.IsDiscontinued = false")
            .SetParameter("tag", tag);
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```
select distinct p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p join p.Tags t where t = :tag and p.IsDiscontinued = false
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```
using NHibernate;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        return session.CreateQuery("select p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p where p.UnitPrice > :minPrice and p.IsDiscontinued = false")
            .SetParameter("minPrice", minPrice);
    }
}
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```
select p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p where p.UnitPrice > :minPrice and p.IsDiscontinued = false
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not self-identifiable from within the conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Hibernate's @SQLRestriction(\"IsDiscontinued = 0\") has no NHibernate 5.7 hbm.xml equivalent (there is no class-level where clause, and the caller registers no filters), so the restriction is added explicitly as 'p.IsDiscontinued = false' to the two queries rooted at ShopProduct (FindProductsTagged, FindProductsAbovePrice).",
    "ShopInvoice.Customer is mapped with property-ref=\"CustomerNumber\" on the many-to-one so the association joins ShopInvoices.CustomerNumber to ShopCustomers.CustomerNumber, mirroring the JPQL referencedColumnName; assumed supported by NHibernate 5.7.",
    "The single-table discriminator is declared as <discriminator column=\"PartyType\" type=\"String\" length=\"1\" not-null=\"true\"/> on the abstract root with discriminator-value \"B\"/\"V\" on the subclasses; assumed to be a string discriminator matching DiscriminatorType.STRING (NHibernate ignores unrecognized discriminator attributes, and string is the default discriminator type).",
    "The element-collection table ShopProductTags carries schema=\"{{schema}}\" on the <set> element; assumed NHibernate applies the schema attribute to collection tables.",
    "ShopAddress is not mapped as an entity; it exists only as the component class referenced by <component name=\"ShipTo\" class=\"ShopAddress\"> on ShopCustomer.",
    "HQL refers to entities by simple name, relying on the root's auto-import=\"true\" (NHibernate's default); the caller supplies the mapping assembly, so simple class names resolve.",
    "The query-holder static classes are named <QueryName>Query so that no member carries the name of its enclosing type; the public static method names are exactly the JPQL file names (FindBuyers, FindCustomersInCity, FindInvoicesWithCustomer, FindProductsTagged, FindProductsAbovePrice).",
    "Type correspondences: Integer -> Int32, BigDecimal -> Decimal (System.Decimal), boolean -> Boolean, String -> String; identifiers use <generator class=\"assigned\"/> because the input declares no generation strategy.",
    "Java List -> NHibernate <bag> with inverse=\"true\" (mappedBy), Set<String> -> <set> with <element>; required (not-null) strings are declared as 'string' with '= null!;' initializers and optional strings as 'string?' to satisfy nullable reference types.",
    "The element collection is joined in HQL as 'join p.Tags t', mirroring the JPQL.",
    "No ORDER BY clause is added because the JPQL has none; multi-select HQL returns one object[] per row with values in select-list order.",
    "ShopCustomer's 'implements Serializable' is dropped as it has no C# counterpart."
  ]
}
```