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
    <property name="Name" column="Name" type="string" not-null="true" />
    <property name="Notes" column="Notes" type="string" not-null="false" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="bool" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" sql-type="decimal(18,4)" not-null="true" />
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
    <property name="Notes" column="Notes" type="string" not-null="false" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" not-null="true" />
    <property name="Sku" column="Sku" type="string" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" sql-type="decimal(18,4)" not-null="true" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="bool" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" not-null="false" />
    <property name="Name" column="Name" type="string" not-null="true" />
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

FILE: FindListAggregation.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindListAggregationQueries
{
    private const string Sql = """
        SELECT ol.[ProductId] AS [ProductId],
               STRING_AGG(ol.[Description], N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber]) AS [Descriptions]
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
       STRING_AGG(ol.[Description], N'; ') WITHIN GROUP (ORDER BY ol.[LineNumber]) AS [Descriptions]
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.[Quantity] > 1
GROUP BY ol.[ProductId]
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindListAggregation is written as native T-SQL via session.CreateSQLQuery, because HQL and the NHibernate LINQ provider cannot translate string.Join over an ordered group into SQL Server STRING_AGG. The SQL is an SQL Server 2022 query using STRING_AGG ... WITHIN GROUP.",
    "The SQL text is inlined as a constant in the C# query file and also supplied as the SqlQuery file FindListAggregation.sql with identical content.",
    "The C# class holding the method is named FindListAggregationQueries, because a static class and its method cannot share the name FindListAggregation in C#.",
    "The ordering inside each concatenation is by LineNumber only, as in the source. Rows of one product that share a LineNumber (from different orders) have no defined relative order in either the source or the translation, so their concatenated order may differ.",
    "The separator is N'; ' and the filter is Quantity > 1, matching the source. The projection has the columns ProductId (Int32) and Descriptions (String), in that order, read as object[] rows.",
    "The Where, GroupBy and Select of the source are expressed directly in the SQL: GROUP BY ProductId over the rows with Quantity > 1.",
    "Entity classes have no navigation properties, because the source has none. Foreign keys (ShopOrders to ShopCustomers, ShopOrderLines to ShopOrders and ShopProducts, and so on) are not mapped as many-to-one or collection associations; only the scalar columns are mapped.",
    "Entities with composite primary keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) are mapped with composite-id mapped=\"true\". They carry Equals and GetHashCode overrides over their key properties, as NHibernate requires for this mapping style.",
    "ShopCustomers.CustomerId is an identity column and is mapped with generator identity. The other single-column keys (ProductId, DepartmentId, LinkId) are mapped with generator assigned, since the source has no generation attribute for them.",
    "The EF attributes of the source (Table, Key, PrimaryKey) are replaced by the hbm.xml mapping with schema {{schema}}. The source's Microsoft.EntityFrameworkCore using is dropped, and the entity file adds using System for DateTime and HashCode.",
    "Decimal columns are mapped as type decimal with the column sql-type decimal(18,4). DATETIME2(3) for PlacedAt is mapped as type DateTime with no explicit sql-type, since the translation performs no inserts or updates.",
    "Nullable reference properties in the entity classes are declared as string?; non-nullable string properties use = null! to avoid nullability warnings while keeping NHibernate's default constructor.",
    "The mapping document has no assembly attribute on hibernate-mapping, as required, and all classes are in one file, Shop.hbm.xml.",
    "No session factory, configuration or connection string is provided, as required."
  ]
}
```