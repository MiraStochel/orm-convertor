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
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" not-null="false" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" not-null="false" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="string" length="32" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" not-null="false" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="int" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindResult.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQueries
{
    private const string Sql = """
        SELECT o.[CompanyId] AS [CompanyId],
               o.[OrderId] AS [OrderId],
               DATEADD(day, 30, o.[PlacedAt]) AS [DueAt],
               DATEDIFF(hour, DATETIME2FROMPARTS(2025, 1, 1, 0, 0, 0, 0, 3), o.[PlacedAt]) AS [HoursFromNewYear]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEDIFF(day, o.[PlacedAt], DATETIME2FROMPARTS(2025, 3, 1, 0, 0, 0, 0, 3)) > 0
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
SELECT o.[CompanyId] AS [CompanyId],
       o.[OrderId] AS [OrderId],
       DATEADD(day, 30, o.[PlacedAt]) AS [DueAt],
       DATEDIFF(hour, DATETIME2FROMPARTS(2025, 1, 1, 0, 0, 0, 0, 3), o.[PlacedAt]) AS [HoursFromNewYear]
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEDIFF(day, o.[PlacedAt], DATETIME2FROMPARTS(2025, 3, 1, 0, 0, 0, 0, 3)) > 0
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult is written as native T-SQL (session.CreateSQLQuery) because NHibernate HQL and LINQ have no DATEDIFF/DATEADD with the required semantics without a custom function, and the caller registers none. The SQL is in FindResult.sql and also inline as a constant in FindResult.query.cs, so the C# file compiles without reading files.",
    "EF.Functions.DateDiffDay(a, b) is DATEDIFF(day, a, b); DateDiffHour likewise with hour; AddDays(30) is DATEADD(day, 30, PlacedAt). The DateTime constants are written as DATETIME2FROMPARTS(..., 3) to be unambiguous under any session language or DATEFORMAT.",
    "The result is returned as object[] rows in column order; the scalar types are int for CompanyId, OrderId and HoursFromNewYear, and DateTime for DueAt.",
    "The static class holding FindResult is named FindResultQueries, because a class and its method cannot share the name FindResult in C#.",
    "The query file is named FindResult.query.cs (same as the input), and the SQL file FindResult.sql.",
    "The entity classes use public virtual properties and no attributes. Composite-key entities (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) override Equals and GetHashCode on their key properties, as required for a mapped composite identifier; this is an addition beyond the input.",
    "Nullable reference types: non-nullable string properties carry '= null!' to avoid warnings; nullable ones are string?.",
    "The input has no navigation properties, so all foreign key columns (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId) are mapped as plain scalar properties, with no many-to-one or relation mappings. Foreign key constraints in the database are not mapped.",
    "Generators: ShopCustomers.CustomerId uses identity (IDENTITY(1,1)); all other identifiers use assigned, since they are plain INT primary keys without identity.",
    "Mapped composite identifiers use composite-id with mapped=\"true\" and no separate identifier class; the key properties appear only inside composite-id.",
    "Types: DateTime maps to datetime2 (DATETIME2(3) in the table); decimal carries precision 18 and scale 4; bool maps to bit; strings map to nvarchar, so VARCHAR(32) for Sku is read as string with no effect on results.",
    "The mapping document uses the namespace attribute of hibernate-mapping so class names are short, and has no assembly attribute. The entity classes are in namespace Shop.",
    "The DATETIME2FROMPARTS literals are written with precision 3, matching the PlacedAt column; the comparisons and the returned values are therefore the same as EF's parameters, as no fractional seconds are involved in the constants.",
    "The SQL text has no trailing semicolon and no colon characters, so NHibernate does not treat any part of it as a named parameter."
  ]
}
```