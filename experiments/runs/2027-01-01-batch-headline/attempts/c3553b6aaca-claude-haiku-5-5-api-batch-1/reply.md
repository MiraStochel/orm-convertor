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
    <property name="PlacedAt" column="PlacedAt" sql-type="datetime2(3)" not-null="true" />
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

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session)
    {
        const string sql = """
            SELECT ol.[ProductId] AS [ProductId],
                   STRING_AGG(ol.[Description], N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber]) AS [Descriptions]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[Quantity] > 1
            GROUP BY ol.[ProductId]
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("ProductId", NHibernateUtil.Int32)
            .AddScalar("Descriptions", NHibernateUtil.String);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT ol.[ProductId] AS [ProductId],
       STRING_AGG(ol.[Description], N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber]) AS [Descriptions]
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.[Quantity] > 1
GROUP BY ol.[ProductId]
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult is translated as native SQL (session.CreateSQLQuery) because HQL and the NHibernate LINQ provider have no ordered string aggregation (no string_agg/WITHIN GROUP) and the caller registers no custom SQL function. The SQL uses STRING_AGG with WITHIN GROUP (ORDER BY LineNumber), which is available on SQL Server 2022 at compatibility level 160, and separator N'; '.",
    "The class holding the query method is named FindResultQuery, because a member with the same name as its enclosing class (FindResult) is not allowed in C#. The method name FindResult is kept.",
    "Within one ProductId group, rows with equal LineNumber (possible across different orders or companies, since LineNumber is only unique per order) have no defined order in either the EF source or the translation; the translation orders only by LineNumber, as the source does.",
    "Native SQL with AddScalar returns each row as object[] in the order ProductId, Descriptions, as the caller expects.",
    "The SQL text is embedded in the C# file as a constant and also written as the separate SqlQuery file; both carry the same text.",
    "The entities carry no associations: foreign-key columns (CustomerId, CompanyId/OrderId, ProductId, FromProductId, ToProductId, ParentDepartmentId) are mapped as plain scalar properties, because no query needs navigation and the mapped tables stay the same.",
    "Composite keys are mapped with composite-id mapped=\"true\" directly on the entity classes. The composite-key entities override Equals and GetHashCode over their key properties, as NHibernate requires for this mapping style.",
    "Sku (VARCHAR(32)) is mapped with type AnsiString so that it is read and written as varchar; Name, Notes and other NVARCHAR columns are mapped with explicit lengths matching the DDL. PlacedAt is mapped with sql-type datetime2(3); decimal columns use precision 18 and scale 4.",
    "Non-nullable reference properties are declared with the null-forgiving initializer '= null!' to avoid nullable warnings without changing the mapping.",
    "The identity generator is used for ShopCustomer.CustomerId; all other single-column keys are assigned, as the DDL has no identity on them.",
    "The hbm.xml file is one document for all seven classes and has no assembly attribute; the schema placeholder {{schema}} is written literally in the table annotations and in the SQL text.",
    "Entity files carry 'using System;' because the entity shape names no implicit usings; the query file carries only 'using NHibernate;' because System, System.Collections.Generic and System.Linq are supplied by the caller."
  ]
}
```