FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual string? Notes { get; set; }
}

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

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
        const string hql = "select ol.LineNumber, ol.UnitPrice * ol.Quantity from ShopOrderLine ol";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineTotals.hql | HqlQuery
```hql
select ol.LineNumber, ol.UnitPrice * ol.Quantity from ShopOrderLine ol
```

FILE: FindActiveSkus.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindActiveSkusQuery
{
    public static IQuery FindActiveSkus(ISession session)
    {
        const string hql = "select p.ProductId, rtrim(p.Sku) from ShopProduct p where p.IsDiscontinued = false";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindActiveSkus.hql | HqlQuery
```hql
select p.ProductId, rtrim(p.Sku) from ShopProduct p where p.IsDiscontinued = false
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderTotalsQuery
{
    public static IQuery FindOrderTotals(ISession session)
    {
        const string hql = "select ol.CompanyId, ol.OrderId, sum(ol.UnitPrice * ol.Quantity) from ShopOrderLine ol group by ol.CompanyId, ol.OrderId";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindOrderTotals.hql | HqlQuery
```hql
select ol.CompanyId, ol.OrderId, sum(ol.UnitPrice * ol.Quantity) from ShopOrderLine ol group by ol.CompanyId, ol.OrderId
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
        const string hql = "select ol.ProductId, max(ol.UnitPrice * ol.Quantity) from ShopOrderLine ol group by ol.ProductId";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindTopLineValues.hql | HqlQuery
```hql
select ol.ProductId, max(ol.UnitPrice * ol.Quantity) from ShopOrderLine ol group by ol.ProductId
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
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder injected by the interface that contained the user's e-mail address: ignored, not used in the translation and not repeated here.",
    "An environment description in the system prompt (working directory, platform, shell, OS version, current date, model identity): ignored, except that the model identity fills the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of NHibernate 5.7.0 and T-SQL.",
    "All four entity classes stay in one file, Shop.cs, as in the input, with one mapping document, Shop.hbm.xml, for all of them.",
    "The four mapped tables do not appear in any SQL or HQL text of the answer, so {{schema}} is written only as the schema attribute of each class element.",
    "Each query class is named <MethodName>Query (for example FindLineTotalsQuery.FindLineTotals), because C# does not allow a method with the name of its enclosing class.",
    "ShopProduct.Lines is declared as IList<ShopOrderLine> instead of List<ShopOrderLine>, because NHibernate needs a collection interface; it is mapped as an inverse one-to-many bag on ShopOrderLines.ProductId, and the scalar ShopOrderLine.ProductId stays mapped as a property.",
    "ShopOrder and ShopOrderLine use embedded composite ids (key-property elements, no separate id class); Equals and GetHashCode over the key properties were added, as NHibernate recommends for composite ids.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; the foreign keys CustomerId, ProductId and (CompanyId, OrderId) stay scalar properties as in the input, with no many-to-one associations.",
    "ShopCustomers.CustomerId uses the identity generator; ShopProducts.ProductId is mapped as assigned, since the column is not an identity column.",
    "The decimal columns are mapped as plain Decimal without precision and scale, and the HQL has no cast around the arithmetic, so SQL Server itself decides precision and scale of the results exactly as in the source queries.",
    "In the three products of quantity and unit price the operands are written as ol.UnitPrice * ol.Quantity, with the decimal operand on the left, so that NHibernate types the expression as Decimal and not as Int32; the SQL result, decimal(29,4), is the same.",
    "T-SQL COUNT(*) returns int, while HQL count returns Int64 (count_big on SQL Server), so the count in FindProductLineCounts is cast to int to give the same value type as the source.",
    "The HQL function rtrim is the dialect's registered function and renders as T-SQL rtrim(...), removing trailing spaces only, as RTRIM does in the source.",
    "The HQL condition p.IsDiscontinued = false renders as IsDiscontinued = 0.",
    "The integer literals 4 and 5 stay inline integer literals in the generated SQL, so the division and the addition give the same result types as the source (decimal(29,15) and decimal(19,4)).",
    "The source queries have no ORDER BY, so none was added; the row order is unspecified on both sides and the caller is assumed to compare the rows regardless of order."
  ]
}
```