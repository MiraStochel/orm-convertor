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
  <class name="Shop.ShopCustomer" schema="{{schema}}" table="ShopCustomers">
    <id name="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" />
    <property name="Notes" />
  </class>

  <class name="Shop.ShopOrder" schema="{{schema}}" table="ShopOrders">
    <composite-id mapped="true">
      <key-property name="CompanyId" />
      <key-property name="OrderId" />
    </composite-id>
    <property name="CustomerId" />
    <property name="PlacedAt" />
    <property name="IsCancelled" />
  </class>

  <class name="Shop.ShopOrderLine" schema="{{schema}}" table="ShopOrderLines">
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

  <class name="Shop.ShopOrderLineAllocation" schema="{{schema}}" table="ShopOrderLineAllocations">
    <composite-id mapped="true">
      <key-property name="CompanyId" />
      <key-property name="OrderId" />
      <key-property name="LineNumber" />
      <key-property name="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" />
    <property name="Notes" />
  </class>

  <class name="Shop.ShopProduct" schema="{{schema}}" table="ShopProducts">
    <id name="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" />
    <property name="Sku" />
    <property name="UnitPrice" />
    <property name="IsDiscontinued" />
  </class>

  <class name="Shop.ShopDepartment" schema="{{schema}}" table="ShopDepartments">
    <id name="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" />
    <property name="Name" />
  </class>

  <class name="Shop.ShopProductLink" schema="{{schema}}" table="ShopProductLinks">
    <id name="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" />
    <property name="ToProductId" />
  </class>
</hibernate-mapping>
```

FILE: FindJoinOverTwoColumns.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindJoinOverTwoColumnsQueries
{
    public static IQuery FindJoinOverTwoColumns(ISession session)
    {
        const string hql = """
        select ol.Description, o.CustomerId
        from ShopOrderLine ol, ShopOrder o
        where ol.CompanyId = o.CompanyId
          and ol.OrderId = o.OrderId
          and o.CustomerId > 0
        """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindJoinOverTwoColumns.hql | HqlQuery
```hql
select ol.Description, o.CustomerId
from ShopOrderLine ol, ShopOrder o
where ol.CompanyId = o.CompanyId
  and ol.OrderId = o.OrderId
  and o.CustomerId > 0
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are assumed plural: ShopOrders and ShopOrderLines are taken from the SQL; ShopCustomers, ShopOrderLineAllocations, ShopProducts, ShopDepartments and ShopProductLinks are assumed by the same pattern. All live in schema {{schema}}.",
    "Column names are assumed to equal the property names, as the SQL implies for ShopOrders and ShopOrderLines.",
    "Primary keys are guessed: ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId); ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink use their single Id property.",
    "Composite keys use composite-id with mapped=\"true\" and no Equals/GetHashCode overrides, since the no-attributes shape was kept; the entity serves as its own identifier. This may affect identity-map behaviour when the same key is loaded through different paths, but not the rows returned by the query.",
    "Entity properties are declared public virtual; non-nullable reference properties are initialised with null! to avoid nullable warnings. Nullable columns are Notes (string) and ParentDepartmentId (int?).",
    "No many-to-one or one-to-many associations are mapped, because the input contains no navigation and the task asks only for the same tables and rows.",
    "Decimal properties have no explicit precision or scale; this affects only DDL generation, not reads.",
    "The ad hoc join with two-column ON condition is written as an equivalent theta-style join in HQL (from ShopOrderLine ol, ShopOrder o where ...), which yields the same inner-join rows without relying on HQL ad hoc join syntax.",
    "The query returns a projection read positionally: each row is an object[] of Description (string) and CustomerId (int), in that order.",
    "The query class is named FindJoinOverTwoColumnsQueries because a C# member cannot have the same name as its enclosing type; the method is named FindJoinOverTwoColumns as required.",
    "The HQL text is also embedded as a raw string literal in the C# method, so the method is self-contained.",
    "No SqlQuery file is produced, because the query is translated to HQL rather than native SQL.",
    "The mapping file carries no assembly attribute on hibernate-mapping, as the rules require."
  ]
}
```