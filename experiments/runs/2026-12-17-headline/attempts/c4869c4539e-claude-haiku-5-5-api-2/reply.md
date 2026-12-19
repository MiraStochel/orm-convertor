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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" />
    <property name="Notes" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" />
      <key-property name="OrderId" />
    </composite-id>
    <property name="CustomerId" />
    <property name="PlacedAt" />
    <property name="IsCancelled" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" />
      <key-property name="OrderId" />
      <key-property name="LineNumber" />
    </composite-id>
    <property name="ProductId" />
    <property name="Description" />
    <property name="Quantity" />
    <property name="UnitPrice" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" />
      <key-property name="OrderId" />
      <key-property name="LineNumber" />
      <key-property name="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" />
    <property name="Notes" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" />
    <property name="Sku" />
    <property name="UnitPrice" />
    <property name="IsDiscontinued" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" />
    <property name="Name" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" />
    <property name="ToProductId" />
  </class>

</hibernate-mapping>
```

FILE: FindAggregationGroupingAndHaving.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindAggregationGroupingAndHavingQuery
{
    private const string Hql =
        "select ol.ProductId, sum(ol.Quantity), count(*) from ShopOrderLine ol group by ol.ProductId having sum(ol.Quantity) > 10";

    public static IQuery FindAggregationGroupingAndHaving(ISession session) =>
        session.CreateQuery(Hql);
}
```

FILE: FindAggregationGroupingAndHaving.hql | HqlQuery
```text
select ol.ProductId, sum(ol.Quantity), count(*) from ShopOrderLine ol group by ol.ProductId having sum(ol.Quantity) > 10
```

REPORT:
```json
{
  "model": "Claude, Anthropic model (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the entity names in plural, following the table ShopOrderLines named in the SQL: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks. All live in {{schema}}.",
    "Column names equal the property names. The input gives no table or column metadata beyond the SQL.",
    "Key structure is assumed: ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink have a single id (CustomerId, ProductId, DepartmentId, LinkId, generator assigned). ShopOrder has (CompanyId, OrderId), ShopOrderLine has (CompanyId, OrderId, LineNumber), ShopOrderLineAllocation has (CompanyId, OrderId, LineNumber, AllocationId).",
    "Composite keys use a mapped composite-id on the entity itself, so the composite-key entities override Equals and GetHashCode. These overrides are not attributes and not mapped properties.",
    "Entity classes have no associations; foreign-key-like fields (CustomerId, ParentDepartmentId, FromProductId, ToProductId, etc.) are plain scalar properties, as in the input.",
    "Properties are mapped without explicit types or not-null constraints; NHibernate infers the types from the C# property types. Nullable C# types map to nullable columns.",
    "The query is translated to HQL, not native SQL, so no SqlQuery file is written. Entity names resolve through namespace Shop and auto-import.",
    "NHibernate's sum() and count() return Int64, while SQL Server's SUM(int) and COUNT(*) return int. The values are equal numerically but differ in CLR type; the caller must compare them numerically.",
    "The HQL text is embedded as a constant in the C# query file and also written as the separate .hql file. The C# class is named FindAggregationGroupingAndHavingQuery because a class cannot share the name of its method.",
    "The query method takes only ISession session, as the caller's contract requires. Results are object[] rows with the fields ProductId, Total, Lines in that order.",
    "No session factory, configuration or connection string is written, as required."
  ]
}
```