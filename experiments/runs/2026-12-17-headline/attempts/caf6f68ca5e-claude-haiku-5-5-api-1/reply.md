FILE: Shop.cs | CSharpEntity
```csharp
using System;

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

    public override int GetHashCode() =>
        HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" precision="18" scale="2" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" />
    <property name="Sku" column="Sku" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" precision="18" scale="2" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" not-null="true" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="identity" />
    </id>
    <property name="FromProductId" column="FromProductId" not-null="true" />
    <property name="ToProductId" column="ToProductId" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindDateArithmetic.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindDateArithmeticQuery
{
    public static IQuery FindDateArithmetic(ISession session)
    {
        const string sql = """
            SELECT o.CompanyId AS CompanyId,
                   o.OrderId AS OrderId,
                   DATEADD(day, 30, o.PlacedAt) AS DueAt,
                   DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS datetime2), o.PlacedAt) AS HoursFromNewYear
            FROM {{schema}}.ShopOrders AS o
            WHERE DATEDIFF(day, o.PlacedAt, CAST('2025-03-01T00:00:00' AS datetime2)) > 0
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("CompanyId", NHibernateUtil.Int32)
            .AddScalar("OrderId", NHibernateUtil.Int32)
            .AddScalar("DueAt", NHibernateUtil.DateTime)
            .AddScalar("HoursFromNewYear", NHibernateUtil.Int32);
    }
}
```

FILE: FindDateArithmetic.sql | SqlQuery
```sql
SELECT o.CompanyId AS CompanyId,
       o.OrderId AS OrderId,
       DATEADD(day, 30, o.PlacedAt) AS DueAt,
       DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS datetime2), o.PlacedAt) AS HoursFromNewYear
FROM {{schema}}.ShopOrders AS o
WHERE DATEDIFF(day, o.PlacedAt, CAST('2025-03-01T00:00:00' AS datetime2)) > 0
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindDateArithmetic is written as native SQL (session.CreateSQLQuery) because NHibernate HQL has no DATEDIFF with a datepart argument and no date-plus-days arithmetic; the built-in NHibernate dialect functions could not express the source's EF.Functions.DateDiffDay, DateDiffHour and AddDays translations, and no dialect configuration is allowed.",
    "The SQL reproduces the EF translation: DATEDIFF(day, PlacedAt, 2025-03-01) > 0 in WHERE, DATEADD(day, 30, PlacedAt) for DueAt, and DATEDIFF(hour, 2025-01-01, PlacedAt) for HoursFromNewYear.",
    "The date literals are written as CAST(... AS datetime2) to match the datetime2 type of the PlacedAt column and of the DateTime constants EF sends as parameters.",
    "Rows come back as object[] in the order CompanyId, OrderId, DueAt, HoursFromNewYear; the scalar types are declared with AddScalar (Int32, DateTime, Int32).",
    "The query class is named FindDateArithmeticQuery because a class cannot share the name of its method in C#; the method is FindDateArithmetic(ISession session).",
    "The SQL text is embedded in the C# file as a raw string literal and is also given as the separate .sql file; both carry the {{schema}} placeholder.",
    "Column names are assumed to equal the property names in the entity classes, since no column names are given in the input.",
    "Composite keys are mapped with composite-id mapped=\"true\" on the entity itself, as the input declares composite primary keys; the four composite-key entities therefore override Equals and GetHashCode on their key properties, which NHibernate requires for this mapping.",
    "Single-column integer keys use the identity generator, matching EF Core's default for int keys; ShopProduct uses assigned because the input gives its key no generation strategy and EF Core does not generate it by default for a [Key] without database generation, so the value is supplied by the application.",
    "not-null is set for properties whose C# type is non-nullable, and omitted for nullable ones (string?, int?).",
    "decimal properties are mapped with precision 18 and scale 2, the EF Core default for SQL Server; the input gives no explicit column type.",
    "Entity properties are declared with no initializer except non-nullable strings, which are initialized with null! to avoid nullable warnings; no attributes are used, as required.",
    "The hibernate-mapping root carries namespace=\"Shop\" and no assembly attribute; the class and table names are unchanged.",
    "The source Query() method only builds and materializes a list; the translation returns the unexecuted IQuery, and the caller runs it.",
    "No LINQ query and no HQL query are written, so no CSharpLinqQuery or HqlQuery file is present."
  ]
}
```