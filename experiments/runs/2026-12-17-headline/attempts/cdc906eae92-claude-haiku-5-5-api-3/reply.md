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
        obj is ShopOrder other && other.CompanyId == CompanyId && other.OrderId == OrderId;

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
        && other.CompanyId == CompanyId
        && other.OrderId == OrderId
        && other.LineNumber == LineNumber;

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
        && other.CompanyId == CompanyId
        && other.OrderId == OrderId
        && other.LineNumber == LineNumber
        && other.AllocationId == AllocationId;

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
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" />
    <property name="PlacedAt" column="PlacedAt" />
    <property name="IsCancelled" column="IsCancelled" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" />
    <property name="Description" column="Description" />
    <property name="Quantity" column="Quantity" />
    <property name="UnitPrice" column="UnitPrice" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" />
    <property name="Sku" column="Sku" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="IsDiscontinued" column="IsDiscontinued" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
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
            select ol.CompanyId, ol.OrderId, count(ol.LineNumber)
            from Shop.ShopOrderLine ol, Shop.ShopOrder o
            where ol.CompanyId = o.CompanyId
              and ol.OrderId = o.OrderId
              and ol.ProductId in (:ids)
            group by ol.CompanyId, ol.OrderId
            """)
            .SetParameterList("ids", ids);
    }
}
```

FILE: FindCollectionParameterOverAnIntermediateResult.hql | HqlQuery
```hql
select ol.CompanyId, ol.OrderId, count(ol.LineNumber)
from Shop.ShopOrderLine ol, Shop.ShopOrder o
where ol.CompanyId = o.CompanyId
  and ol.OrderId = o.OrderId
  and ol.ProductId in (:ids)
group by ol.CompanyId, ol.OrderId
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names of the entities not used in the input SQL are assumed to be the plural of the class name: ShopCustomers, ShopProducts, ShopDepartments, ShopProductLinks, ShopOrderLineAllocations. ShopOrders and ShopOrderLines are taken from the input SQL.",
    "Column names are assumed to equal the property names in every table.",
    "Primary keys are assumed: ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId); ShopCustomer (CustomerId); ShopProduct (ProductId); ShopDepartment (DepartmentId); ShopProductLink (LinkId).",
    "Composite keys are mapped with composite-id mapped=\"true\", so the entity classes with composite keys override Equals and GetHashCode over their key properties. These overrides are not mapped properties.",
    "Single-column keys use the assigned generator, since the translated code neither inserts nor updates.",
    "The mapping file is one document for all six entity classes, with no assembly attribute on the root and schema=\"{{schema}}\" on every class element.",
    "Entity names in HQL are the full names Shop.ShopOrderLine and Shop.ShopOrder, which do not depend on auto-import.",
    "The query is written in HQL as an inner join of order lines and orders grouped by CompanyId and OrderId, with count of lines whose ProductId is in the list. Since ShopOrders is unique on (CompanyId, OrderId), this returns the same rows as the source CTE joined to ShopOrders.",
    "The source COUNT(*) yields int in SQL Server, while the HQL count yields a 64-bit integer in NHibernate. The values are assumed to be compared by value.",
    "The parameter ids is an IList<int>, bound with SetParameterList. The HQL text is written inline in the C# method, because the method cannot read the .hql file; the same text is also given as the .hql file.",
    "The C# class is named FindCollectionParameterOverAnIntermediateResultQuery, because a member cannot have the same name as its enclosing class.",
    "An empty ids list is not handled specially. NHibernate may not produce valid SQL for an empty IN list, while Dapper returns no rows; the caller is assumed to pass a non-empty list.",
    "Nullable value types and reference types are kept as in the input. Non-nullable string properties are initialised with null! to avoid nullable warnings.",
    "The decimal columns are mapped with NHibernate's default precision and scale, which affects only writes, not reads."
  ]
}
```