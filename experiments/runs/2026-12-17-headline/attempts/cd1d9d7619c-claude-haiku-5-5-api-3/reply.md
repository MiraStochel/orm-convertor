FILE: ShopEntities.cs | CSharpEntity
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
    <id name="CustomerId" type="int">
      <column name="CustomerId" not-null="true" />
      <generator class="identity" />
    </id>
    <property name="Name" type="string">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true" class="Shop.ShopOrder">
      <key-property name="CompanyId" type="int">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="int">
        <column name="OrderId" not-null="true" />
      </key-property>
    </composite-id>
    <property name="CustomerId" type="int">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt" type="DateTime">
      <column name="PlacedAt" sql-type="datetime2(3)" not-null="true" />
    </property>
    <property name="IsCancelled" type="boolean">
      <column name="IsCancelled" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true" class="Shop.ShopOrderLine">
      <key-property name="CompanyId" type="int">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="int">
        <column name="OrderId" not-null="true" />
      </key-property>
      <key-property name="LineNumber" type="int">
        <column name="LineNumber" not-null="true" />
      </key-property>
    </composite-id>
    <property name="ProductId" type="int">
      <column name="ProductId" not-null="true" />
    </property>
    <property name="Description" type="string">
      <column name="Description" length="200" not-null="true" />
    </property>
    <property name="Quantity" type="int">
      <column name="Quantity" not-null="true" />
    </property>
    <property name="UnitPrice" type="decimal">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true" class="Shop.ShopOrderLineAllocation">
      <key-property name="CompanyId" type="int">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="int">
        <column name="OrderId" not-null="true" />
      </key-property>
      <key-property name="LineNumber" type="int">
        <column name="LineNumber" not-null="true" />
      </key-property>
      <key-property name="AllocationId" type="int">
        <column name="AllocationId" not-null="true" />
      </key-property>
    </composite-id>
    <property name="AllocatedQuantity" type="int">
      <column name="AllocatedQuantity" not-null="true" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" type="int">
      <column name="ProductId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="ProductName" type="string">
      <column name="ProductName" length="100" not-null="true" />
    </property>
    <property name="Sku" type="AnsiString">
      <column name="Sku" length="32" not-null="true" />
    </property>
    <property name="UnitPrice" type="decimal">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" type="boolean">
      <column name="IsDiscontinued" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" type="int">
      <column name="DepartmentId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="int">
      <column name="ParentDepartmentId" />
    </property>
    <property name="Name" type="string">
      <column name="Name" length="100" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" type="int">
      <column name="LinkId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="FromProductId" type="int">
      <column name="FromProductId" not-null="true" />
    </property>
    <property name="ToProductId" type="int">
      <column name="ToProductId" not-null="true" />
    </property>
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
        SELECT o.[CompanyId] AS [CompanyId],
               o.[OrderId] AS [OrderId],
               DATEADD(day, 30, o.[PlacedAt]) AS [DueAt],
               DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS DATETIME2(3)), o.[PlacedAt]) AS [HoursFromNewYear]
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
SELECT o.[CompanyId] AS [CompanyId],
       o.[OrderId] AS [OrderId],
       DATEADD(day, 30, o.[PlacedAt]) AS [DueAt],
       DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS DATETIME2(3)), o.[PlacedAt]) AS [HoursFromNewYear]
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEDIFF(day, o.[PlacedAt], CAST('2025-03-01T00:00:00' AS DATETIME2(3))) > 0
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query FindDateArithmetic is written as native SQL (session.CreateSQLQuery) with AddScalar for the four columns, because EF.Functions.DateDiffDay/DateDiffHour need SQL Server DATEDIFF with a datepart keyword, which HQL and the NHibernate LINQ provider cannot reliably emit without dialect-specific registration. The SQL is kept both as a const in the C# file and as FindDateArithmetic.sql.",
    "The SQL-side semantics match EF: DATEDIFF(day, PlacedAt, 2025-03-01) > 0 for the filter, DATEADD(day, 30, PlacedAt) for DueAt, and DATEDIFF(hour, 2025-01-01, PlacedAt) for HoursFromNewYear. Literals are ISO 8601 strings cast to DATETIME2(3).",
    "The query class is named FindDateArithmeticQuery so that it does not share a name with its method FindDateArithmetic.",
    "Tables are mapped without associations: foreign-key columns (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId) are plain properties, since the task requires only the same tables and rows.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation use a composite-id with mapped=\"true\" and class equal to the entity itself, with Equals and GetHashCode overridden over the key properties, as NHibernate requires for this form.",
    "Identity generation is used for ShopCustomers.CustomerId; all other keys are assigned.",
    "DATETIME2(3) columns are mapped with type DateTime and sql-type datetime2(3) in the column element; the database type stays unchanged.",
    "ShopProducts.Sku (VARCHAR(32)) is mapped with type AnsiString so that it stays non-Unicode.",
    "DECIMAL(18,4) columns are mapped with type decimal, precision 18 and scale 4.",
    "The mapping document has no assembly attribute and uses fully qualified class names (Shop.ShopCustomer etc.); the schema {{schema}} is written on every class element.",
    "Entity properties are public virtual with no attributes; non-nullable reference properties are initialised with null! to satisfy nullable reference types.",
    "ShopEntities.cs includes using System because DateTime and HashCode are used; the query file includes using NHibernate only, because the query needs ISession, IQuery and NHibernateUtil.",
    "No HQL or LINQ query files are produced, because the only query is written in native SQL."
  ]
}
```