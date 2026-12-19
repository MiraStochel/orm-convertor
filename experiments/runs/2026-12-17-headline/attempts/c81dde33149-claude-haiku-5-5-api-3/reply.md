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
        obj is ShopOrderLine other && CompanyId == other.CompanyId
            && OrderId == other.OrderId && LineNumber == other.LineNumber;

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
        obj is ShopOrderLineAllocation other && CompanyId == other.CompanyId
            && OrderId == other.OrderId && LineNumber == other.LineNumber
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
    <property name="Notes" column="Notes" type="string" length="400" />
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
      <column name="UnitPrice" precision="18" scale="4" />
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
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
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

FILE: FindSetOperation.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class FindSetOperationQuery
{
    public static IQuery FindSetOperation(ISession session)
    {
        const string sql = """
            SELECT [ol].[Description] AS [Text]
            FROM [{{schema}}].[ShopOrderLines] AS [ol]
            WHERE [ol].[Quantity] > 5
            UNION
            SELECT [p].[ProductName] AS [Text]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE [p].[UnitPrice] > 100
            """;
        return session.CreateSQLQuery(sql).AddScalar("Text", NHibernateUtil.String);
    }
}
```

FILE: FindSetOperation.sql | SqlQuery

```sql
SELECT [ol].[Description] AS [Text]
FROM [{{schema}}].[ShopOrderLines] AS [ol]
WHERE [ol].[Quantity] > 5
UNION
SELECT [p].[ProductName] AS [Text]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[UnitPrice] > 100
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindSetOperation uses Union, which HQL and the NHibernate LINQ provider do not translate, so it is written as native SQL with a single UNION (distinct, as EF Union is) and the SQL is also inlined as a raw string in the C# file.",
    "The native SQL query uses AddScalar(\"Text\", NHibernateUtil.String), so the caller reads the Text column; with one column the rows may come back as plain values rather than object arrays. The order of rows is not compared, so no ORDER BY is added.",
    "The C# query class is named FindSetOperationQuery because a class cannot share the name of its method FindSetOperation.",
    "Composite keys are mapped with composite-id mapped=\"true\" on the entity itself; the three composite-key entities therefore override Equals and GetHashCode on their key properties so that NHibernate identity works. Those overrides are the only members added beyond the mapped properties.",
    "Single-column keys ShopCustomer.CustomerId uses the identity generator (IDENTITY in the table); ShopProduct, ShopDepartment and ShopProductLink use the assigned generator because their keys have no identity.",
    "Sku is VARCHAR(32) and is mapped with type AnsiString so that the stored type is preserved; PlacedAt (DATETIME2(3)) is mapped as DateTime; decimal(18,4) columns are mapped with precision 18 and scale 4; BIT columns are mapped as boolean.",
    "The input has no navigation properties, so no many-to-one, one-to-many or component associations are mapped; the foreign keys of the database are not mapped and no cascade or lazy loading is configured.",
    "All entity classes live in one file, Shop.cs, and all class mappings in one file, Shop.hbm.xml, which uses namespace=\"Shop\" and carries no assembly attribute; the caller's build supplies the assembly.",
    "Non-nullable reference properties are initialized with null! to avoid nullable warnings; nullable ones (Notes, Notes of allocations) are declared string? and ParentDepartmentId is int?.",
    "The SQL uses the schema placeholder {{schema}} in every table reference, as required, and the query was not run against any database."
  ]
}
```