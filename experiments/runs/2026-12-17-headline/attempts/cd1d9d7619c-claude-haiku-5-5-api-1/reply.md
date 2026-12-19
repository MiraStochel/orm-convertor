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
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" type="DateTime" not-null="true">
      <column name="PlacedAt" sql-type="datetime2(3)" not-null="true" />
    </property>
    <property name="IsCancelled" column="IsCancelled" type="bool" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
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

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="bool" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="int" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindDateArithmetic.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindDateArithmeticQuery
{
    private const string Sql = """
        SELECT o.[CompanyId] AS CompanyId,
               o.[OrderId] AS OrderId,
               DATEADD(day, 30, o.[PlacedAt]) AS DueAt,
               DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS DATETIME2(3)), o.[PlacedAt]) AS HoursFromNewYear
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE DATEDIFF(day, o.[PlacedAt], CAST('2025-03-01T00:00:00' AS DATETIME2(3))) > 0
        """;

    public static IQuery FindDateArithmetic(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("CompanyId", NHibernateUtil.Int32)
            .AddScalar("OrderId", NHibernateUtil.Int32)
            .AddScalar("DueAt", NHibernateUtil.DateTime)
            .AddScalar("HoursFromNewYear", NHibernateUtil.Int32);
    }
}
```

FILE: FindDateArithmetic.sql | SqlQuery
```sql
SELECT o.[CompanyId] AS CompanyId,
       o.[OrderId] AS OrderId,
       DATEADD(day, 30, o.[PlacedAt]) AS DueAt,
       DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS DATETIME2(3)), o.[PlacedAt]) AS HoursFromNewYear
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEDIFF(day, o.[PlacedAt], CAST('2025-03-01T00:00:00' AS DATETIME2(3))) > 0
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindDateArithmetic is translated as native SQL (session.CreateSQLQuery) because HQL has no DATEDIFF/DATEADD functions registered by default and NHibernate's LINQ provider has no EF.Functions equivalent; the SQL reproduces EF's translation: DATEDIFF(day, PlacedAt, '2025-03-01') > 0, DATEADD(day, 30, PlacedAt), DATEDIFF(hour, '2025-01-01', PlacedAt).",
    "The literal dates are written as CAST('...T00:00:00' AS DATETIME2(3)) to avoid language-dependent string-to-date conversion; this is the same instant EF sends as a DateTime parameter.",
    "Each row comes back as object[] with the scalars CompanyId, OrderId, DueAt, HoursFromNewYear in that order, mapped with NHibernateUtil.Int32 / DateTime / Int32.",
    "The SQL text is embedded as a raw string constant in the C# query file and also written as the separate SqlQuery file; the two are kept identical.",
    "Only scalar columns are mapped. The foreign keys (ShopOrders to ShopCustomers, ShopOrderLines to ShopOrders and ShopProducts, and so on) are not mapped as many-to-one or one-to-many associations because the input has no navigation properties; the FK columns are plain int properties.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation use a composite-id without a class attribute, so the entity is its own identifier; they override Equals and GetHashCode over their key properties as NHibernate requires.",
    "ShopCustomer uses an identity generator (the column is IDENTITY). ShopProduct, ShopDepartment and ShopProductLink use the assigned generator because their keys are not identity columns. The generators matter only for writes, which this translation does not perform.",
    "The Sku column is VARCHAR(32), so it is mapped with type AnsiString and length 32; the other string columns are NVARCHAR and map to type string with their lengths.",
    "The decimal columns DECIMAL(18,4) are mapped with precision 18 and scale 4; PlacedAt is DATETIME2(3) and is mapped with sql-type datetime2(3).",
    "Entity properties are public virtual with a null-forgiving initializer (= null!) on non-nullable reference types, so that they compile cleanly with nullable reference types enabled; nullable columns are typed string? and int?.",
    "The hbm.xml mapping is one file (Shop.hbm.xml) for all entity classes, with no assembly attribute on the root element; class names are fully qualified as Shop.<ClassName>.",
    "The entity file declares using System; explicitly because HashCode is needed and the caller's implicit usings do not cover entity files.",
    "The query class is named FindDateArithmeticQuery; the method FindDateArithmetic keeps the source's query name. No query parameters exist, so only the session parameter is taken."
  ]
}
```