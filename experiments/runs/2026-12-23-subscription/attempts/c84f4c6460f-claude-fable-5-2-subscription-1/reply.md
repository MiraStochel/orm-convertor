FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopOrder
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is ShopOrder other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopOrderLine
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int ProductId { get; set; }
    public virtual string Description { get; set; } = null!;
    public virtual int Quantity { get; set; }
    public virtual decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is ShopOrderLine other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Shop;

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; } = null!;
    public virtual string Sku { get; set; } = null!;
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
    public virtual IList<ShopOrderLine> Lines { get; set; } = new List<ShopOrderLine>();
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" schema="{{schema}}">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="String" length="400" not-null="false" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <!-- DECIMAL(18,4) in the database. Precision and scale are deliberately not written here:
         the property then keeps the standard NHibernate Decimal type, and HQL arithmetic over it
         (UnitPrice / 4, UnitPrice + 5) is typed as Decimal. -->
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
    <bag name="Lines" inverse="true" lazy="true">
      <key column="ProductId" />
      <one-to-many class="ShopOrderLine" />
    </bag>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" not-null="true" />
    <property name="Description" column="Description" type="String" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <!-- DECIMAL(18,4) in the database. Precision and scale are deliberately not written here:
         the property then keeps the standard NHibernate Decimal type, and HQL arithmetic over it
         (Quantity * UnitPrice) is typed as Decimal and not as Int32. -->
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindProductLineCounts.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductLineCountsQuery
{
    public static IQuery FindProductLineCounts(ISession session)
    {
        const string hql = "select p.ProductId, p.ProductName, (select cast(count(*) as int) from ShopOrderLine ol where ol.ProductId = p.ProductId) from ShopProduct p";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductLineCounts.hql | HqlQuery
```hql
select p.ProductId, p.ProductName, (select cast(count(*) as int) from ShopOrderLine ol where ol.ProductId = p.ProductId) from ShopProduct p
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineTotalsQuery
{
    public static IQuery FindLineTotals(ISession session)
    {
        const string hql = "select ol.LineNumber, ol.Quantity * ol.UnitPrice from ShopOrderLine ol";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineTotals.hql | HqlQuery
```hql
select ol.LineNumber, ol.Quantity * ol.UnitPrice from ShopOrderLine ol
```

FILE: FindActiveSkus.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindActiveSkusQuery
{
    public static IQuery FindActiveSkus(ISession session)
    {
        const string hql = "select p.ProductId, trim(trailing from p.Sku) from ShopProduct p where p.IsDiscontinued = false";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindActiveSkus.hql | HqlQuery
```hql
select p.ProductId, trim(trailing from p.Sku) from ShopProduct p where p.IsDiscontinued = false
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderTotalsQuery
{
    public static IQuery FindOrderTotals(ISession session)
    {
        const string hql = "select ol.CompanyId, ol.OrderId, sum(ol.Quantity * ol.UnitPrice) from ShopOrderLine ol group by ol.CompanyId, ol.OrderId";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindOrderTotals.hql | HqlQuery
```hql
select ol.CompanyId, ol.OrderId, sum(ol.Quantity * ol.UnitPrice) from ShopOrderLine ol group by ol.CompanyId, ol.OrderId
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInstallmentsQuery
{
    public static IQuery FindInstallments(ISession session)
    {
        const string hql = "select p.ProductId, p.UnitPrice / 4 from ShopProduct p where p.IsDiscontinued = false";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInstallments.hql | HqlQuery
```hql
select p.ProductId, p.UnitPrice / 4 from ShopProduct p where p.IsDiscontinued = false
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindTopLineValuesQuery
{
    public static IQuery FindTopLineValues(ISession session)
    {
        const string hql = "select ol.ProductId, max(ol.Quantity * ol.UnitPrice) from ShopOrderLine ol group by ol.ProductId";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindTopLineValues.hql | HqlQuery
```hql
select ol.ProductId, max(ol.Quantity * ol.UnitPrice) from ShopOrderLine ol group by ol.ProductId
```

FILE: FindPricesWithHandlingFee.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPricesWithHandlingFeeQuery
{
    public static IQuery FindPricesWithHandlingFee(ISession session)
    {
        const string hql = "select p.ProductId, p.UnitPrice + 5 from ShopProduct p";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindPricesWithHandlingFee.hql | HqlQuery
```hql
select p.ProductId, p.UnitPrice + 5 from ShopProduct p
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface containing the user's account email address; it was ignored, not used for the translation and is not reproduced here.",
    "A system prompt from the interface describing the agent identity and the local environment (working directory, platform, shell, OS version, current date, model name and knowledge cutoff); only the model name was used, for this report, and nothing else influenced the translation."
  ],
  "assumptions": [
    "I compiled and ran nothing myself. The only run results I used are those of the check quoted in this message: six queries agreed with the source and are repeated unchanged, as are the entity classes and the mapping document.",
    "FindActiveSkus is the only file changed, and the change has not been run. The check showed that the SQL Server dialect registers no HQL function rtrim, so RTRIM(p.Sku) is now written as the ANSI form trim(trailing from p.Sku).",
    "I assume that the dialect's trim emulation in NHibernate 5.7.0 renders trim(trailing from p.Sku) as rtrim(...) with the return type String. It removes trailing blanks only, like the source; plain trim(p.Sku) was not used because it would also remove leading blanks.",
    "Each query method carries the name of its query (for example FindLineTotals) and sits in a public static class named <QueryName>Query, because a C# member cannot have the name of its enclosing type; the caller is assumed to find the method by its name.",
    "All seven queries are written in HQL and return object arrays in the order of the source select list; the HQL select items carry no aliases, and no ORDER BY is added because the source queries have none.",
    "UnitPrice (DECIMAL(18,4)) is mapped as type Decimal without precision and scale on purpose: the property then uses NHibernate's standard Decimal type instance, so that Quantity * UnitPrice, UnitPrice / 4 and UnitPrice + 5 are typed as Decimal. Since no schema is generated or validated, the missing precision has no effect on the database.",
    "The numeric literals 4 and 5 and the Boolean literal false (rendered as 0) are assumed to be written inline into the SQL by the HQL translator, so that SQL Server computes the same result types and scales as in the source.",
    "In FindProductLineCounts the count is wrapped as cast(count(*) as int), so that LineCount comes back as Int32 like T-SQL COUNT(*) read by Dapper, and not as the Int64 an HQL count returns; the correlated scalar subquery of the source is kept as an HQL subquery in the select list.",
    "ShopOrder and ShopOrderLine use an embedded composite-id made of key-property elements; Equals and GetHashCode over the key properties were added to both classes, as NHibernate expects for composite identifiers. The key properties are addressed directly in HQL (ol.CompanyId, ol.OrderId, ol.LineNumber).",
    "ShopProduct.Lines was changed from List<ShopOrderLine> to IList<ShopOrderLine>, because NHibernate needs a collection interface; it is mapped as an inverse, lazy bag keyed by ShopOrderLines.ProductId with one-to-many to ShopOrderLine. ShopOrderLine.ProductId stays a plain scalar property as in the input.",
    "The other foreign keys (ShopOrders.CustomerId, ShopOrderLines.CompanyId/OrderId) are mapped as plain scalar properties, because the input classes have no navigation properties for them.",
    "ShopCustomers.CustomerId uses the generator identity (IDENTITY column); ShopProducts.ProductId and the composite keys are assigned by the application.",
    "Sku (VARCHAR(32)) is mapped as AnsiString, the NVARCHAR columns as String with their lengths, PlacedAt (DATETIME2(3)) as DateTime, the BIT columns as Boolean.",
    "Non-nullable string properties are initialised with null! so that the entity files compile without nullable warnings; this does not change the mapping.",
    "The schema placeholder {{schema}} is written unquoted in the schema attribute of the mapping root and of every class, assuming the real schema name is a regular identifier, as the unquoted use in the source SQL implies.",
    "No column or table name of the input is a T-SQL or HQL reserved word, so no identifier is quoted in the mapping.",
    "The mapping root has namespace=\"Shop\" and no assembly attribute; the class names are resolved with the assembly name supplied by the caller's build."
  ]
}
```