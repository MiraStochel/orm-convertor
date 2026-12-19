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
}

public class ShopOrderLineAllocation
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int AllocationId { get; set; }
    public virtual int AllocatedQuantity { get; set; }
    public virtual string? Notes { get; set; }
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

FILE: FindCollectionParameterOverAnIntermediateResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCollectionParameterOverAnIntermediateResultQuery
{
    public static IQuery FindCollectionParameterOverAnIntermediateResult(ISession session, IList<int> ids)
    {
        return session.CreateQuery("""
            select o.CompanyId, o.OrderId, count(l.LineNumber)
            from ShopOrder o, ShopOrderLine l
            where l.CompanyId = o.CompanyId
              and l.OrderId = o.OrderId
              and l.ProductId in (:ids)
            group by o.CompanyId, o.OrderId
            """)
            .SetParameterList("ids", ids);
    }
}
```

FILE: FindCollectionParameterOverAnIntermediateResult.hql | HqlQuery
```text
select o.CompanyId, o.OrderId, count(l.LineNumber)
from ShopOrder o, ShopOrderLine l
where l.CompanyId = o.CompanyId
  and l.OrderId = o.OrderId
  and l.ProductId in (:ids)
group by o.CompanyId, o.OrderId
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source SQL uses a CTE that is joined back to ShopOrders. HQL has no derived tables, so the query is written as a theta join of ShopOrder and ShopOrderLine filtered by ProductId in @ids, grouped by (CompanyId, OrderId) with count(LineNumber). Because ShopOrders is keyed by (CompanyId, OrderId), this returns the same rows as the source: only orders with at least one matching line, with the same per-order line count.",
    "The Lines value comes back as Int64 (NHibernate count() returns long), while the SQL COUNT(*) yields int. Values are numerically equal; the type differs.",
    "The ids parameter is typed IList<int> and bound with SetParameterList. An empty list makes NHibernate emit an empty IN list, which SQL Server rejects; Dapper would return no rows. The caller must pass at least one id.",
    "The query class is named FindCollectionParameterOverAnIntermediateResultQuery because a class cannot have the same name as its member method. The method keeps the required name.",
    "The HQL is embedded as a raw string literal in the method and also written to the .hql file with identical text.",
    "Table names follow the plural pattern visible in the SQL (ShopOrders, ShopOrderLines): ShopCustomers, ShopOrderLineAllocations, ShopProducts, ShopDepartments and ShopProductLinks are assumed. Column names equal property names.",
    "Composite keys are mapped with composite-id mapped=\"true\" on the entity itself, with no separate key class and no Equals/GetHashCode overrides. Single keys use the assigned generator because the input shows no identity behaviour and the queries only read.",
    "Relationships are not mapped: CustomerId, ProductId and the other foreign-key-like fields stay plain properties, because the input declares no navigation properties.",
    "Property types are left to NHibernate's reflection defaults (int, string, DateTime, bool, decimal, nullable int for ParentDepartmentId). Non-nullable string properties carry = null! to avoid nullable warnings.",
    "The mapping is a single Shop.hbm.xml file with no assembly attribute and the schema {{schema}} on every class element. Class names are fully qualified (Shop.ShopOrder, etc.).",
    "No SqlQuery file is produced because the query is written in HQL and not as native SQL.",
    "The input's Shop.cs holds all entity classes, so the translation is one file, Shop.cs, with a file-scoped namespace Shop."
  ]
}
```