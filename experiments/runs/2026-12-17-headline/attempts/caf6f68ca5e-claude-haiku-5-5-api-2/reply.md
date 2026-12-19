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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" />
    <property name="Sku" column="Sku" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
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
  "model": "Claude, a model made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindDateArithmetic is written as native T-SQL (session.CreateSQLQuery) because DATEDIFF and DATEADD are not standard HQL/LINQ functions in NHibernate's default SQL Server dialect; registering them would need configuration, which is out of scope.",
    "EF.Functions.DateDiffDay(a, b) is translated to DATEDIFF(day, a, b); EF.Functions.DateDiffHour(a, b) to DATEDIFF(hour, a, b); DateTime.AddDays(30) to DATEADD(day, 30, col). The filter DateDiffDay(PlacedAt, 2025-03-01) > 0 is kept as written.",
    "The literal 2025-03-01 and 2025-01-01 are written as CAST('...T00:00:00' AS datetime2) so that the value does not depend on the session's date language settings.",
    "The SQL text is inlined as a raw string constant in the C# method and also given as the separate .sql file; both are identical.",
    "AddScalar fixes the result types: CompanyId, OrderId and HoursFromNewYear as Int32, DueAt as DateTime. Rows are returned as object[] in the order of the select list.",
    "No parameters are needed, so the method takes only ISession session.",
    "Single int [Key] properties are mapped with the identity generator, following the Entity Framework convention; the database generates these keys. No insert is performed by the translated code.",
    "Entities with composite primary keys are mapped with composite-id mapped=\"true\", so the entity class is its own identifier. Equals and GetHashCode are overridden on those classes to compare the key properties.",
    "Column names equal property names; table names and the schema {{schema}} are taken from the Table attributes.",
    "not-null is set on properties whose C# type is non-nullable, following the nullability of the input; nullable properties (Notes, ParentDepartmentId) have no not-null.",
    "Non-nullable string properties are initialized with null! to satisfy nullable reference types without changing behavior.",
    "The input has no navigation properties or foreign-key associations, so none are mapped.",
    "All classes are in one hbm.xml document, using full class names (Shop.ShopCustomer, ...). The root element carries no assembly attribute, as required.",
    "Property types are inferred by NHibernate from the C# property types (DateTime, decimal, bool, int?), with no explicit type attributes."
  ]
}
```