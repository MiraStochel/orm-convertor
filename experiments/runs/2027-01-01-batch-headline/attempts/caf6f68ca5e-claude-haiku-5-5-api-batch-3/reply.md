FILE: Shop.cs | CSharpEntity
```csharp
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

    public override bool Equals(object? obj) =>
        obj is ShopOrder other && CompanyId == other.CompanyId && OrderId == other.OrderId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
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

    public override bool Equals(object? obj) =>
        obj is ShopOrderLine other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
}

public class ShopOrderLineAllocation
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int AllocationId { get; set; }
    public virtual int AllocatedQuantity { get; set; }
    public virtual string? Notes { get; set; }

    public override bool Equals(object? obj) =>
        obj is ShopOrderLineAllocation other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber
        && AllocationId == other.AllocationId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
}

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; } = null!;
    public virtual string Sku { get; set; } = null!;
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public virtual int DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual string Name { get; set; } = null!;
}

public class ShopProductLink
{
    public virtual int LinkId { get; set; }
    public virtual int FromProductId { get; set; }
    public virtual int ToProductId { get; set; }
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
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="Notes" column="Notes" type="String" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" not-null="true" />
    <property name="Description" column="Description" type="String" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
      <key-property name="AllocationId" column="AllocationId" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="Int32" not-null="true" />
    <property name="Notes" column="Notes" type="String" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" type="String" not-null="true" />
    <property name="Sku" column="Sku" type="String" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="Int32" />
    <property name="Name" column="Name" type="String" not-null="true" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="FromProductId" column="FromProductId" type="Int32" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="Int32" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT o.CompanyId AS CompanyId,
               o.OrderId AS OrderId,
               DATEADD(day, 30, o.PlacedAt) AS DueAt,
               DATEDIFF(hour, CAST('20250101' AS datetime2), o.PlacedAt) AS HoursFromNewYear
        FROM {{schema}}.ShopOrders AS o
        WHERE DATEDIFF(day, o.PlacedAt, CAST('20250301' AS datetime2)) > 0
        """;

    public static IQuery FindResult(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("CompanyId", NHibernateUtil.Int32)
            .AddScalar("OrderId", NHibernateUtil.Int32)
            .AddScalar("DueAt", NHibernateUtil.DateTime)
            .AddScalar("HoursFromNewYear", NHibernateUtil.Int32);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT o.CompanyId AS CompanyId,
       o.OrderId AS OrderId,
       DATEADD(day, 30, o.PlacedAt) AS DueAt,
       DATEDIFF(hour, CAST('20250101' AS datetime2), o.PlacedAt) AS HoursFromNewYear
FROM {{schema}}.ShopOrders AS o
WHERE DATEDIFF(day, o.PlacedAt, CAST('20250301' AS datetime2)) > 0
```

REPORT:
```json
{
  "model": "Claude, an Anthropic model (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is written as native SQL (CreateSQLQuery) because DATEDIFF and DATEADD are not available as HQL functions under the default dialect, and no custom function may be registered. The SQL text is kept identical in the SqlQuery file and in the C# constant.",
    "EF.Functions.DateDiffDay(start, end) is translated as DATEDIFF(day, start, end); DateDiffHour likewise; AddDays(30) as DATEADD(day, 30, PlacedAt).",
    "The DateTime literals 2025-01-01 and 2025-03-01 are written as CAST('yyyymmdd' AS datetime2), which is unambiguous under DATEFORMAT mdy.",
    "The projection returns the columns CompanyId, OrderId, DueAt and HoursFromNewYear in that order; each row is an object array of four elements.",
    "The class holding the method is named FindResultQuery because a class cannot contain a member with its own name.",
    "Single-column keys (ShopCustomer, ShopProduct, ShopDepartment, ShopProductLink) use the identity generator, as EF's convention for int keys implies; this does not affect the queries.",
    "Composite keys are mapped with composite-id mapped=\"true\" on the entity itself. Equals and GetHashCode are overridden on the three-or-four-key entities over their key properties, as NHibernate requires for this mapping style.",
    "Non-nullable reference-type properties (Name, Description, Sku, ProductName) are assumed to be NOT NULL columns and are marked not-null; nullable ones (Notes, ParentDepartmentId) are not.",
    "Column names equal property names (EF default); the schema placeholder {{schema}} is written on every table and in the SQL text.",
    "The input has no navigation properties or foreign keys, so no associations are mapped.",
    "Decimal properties are mapped with the NHibernate Decimal type without explicit precision or scale, since precision does not affect the queries.",
    "The column types of PlacedAt are assumed to be datetime or datetime2; the comparisons and date arithmetic work on either.",
    "All entity classes are in one file (Shop.cs) and all mappings are in one document (Shop.hbm.xml), with no assembly attribute on the root element."
  ]
}
```