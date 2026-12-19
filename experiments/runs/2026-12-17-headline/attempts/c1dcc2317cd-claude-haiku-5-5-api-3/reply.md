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

    public override int GetHashCode() =>
        HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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
      <generator class="assigned" />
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
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" />
    <property name="Sku" column="Sku" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="IsDiscontinued" column="IsDiscontinued" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" />
    <property name="ToProductId" column="ToProductId" />
  </class>
</hibernate-mapping>
```

FILE: FindAverageInAProjection.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindAverageInAProjectionQuery
{
    public static IQuery FindAverageInAProjection(ISession session)
    {
        const string sql = """
            SELECT ol.ProductId AS ProductId, AVG(ol.Quantity) AS AverageQuantity, AVG(ol.UnitPrice) AS AveragePrice
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.ProductId
            """;
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindAverageInAProjection.sql | SqlQuery
```sql
SELECT ol.ProductId AS ProductId, AVG(ol.Quantity) AS AverageQuantity, AVG(ol.UnitPrice) AS AveragePrice
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The table of ShopOrderLine is ShopOrderLines, as the SQL of FindAverageInAProjection names it. The other tables are not named anywhere in the input, so I pluralized their class names: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks.",
    "Column names equal property names, and the primary keys are the key fields named by the input (single key for ShopCustomer, ShopProduct, ShopDepartment, ShopProductLink; composite keys for ShopOrder, ShopOrderLine, ShopOrderLineAllocation, using the leading fields that identify the row, including CompanyId in each composite key).",
    "Identifiers use the 'assigned' generator because the input shows no identity generation.",
    "No associations are mapped, because the input declares no relationships and the property names are kept as they are.",
    "The composite-key classes are mapped with composite-id mapped=\"true\", so they override Equals and GetHashCode over their key properties, as NHibernate requires for mapped composite identifiers. This is an addition beyond the input's members.",
    "Nullable value types and reference types follow the input (int? ParentDepartmentId, string? Notes). Non-nullable string properties are initialized with null! to avoid nullable warnings; this changes no mapped behaviour.",
    "The root element has no assembly attribute, as instructed; class names are written as Shop.<ClassName> and the caller's build supplies the assembly name.",
    "FindAverageInAProjection is written as native SQL (session.CreateSQLQuery) and not as HQL or LINQ. HQL avg() returns a double and NHibernate's cast of it cannot reproduce T-SQL AVG semantics: AVG over an int column is integer-truncated in SQL Server, and AVG over a decimal column keeps the column's scale with truncation. Native SQL therefore returns the same types and values as the source. Each row comes back as object[] in the order ProductId, AverageQuantity, AveragePrice.",
    "The query class is named FindAverageInAProjectionQuery because a static class cannot share the name of its method.",
    "The {{schema}} placeholder is written in the SQL text inside the C# file and in the .sql file, and in the mapping's schema attributes.",
    "The entity file carries 'using System;' because DateTime and HashCode are needed and the caller's implicit usings do not apply to entity files as a substitute for it."
  ]
}
```