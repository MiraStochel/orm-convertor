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
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" />
    <property name="PlacedAt" column="PlacedAt" />
    <property name="IsCancelled" column="IsCancelled" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" />
    <property name="Description" column="Description" />
    <property name="Quantity" column="Quantity" />
    <property name="UnitPrice" column="UnitPrice" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" />
    <property name="Sku" column="Sku" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="IsDiscontinued" column="IsDiscontinued" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="identity" />
    </id>
    <property name="FromProductId" column="FromProductId" />
    <property name="ToProductId" column="ToProductId" />
  </class>
</hibernate-mapping>
```

FILE: FindDateArithmetic.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindDateArithmeticQuery
{
    public const string Sql = """
        SELECT o.CompanyId,
               o.OrderId,
               DATEADD(day, 30, o.PlacedAt) AS DueAt,
               DATEDIFF(hour, DATETIME2FROMPARTS(2025, 1, 1, 0, 0, 0, 0, 0), o.PlacedAt) AS HoursFromNewYear
        FROM {{schema}}.ShopOrders AS o
        WHERE DATEDIFF(day, o.PlacedAt, DATETIME2FROMPARTS(2025, 3, 1, 0, 0, 0, 0, 0)) > 0
        """;

    public static IQuery FindDateArithmetic(ISession session)
    {
        return session.CreateSQLQuery(Sql);
    }
}
```

FILE: FindDateArithmetic.sql | SqlQuery
```sql
SELECT o.CompanyId,
       o.OrderId,
       DATEADD(day, 30, o.PlacedAt) AS DueAt,
       DATEDIFF(hour, DATETIME2FROMPARTS(2025, 1, 1, 0, 0, 0, 0, 0), o.PlacedAt) AS HoursFromNewYear
FROM {{schema}}.ShopOrders AS o
WHERE DATEDIFF(day, o.PlacedAt, DATETIME2FROMPARTS(2025, 3, 1, 0, 0, 0, 0, 0)) > 0
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindDateArithmetic is written as native T-SQL (session.CreateSQLQuery) rather than HQL or the LINQ provider, because the default NHibernate SQL Server dialect has no reliable registered mapping for DATEDIFF/DATEADD with the required argument order; the SQL reproduces the EF Core SQL Server translation: DATEDIFF(day, PlacedAt, 2025-03-01) > 0, DATEADD(day, 30, PlacedAt), DATEDIFF(hour, 2025-01-01, PlacedAt).",
    "The EF Core literals new DateTime(2025,1,1) and new DateTime(2025,3,1) are written as DATETIME2FROMPARTS(...) with precision 0, which yields the same instants without relying on string-to-date conversion settings.",
    "The rows are returned as object[] in the column order CompanyId, OrderId, DueAt, HoursFromNewYear; no entity mapping is used for this query.",
    "The SQL text is embedded as a constant in the C# file and also given as a separate .sql file; both carry the same text with the {{schema}} placeholder.",
    "The query class is named FindDateArithmeticQuery; the method is FindDateArithmetic(ISession session) as required.",
    "Surrogate keys (CustomerId, ProductId, DepartmentId, LinkId) are assumed to be identity columns in SQL Server and are mapped with the identity generator.",
    "Composite keys are mapped with composite-id mapped=\"true\": the entity classes ShopOrder, ShopOrderLine and ShopOrderLineAllocation carry Equals and GetHashCode overrides over their key properties, as NHibernate requires for entity-as-identifier mappings.",
    "Column names equal property names, as in the EF Core input, which has no explicit column attributes; no column types, precisions or scales are declared, so NHibernate defaults apply (for example decimal(19,5) for writes; reads are unaffected).",
    "No not-null constraints are declared; the input's nullability is kept in the C# types only, which does not change what the queries read.",
    "Non-nullable string properties are initialised with null! to avoid nullable-reference warnings; this has no effect on mapping.",
    "The input has no navigation properties, so no associations are mapped.",
    "The mapping file is a single Shop.hbm.xml with fully qualified class names and no assembly attribute, as the specification requires.",
    "The {{schema}} placeholder is written as the schema in the mapping document and in the SQL text, as required.",
    "Entity files include using System; because the entity classes use DateTime and HashCode; query files do not repeat implicit usings."
  ]
}
```