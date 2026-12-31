FILE: ShopParty.cs | CSharpEntity
```csharp
namespace Shop;

public abstract class ShopParty
{
    public virtual int PartyId { get; set; }

    public virtual string Name { get; set; }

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
            <key column="ProductId" not-null="true" />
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
        return session.CreateQuery(
            "select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit from ShopBuyer b");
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
        return session.CreateQuery(
                "select c.CustomerId as CustomerId, c.ShipTo.Street as Street from ShopCustomer c where c.ShipTo.City = :city")
            .SetParameter("city", city);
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
        return session.CreateQuery(
            "select i.InvoiceId as InvoiceId, c.Name as Name from ShopInvoice i join i.Customer c");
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
        return session.CreateQuery(
                "select distinct p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p join p.Tags t where t = :tag")
            .SetParameter("tag", tag);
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
        return session.CreateQuery(
                "select p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p where p.UnitPrice > :minPrice")
            .SetParameter("minPrice", minPrice);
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
  "model": "ChatGPT (OpenAI; exact version not disclosed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The single-table hierarchy is mapped through the PartyType discriminator, with discriminator values B for ShopBuyer and V for ShopVendor.",
    "ShopCustomer.ShipTo is mapped as an NHibernate component using the ShipStreet and ShipCity columns.",
    "ShopInvoice.Customer references ShopCustomer.CustomerNumber through the NHibernate property-ref attribute.",
    "ShopProduct uses a class-level SQL restriction of IsDiscontinued = 0 as the counterpart of @SQLRestriction, and Tags is mapped as a set over ShopProductTags.",
    "The named query parameters city and tag are strings and minPrice is a decimal, as specified by the task.",
    "No fact required by FindBuyers, FindCustomersInCity, FindInvoicesWithCustomer, FindProductsTagged or FindProductsAbovePrice was missing from the input."
  ]
}
```