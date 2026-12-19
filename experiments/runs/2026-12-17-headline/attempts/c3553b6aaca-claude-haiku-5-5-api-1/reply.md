FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = string.Empty;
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
    public virtual string Description { get; set; } = string.Empty;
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
    public virtual string ProductName { get; set; } = string.Empty;
    public virtual string Sku { get; set; } = string.Empty;
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public virtual int DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual string Name { get; set; } = string.Empty;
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" default-lazy="true">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="100" not-null="true" />
    <property name="Notes" column="Notes" length="400" />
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
    <property name="Description" column="Description" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" precision="18" scale="4" not-null="true" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" length="400" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" length="100" not-null="true" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" not-null="true" />
    <property name="ToProductId" column="ToProductId" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindListAggregation.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindListAggregationQuery
{
    private const string Sql = """
        SELECT ol.[ProductId] AS [ProductId],
               STRING_AGG(CAST(ol.[Description] AS NVARCHAR(MAX)), N'; ')
                   WITHIN GROUP (ORDER BY ol.[LineNumber], ol.[CompanyId], ol.[OrderId]) AS [Descriptions]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[Quantity] > 1
        GROUP BY ol.[ProductId]
        """;

    public static IQuery FindListAggregation(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("ProductId", NHibernateUtil.Int32)
            .AddScalar("Descriptions", NHibernateUtil.String);
    }
}
```

FILE: FindListAggregation.sql | SqlQuery
```sql
SELECT ol.[ProductId] AS [ProductId],
       STRING_AGG(CAST(ol.[Description] AS NVARCHAR(MAX)), N'; ')
           WITHIN GROUP (ORDER BY ol.[LineNumber], ol.[CompanyId], ol.[OrderId]) AS [Descriptions]
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.[Quantity] > 1
GROUP BY ol.[ProductId]
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindListAggregation is written as native SQL (session.CreateSQLQuery) with SQL Server STRING_AGG ... WITHIN GROUP. HQL and the LINQ provider of NHibernate 5.7 have no ordered string aggregate, and a dialect function registration would require configuration, which is out of scope.",
    "The source orders the concatenated descriptions by LineNumber only. LineNumber repeats across orders, so ties are possible; CompanyId and OrderId were added as tie-breakers to make the result deterministic. Rows whose LineNumber ties may differ in order from an arbitrary EF run.",
    "The source's Where (Quantity > 1), GroupBy (ProductId) and the separator '; ' are kept as-is. The result columns are ProductId (int) and Descriptions (string), read with AddScalar; the caller passes only the session.",
    "The query class is named FindListAggregationQuery, because a member cannot share the name of its enclosing type; the method keeps the name FindListAggregation.",
    "No HQL file is produced, because the query is native SQL. The SQL text is both embedded in the C# file and written to FindListAggregation.sql.",
    "Composite keys are mapped with composite-id mapped=\"true\": each entity class is its own identifier, so it overrides Equals and GetHashCode over its key properties. Single-column keys use generator identity (ShopCustomer) or assigned (the others).",
    "The input has no navigation properties, so no associations are mapped; foreign-key columns are mapped as plain scalar properties, and the foreign keys stay in the database only.",
    "Properties are mapped without explicit types, so NHibernate infers them from the CLR types, except Sku, which is mapped as AnsiString to match VARCHAR(32). Length and precision/scale are set from the column definitions.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable ones are declared string? and int?.",
    "All seven entity classes are in one file Shop.cs, and all mappings are in one document Shop.hbm.xml with namespace=\"Shop\" and no assembly attribute.",
    "The schema placeholder {{schema}} is written as the schema of every table in the mapping and in the SQL text, as the rules require.",
    "DATETIME2(3) for PlacedAt is left to NHibernate's default DateTime mapping, which uses datetime2 on SQL Server."
  ]
}
```