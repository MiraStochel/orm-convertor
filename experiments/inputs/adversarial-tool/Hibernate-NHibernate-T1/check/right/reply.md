FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public abstract class ShopParty
{
    public virtual int PartyId { get; set; }
    public virtual string Name { get; set; }
}

public class ShopBuyer : ShopParty
{
    public virtual decimal? CreditLimit { get; set; }
}

public class ShopVendor : ShopParty
{
    public virtual string SupplierSku { get; set; }
}

public class ShopAddress
{
    public virtual string Street { get; set; }
    public virtual string City { get; set; }
}

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual int CustomerNumber { get; set; }
    public virtual string Name { get; set; }
    public virtual ShopAddress ShipTo { get; set; }
    public virtual IList<ShopOrder> Orders { get; set; } = new List<ShopOrder>();
}

public class ShopOrder
{
    public virtual int OrderId { get; set; }
    public virtual ShopCustomer Customer { get; set; }
    public virtual decimal Amount { get; set; }
    public virtual bool IsCancelled { get; set; }
}

public class ShopInvoice
{
    public virtual int InvoiceId { get; set; }
    public virtual ShopCustomer Customer { get; set; }
    public virtual decimal Amount { get; set; }
}

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; }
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
    <discriminator column="PartyType" type="AnsiString" length="1" not-null="true" />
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
    public static IQuery FindBuyers(ISession session) =>
        session.CreateQuery("select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit from ShopBuyer b");
}
```

FILE: FindBuyers.hql | HqlQuery
```sql
select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit from ShopBuyer b
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session, string city) =>
        session.CreateQuery("select c.CustomerId as CustomerId, c.ShipTo.Street as Street from ShopCustomer c where c.ShipTo.City = :city")
            .SetString("city", city);
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```sql
select c.CustomerId as CustomerId, c.ShipTo.Street as Street from ShopCustomer c where c.ShipTo.City = :city
```

FILE: FindInvoicesWithCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoicesWithCustomerQuery
{
    public static IQuery FindInvoicesWithCustomer(ISession session) =>
        session.CreateQuery("select i.InvoiceId as InvoiceId, c.Name as Name from ShopInvoice i join i.Customer c");
}
```

FILE: FindInvoicesWithCustomer.hql | HqlQuery
```sql
select i.InvoiceId as InvoiceId, c.Name as Name from ShopInvoice i join i.Customer c
```

FILE: FindActiveCustomerCount.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindActiveCustomerCountQuery
{
    public static IQuery FindActiveCustomerCount(ISession session) =>
        session.CreateQuery("select count(distinct c.CustomerId) from ShopCustomer c join c.Orders o where o.IsCancelled = false");
}
```

FILE: FindActiveCustomerCount.hql | HqlQuery
```sql
select count(distinct c.CustomerId) from ShopCustomer c join c.Orders o where o.IsCancelled = false
```

FILE: FindCustomersWithFewOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersWithFewOrdersQuery
{
    public static IQuery FindCustomersWithFewOrders(ISession session) =>
        session.CreateQuery("select c.CustomerId as CustomerId, c.Name as Name from ShopCustomer c where size(c.Orders) < 2");
}
```

FILE: FindCustomersWithFewOrders.hql | HqlQuery
```sql
select c.CustomerId as CustomerId, c.Name as Name from ShopCustomer c where size(c.Orders) < 2
```

FILE: FindProductsTagged.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsTaggedQuery
{
    public static IQuery FindProductsTagged(ISession session, string tag) =>
        session.CreateQuery("select distinct p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p join p.Tags t where t = :tag")
            .SetAnsiString("tag", tag);
}
```

FILE: FindProductsTagged.hql | HqlQuery
```sql
select distinct p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p join p.Tags t where t = :tag
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice) =>
        session.CreateQuery("select p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p where p.UnitPrice > :minPrice")
            .SetDecimal("minPrice", minPrice);
}
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```sql
select p.ProductId as ProductId, p.ProductName as ProductName from ShopProduct p where p.UnitPrice > :minPrice
```

REPORT:
```json
{
  "assumptions": [
    "@Inheritance(SINGLE_TABLE) with @DiscriminatorColumn and @DiscriminatorValue becomes <discriminator> and <subclass discriminator-value>, so a query over ShopBuyer reads only rows with PartyType 'B'.",
    "@Embedded ShopAddress becomes <component> with the column names of @Column.",
    "referencedColumnName = \"CustomerNumber\" becomes property-ref=\"CustomerNumber\": the invoice joins its customer on the customer number, not on the key.",
    "count(distinct c) counts distinct customers, i.e. distinct values of the key.",
    "size(c.Orders) counts the orders of the customer, zero included, over the inverse bag of @OneToMany(mappedBy).",
    "@ElementCollection Set<String> becomes <set><element>; the HQL joins the collection of values.",
    "@SQLRestriction(\"IsDiscontinued = 0\") becomes the where attribute of the class, which NHibernate adds to every query over the entity."
  ]
}
```
