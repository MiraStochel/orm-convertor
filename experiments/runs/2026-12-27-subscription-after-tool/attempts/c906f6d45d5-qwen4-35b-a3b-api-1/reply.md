FILE: ShopParty.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopParty
{
    public virtual int PartyId { get; set; }

    public virtual string Name { get; set; }

}
```

FILE: ShopParty.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopParty" table="ShopParties" schema="{{schema}}">
        <discriminator column="PartyType" type="String" length="1" />
        <id name="PartyId" column="PartyId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="Name" column="Name" not-null="true" type="String" length="100" />
        <subclass name="ShopBuyer" discriminator-value="B">
            <property name="CreditLimit" column="CreditLimit" type="Decimal" precision="18" scale="2" />
        </subclass>
    </class>
</hibernate-mapping>
```

FILE: ShopBuyer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopBuyer : ShopParty
{
    public virtual decimal? CreditLimit { get; set; }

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

    public virtual string Name { get; set; }

    public virtual ShopAddress? ShipTo { get; set; }

    public virtual IList<ShopOrder>? Orders { get; set; }

}
```

FILE: ShopCustomer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
        <id name="CustomerId" column="CustomerId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="CustomerNumber" column="CustomerNumber" not-null="true" type="Int32" unique="true" />
        <property name="Name" column="Name" not-null="true" type="String" length="100" />
        <component name="ShipTo" class="ShopAddress">
            <property name="Street" column="ShipStreet" type="String" length="100" />
            <property name="City" column="ShipCity" type="String" length="50" />
        </component>
        <bag name="Orders" inverse="true">
            <key column="CustomerId" />
            <one-to-many class="ShopOrder" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public virtual int OrderId { get; set; }

    public virtual decimal Amount { get; set; }

    public virtual bool IsCancelled { get; set; }

    public virtual ShopCustomer Customer { get; set; }

}
```

FILE: ShopOrder.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
        <id name="OrderId" column="OrderId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="Amount" column="Amount" not-null="true" type="Decimal" precision="18" scale="2" />
        <property name="IsCancelled" column="IsCancelled" not-null="true" type="Boolean" />
        <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" />
    </class>
</hibernate-mapping>
```

FILE: ShopInvoice.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopInvoice
{
    public virtual int InvoiceId { get; set; }

    public virtual decimal Amount { get; set; }

    public virtual ShopCustomer Customer { get; set; }

}
```

FILE: ShopInvoice.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopInvoice" table="ShopInvoices" schema="{{schema}}">
        <id name="InvoiceId" column="InvoiceId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="Amount" column="Amount" not-null="true" type="Decimal" precision="18" scale="2" />
        <many-to-one name="Customer" class="ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" />
    </class>
</hibernate-mapping>
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public virtual int ProductId { get; set; }

    public virtual string ProductName { get; set; }

    public virtual decimal UnitPrice { get; set; }

    public virtual bool IsDiscontinued { get; set; }

    public virtual ISet<string>? Tags { get; set; }

}
```

FILE: ShopProduct.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
        <id name="ProductId" column="ProductId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="ProductName" column="ProductName" not-null="true" type="String" length="100" />
        <property name="UnitPrice" column="UnitPrice" not-null="true" type="Decimal" precision="18" scale="2" />
        <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" type="Boolean" />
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

public static class FindBuyers
{
    public static IQuery FindBuyers(ISession session)
    {
        return session.CreateQuery("select b.PartyId, b.Name, b.CreditLimit from ShopBuyer b");
    }
}
```

FILE: FindBuyers.hql | HqlQuery
```hql
select b.PartyId, b.Name, b.CreditLimit from ShopBuyer b
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCity
{
    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        return session.CreateQuery("select c.CustomerId, c.ShipTo.Street from ShopCustomer c where c.ShipTo.City = :city")
            .SetString("city", city);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```hql
select c.CustomerId, c.ShipTo.Street from ShopCustomer c where c.ShipTo.City = :city
```

FILE: FindInvoicesWithCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoicesWithCustomer
{
    public static IQuery FindInvoicesWithCustomer(ISession session)
    {
        return session.CreateQuery("select i.InvoiceId, c.Name from ShopInvoice i join i.Customer c");
    }
}
```

FILE: FindInvoicesWithCustomer.hql | HqlQuery
```hql
select i.InvoiceId, c.Name from ShopInvoice i join i.Customer c
```

FILE: FindProductsTagged.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsTagged
{
    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        return session.CreateQuery("select distinct p.ProductId, p.ProductName from ShopProduct p join p.Tags t where t = :tag and p.IsDiscontinued = false")
            .SetString("tag", tag);
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```hql
select distinct p.ProductId, p.ProductName from ShopProduct p join p.Tags t where t = :tag and p.IsDiscontinued = false
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsAbovePrice
{
    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        return session.CreateQuery("select p.ProductId, p.ProductName from ShopProduct p where p.UnitPrice > :minPrice and p.IsDiscontinued = false")
            .SetDecimal("minPrice", minPrice);
    }
}
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```hql
select p.ProductId, p.ProductName from ShopProduct p where p.UnitPrice > :minPrice and p.IsDiscontinued = false
```

REPORT:

```json
{
  "model": "Claude (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The session's system message declares the assistant identity 'Qwen3.8-Max'; it is interface-supplied context, named here as the rules require and not used for the translation."
  ],
  "assumptions": [
    "Schema: every table is written with the schema '{{schema}}' in its mapping attribute; the token is left in the files and replaced by the caller before compilation, as the task requires.",
    "FindBuyers reads the entity 'ShopBuyer', which the input declares as a single-table subclass of 'ShopParty' with discriminator column 'PartyType' and value 'B'. It is mapped as an NHibernate discriminator on 'ShopParty' with a 'ShopBuyer' subclass, and the HQL 'from ShopBuyer' carries the discriminator predicate, so the query returns exactly the source's rows; 'ShopBuyer' is therefore given an entity class.",
    "'ShopVendor' is not mapped: no query in the input reads it, and the completion leaves classes and mappings alone unless a query needs them. 'ShopParties' is still mapped, by 'ShopParty' and 'ShopBuyer'.",
    "FindCustomersInCity reads 'c.ShipTo.Street' and 'c.ShipTo.City'. The input's '@Embedded ShopAddress' is mapped as an NHibernate component named 'ShipTo' (class 'ShopAddress'), so those paths resolve to the columns 'ShipStreet' and 'ShipCity' of 'ShopCustomers'.",
    "FindInvoicesWithCustomer joins 'i.Customer'. The input's join column references 'ShopCustomer.CustomerNumber', not its primary key, so the many-to-one is mapped with property-ref 'CustomerNumber'; the HQL join then pairs 'CustomerNumber' with 'CustomerNumber', as the source's foreign key does.",
    "FindProductsTagged reads 'p.Tags'. The input's '@ElementCollection' is mapped as an NHibernate set over '{{schema}}.ShopProductTags' (key 'ProductId', element column 'Tag'); the HQL joins it as an inner join, as the source does.",
    "The two product queries carry the restriction of '@SQLRestriction' ('IsDiscontinued = 0') as 'p.IsDiscontinued = false' in the HQL: NHibernate 5.7 hbm.xml has no equivalent of that annotation and the caller registers no filter, so without the predicate the queries would also return discontinued products.",
    "The JPQL select-list aliases are dropped: NHibernate HQL has no select-clause aliases. The selected columns keep their order, so each result row is an object[] in the order of the select list, as the caller expects.",
    "CLR nullability follows the database: 'CreditLimit' is 'decimal?', 'ShopAddress.Street' and 'ShopAddress.City' are 'string?', and 'ShipTo' and 'Tags' are nullable references.",
    "Every fact the five queries need is present in the input; no query was left out for want of input.",
    "The queries are written with 'session.CreateQuery' (HQL), not the LINQ provider, so no 'CSharpLinqQuery' file arises; each returns an 'IQuery' with its parameters set and does not list it."
  ]
}
```