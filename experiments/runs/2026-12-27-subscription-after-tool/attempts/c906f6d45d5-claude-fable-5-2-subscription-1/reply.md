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
        <many-to-one name="Customer" class="ShopCustomer" column="CustomerNumber" property-ref="CustomerNumber" not-null="true" />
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
        const string hql = "select b.PartyId, b.Name, b.CreditLimit from ShopBuyer b";
        return session.CreateQuery(hql);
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

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        const string hql = "select c.CustomerId, c.ShipTo.Street from ShopCustomer c where c.ShipTo.City = :city";
        return session.CreateQuery(hql)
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

public static class FindInvoicesWithCustomerQuery
{
    public static IQuery FindInvoicesWithCustomer(ISession session)
    {
        const string hql = "select i.InvoiceId, c.Name from ShopInvoice i join i.Customer c";
        return session.CreateQuery(hql);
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

public static class FindProductsTaggedQuery
{
    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        const string hql = "select distinct p.ProductId, p.ProductName from ShopProduct p join p.Tags t where t = :tag";
        return session.CreateQuery(hql)
            .SetString("tag", tag);
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```hql
select distinct p.ProductId, p.ProductName from ShopProduct p join p.Tags t where t = :tag
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        const string hql = "select p.ProductId, p.ProductName from ShopProduct p where p.UnitPrice > :minPrice";
        return session.CreateQuery(hql)
            .SetDecimal("minPrice", minPrice);
    }
}
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```hql
select p.ProductId, p.ProductName from ShopProduct p where p.UnitPrice > :minPrice
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (agent identity, working directory, platform, shell, OS version, current date, model name); only the model name was used, for the 'model' field of this report.",
    "The rule-based program's translation and its records, given in the message itself, were the starting point; its report entry 'database catalog: Reached' is the program's own context, not mine."
  ],
  "assumptions": [
    "Nothing was compiled or run: all five queries are written from knowledge of NHibernate 5.7.0, and their rows were not compared with the rows of the source queries.",
    "All five queries (FindBuyers, FindCustomersInCity, FindInvoicesWithCustomer, FindProductsTagged, FindProductsAbovePrice) were missing from the program's translation and are written here as HQL; the input holds everything each of them needs, so no query is left out.",
    "The program's files ShopOrder.cs, ShopOrder.hbm.xml and ShopInvoice.cs are kept unchanged; the other class and mapping files were changed only as far as a query needs.",
    "A C# member cannot carry the name of its enclosing type, so each query class is named <MethodName>Query and holds the static method <MethodName>; the file is named after the method.",
    "The select aliases of the JPQL (as PartyId, as Name, ...) are omitted in the HQL: each query returns object[] rows in the order of the select list, so the aliases carry no information.",
    "No query has an ORDER BY in the source, so none was added; the order of the rows is left to the database, as in the source.",
    "FindBuyers: the SINGLE_TABLE hierarchy is mapped as table-per-class-hierarchy, with <discriminator column=\"PartyType\"> and nested <subclass> elements with the discriminator values 'B' (ShopBuyer) and 'V' (ShopVendor). ShopParty is abstract, as in the source.",
    "FindBuyers: ShopBuyer.CreditLimit is decimal? because the column is nullable.",
    "FindCustomersInCity: the @Embedded ShopAddress is mapped as <component name=\"ShipTo\"> over the columns ShipStreet and ShipCity. ShopAddress is a plain class without a mapping of its own.",
    "FindInvoicesWithCustomer: ShopInvoice.Customer is mapped with property-ref=\"CustomerNumber\", so the join pairs ShopInvoices.CustomerNumber with ShopCustomers.CustomerNumber and not with the primary key, as referencedColumnName states in the source. not-null=\"true\" follows optional = false.",
    "FindProductsTagged and FindProductsAbovePrice: @SQLRestriction(\"IsDiscontinued = 0\") is mapped as where=\"IsDiscontinued = 0\" on the class, which NHibernate qualifies with the alias of the entity in every query.",
    "FindProductsTagged: the @ElementCollection is mapped as <set> over {{schema}}.ShopProductTags with <element column=\"Tag\">. The HQL joins the collection of values and compares its alias with the parameter (join p.Tags t where t = :tag). Should NHibernate refuse that form, the equivalent is: where :tag in elements(p.Tags).",
    "FindProductsTagged: the VARCHAR columns Tag and SupplierSku are mapped with type String, not AnsiString, and the parameter 'tag' is bound with SetString, so it is sent as NVARCHAR. This assumes that Hibernate sends string parameters as Unicode through the Microsoft JDBC driver by default (sendStringParametersAsUnicode=true), so both sides compare under the same collation rules.",
    "FindProductsAbovePrice: 'minPrice' is bound with SetDecimal, so the parameter does not take the precision and scale (18,2) of the column UnitPrice. It is assumed that the value has at most the number of decimal places the driver's default decimal parameter keeps (scale 5, as far as I know).",
    "FindCustomersInCity: 'city' is bound with SetString (NVARCHAR), which matches the column ShipCity NVARCHAR(50).",
    "Non-nullable reference properties without an initializer in the kept entity classes produce nullable warnings (CS8618), not errors; the program's translation compiled the same way."
  ]
}
```