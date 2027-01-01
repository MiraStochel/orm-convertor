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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="Notes" column="Notes" type="String" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" not-null="true" />
    <property name="Description" column="Description" type="String" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
      <key-property name="AllocationId" column="AllocationId" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="Int32" not-null="true" />
    <property name="Notes" column="Notes" type="String" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" type="String" not-null="true" />
    <property name="Sku" column="Sku" type="String" not-null="true" />
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="Int32" />
    <property name="Name" column="Name" type="String" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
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
        SELECT o.[CompanyId] AS [CompanyId],
               o.[OrderId] AS [OrderId],
               DATEADD(day, 30, o.[PlacedAt]) AS [DueAt],
               DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS datetime2), o.[PlacedAt]) AS [HoursFromNewYear]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEDIFF(day, o.[PlacedAt], CAST('2025-03-01T00:00:00' AS datetime2)) > 0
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
       DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS datetime2), o.[PlacedAt]) AS [HoursFromNewYear]
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEDIFF(day, o.[PlacedAt], CAST('2025-03-01T00:00:00' AS datetime2)) > 0
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model name and version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult is written as native SQL (CreateSQLQuery) because HQL has no DATEDIFF/DATEADD function registered by default in the MsSql2012Dialect, and the caller registers no custom function; the LINQ provider is not assumed to translate EF.Functions.DateDiffDay or DateTime.AddDays.",
    "The SQL text is kept identically in FindResult.cs (as a raw string constant) and in FindResult.sql.",
    "EF.Functions.DateDiffDay(a, b) is DATEDIFF(day, a, b); DateDiffHour likewise; DateTime.AddDays(30) is DATEADD(day, 30, ...). The date literals are written as ISO 8601 strings cast to datetime2, which does not depend on DATEFORMAT or language.",
    "The DueAt and HoursFromNewYear columns are read as DateTime and Int32 through AddScalar; rows are returned as object[] in the order CompanyId, OrderId, DueAt, HoursFromNewYear.",
    "Table names are the names in the Table attributes (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks), and every table is written in brackets with schema {{schema}}.",
    "Column names equal property names, since the input gives no column names.",
    "Single integer keys (ShopCustomer, ShopProduct, ShopDepartment, ShopProductLink) are mapped with the identity generator, following the EF convention for a single integer key; the composite keys use composite-id mapped=\"true\" with the entity itself as identifier, so the three multi-key entities override Equals and GetHashCode on their key properties.",
    "Non-nullable reference properties are mapped not-null=\"true\" and given the null-forgiving initializer; nullable reference and int? properties are mapped without not-null.",
    "decimal properties are mapped with precision 18 and scale 2, the EF default for SQL Server, since the input gives no column type.",
    "DateTime properties are mapped as type DateTime and bool properties as Boolean; the input has no navigation properties, so no associations are mapped, and ParentDepartmentId stays a plain property.",
    "All entity classes are in one file, Shop.cs, in namespace Shop; the mapping is in one file, Shop.hbm.xml, with class names qualified by the namespace and no assembly attribute on the root.",
    "The query class is named FindResultQuery because a static class cannot contain a method with its own name.",
    "The EF column type of DateTime is assumed to be datetime2 in the existing tables; the reads work with either datetime or datetime2.",
    "No LINQ or HQL form of FindResult is provided, so no HQL file is needed."
  ]
}
```