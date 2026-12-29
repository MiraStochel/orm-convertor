FILE: ShopParty.cs | CSharpEntity
```csharp
namespace Shop;

public abstract class ShopParty
{
    public virtual int PartyId { get; set; }

    public virtual string Name { get; set; }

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

FILE: ShopParty.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopParty" table="ShopParties" schema="{{schema}}" abstract="true">
        <id name="PartyId" column="PartyId" type="Int32">
            <generator class="assigned" />
        </id>
        <discriminator column="PartyType" type="String" length="1" not-null="true" />
        <property name="Name" column="Name" not-null="true" type="String" length="100" />
        <subclass name="ShopBuyer" discriminator-value="B">
            <property name="CreditLimit" column="CreditLimit" type="Decimal" precision="18" scale="2" />
        </subclass>
        <subclass name="ShopVendor" discriminator-value="V">
            <property name="SupplierSku" column="SupplierSku" type="String" length="32" />
        </subclass>
    </class>
</hibernate-mapping>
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

    public virtual ISet<string> Tags { get; set; } = new HashSet<string>();

}
```

FILE: ShopProduct.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopProduct" table="ShopProducts" schema="{{schema}}" where="IsDiscontinued = 0">
        <id name="ProductId" column="ProductId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="ProductName" column="ProductName" not-null="true" type="String" length="100" />
        <property name="UnitPrice" column="UnitPrice" not-null="true" type="Decimal" precision="18" scale="2" />
        <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" type="Boolean" />
        <set name="Tags" table="ShopProductTags" schema="{{schema}}">
            <key column="ProductId" />
            <element column="Tag" type="String" length="32" not-null="true" />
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
```hql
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
```hql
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

        return session.CreateQuery(hql)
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

        return session.CreateQuery(hql)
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK): general instructions and a description of the environment (working directory, operating system, shell, current date, model name); not used for the translation",
    "Context attached by Claude Code: the user's e-mail address; not used for the translation and not repeated here",
    "The translation of the rule-based program (tool 2.5.1) and its records, supplied in the message as the starting point"
  ],
  "assumptions": [
    "Nothing was compiled or run for this answer; the added mappings and queries rest on knowledge of NHibernate alone.",
    "FindBuyers: the hierarchy is mapped as one table per hierarchy with the discriminator column PartyType; ShopBuyer ('B') and ShopVendor ('V') are subclass elements nested in ShopParty.hbm.xml, so that the result does not depend on the order in which the mapping documents are added. ShopParty is made abstract, as in the input.",
    "FindCustomersInCity: the embeddable ShopAddress is mapped as a component of ShopCustomer over the columns ShipStreet and ShipCity; it has no mapping document of its own. NHibernate, like Hibernate, leaves the component null when all its columns are null.",
    "FindInvoicesWithCustomer: ShopInvoice.Customer is mapped with property-ref=\"CustomerNumber\", so the join pairs ShopInvoices.CustomerNumber with ShopCustomers.CustomerNumber instead of the primary key.",
    "FindProductsTagged: Tags is mapped as a set of string elements in ShopProductTags, and the alias of the joined collection stands for the element value in HQL.",
    "FindProductsTagged and FindProductsAbovePrice: @SQLRestriction(\"IsDiscontinued = 0\") is mapped as the where attribute of the class ShopProduct, which NHibernate adds to every HQL query over the entity, so the HQL does not repeat the condition.",
    "The VARCHAR columns SupplierSku and Tag and the CHAR(1) discriminator are mapped with the type String, and string parameters are sent as Unicode; it is assumed that the JDBC driver of the source also sends its string parameters as Unicode, which is its default.",
    "The nullable columns CreditLimit, SupplierSku, ShipStreet and ShipCity became nullable properties. The non-nullable reference properties written by the program have no initializer and give compiler warnings only; they were left as they were.",
    "ShopCustomer implements Serializable in the input; this has no counterpart that NHibernate needs here and was left out.",
    "The classes that hold the query methods are named after the query with the suffix Query, because a C# class cannot hold a method of its own name.",
    "The input holds everything the five queries need; no query was left out, and none was written as native SQL."
  ]
}
```