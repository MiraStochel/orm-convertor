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
    <property name="UnitPrice" column="UnitPrice" precision="18" scale="2" not-null="true" />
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
    <property name="UnitPrice" column="UnitPrice" precision="18" scale="2" not-null="true" />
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

FILE: FindSetOperationChain.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSetOperationChainQuery
{
    public const string Sql = """
        SELECT [u].[Text] AS [Text]
        FROM (
            SELECT [ol].[Description] AS [Text]
            FROM [{{schema}}].[ShopOrderLines] AS [ol]
            WHERE [ol].[Quantity] > 5
            UNION
            SELECT [p].[ProductName] AS [Text]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE [p].[UnitPrice] > 100
        ) AS [u]
        EXCEPT
        SELECT [e].[ProductName] AS [Text]
        FROM [{{schema}}].[ShopProducts] AS [e]
        WHERE [e].[UnitPrice] < 20;
        """;

    public static IQuery FindSetOperationChain(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("Text", NHibernateUtil.String);
    }
}
```

FILE: FindSetOperationChain.sql | SqlQuery
```sql
SELECT [u].[Text] AS [Text]
FROM (
    SELECT [ol].[Description] AS [Text]
    FROM [{{schema}}].[ShopOrderLines] AS [ol]
    WHERE [ol].[Quantity] > 5
    UNION
    SELECT [p].[ProductName] AS [Text]
    FROM [{{schema}}].[ShopProducts] AS [p]
    WHERE [p].[UnitPrice] > 100
) AS [u]
EXCEPT
SELECT [e].[ProductName] AS [Text]
FROM [{{schema}}].[ShopProducts] AS [e]
WHERE [e].[UnitPrice] < 20;
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "HQL and NHibernate's LINQ provider have no set operators (Union, Except), so FindSetOperationChain is translated as a native T-SQL query through session.CreateSQLQuery; its SQL is embedded as a constant and also written to FindSetOperationChain.sql.",
    "The query has the same semantics as the source: (ShopOrderLines with Quantity > 5 UNION ShopProducts with UnitPrice > 100) EXCEPT (ShopProducts with UnitPrice < 20), with distinct rows and SQL Server's NULL handling for UNION and EXCEPT, as in the EF translation.",
    "The query takes no parameters; the literal constants 5, 100 and 20 are written inline instead of being parameterized.",
    "The native query has one scalar column, so each row comes back as a string (typed with AddScalar(\"Text\", NHibernateUtil.String)), not as an array of fields.",
    "Column names are the EF default names (the property names), since the source has no column attributes; the table names and the {{schema}} placeholder come from the Table annotations.",
    "Keys: the single-column keys (CustomerId, ProductId, DepartmentId, LinkId) are identity columns, as EF maps int keys by default on SQL Server.",
    "Composite keys are mapped with composite-id mapped=\"true\", so the entity class is its own identifier; ShopOrder, ShopOrderLine and ShopOrderLineAllocation therefore override Equals and GetHashCode over their key properties. This is an addition beyond the source.",
    "Non-nullable reference-type properties are mapped with not-null=\"true\" and nullable ones (string?, int?) without it; this affects only writes, not the rows read.",
    "Decimal properties are mapped with precision 18 and scale 2, the EF default for SQL Server; this affects only DDL and writes.",
    "Non-nullable reference-type properties are initialized with null! to avoid nullable warnings; this is not a mapping change.",
    "The mapping file is one document for all seven entity classes, without an assembly attribute; class names are written without the assembly name, which the caller's build supplies.",
    "The entity file carries using System only, since it needs DateTime and HashCode; no other usings are needed there."
  ]
}
```