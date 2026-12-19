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

public static class FindCollectionParameterOverAnIntermediateResultQueries
{
    private const string Hql = """
        select ol.CompanyId, ol.OrderId, count(ol.LineNumber)
        from ShopOrderLine ol, ShopOrder o
        where ol.CompanyId = o.CompanyId
          and ol.OrderId = o.OrderId
          and ol.ProductId in (:ids)
        group by ol.CompanyId, ol.OrderId
        """;

    public static IQuery FindCollectionParameterOverAnIntermediateResult(ISession session, IList<int> ids)
    {
        return session.CreateQuery(Hql).SetParameterList("ids", ids);
    }
}
```

FILE: FindCollectionParameterOverAnIntermediateResult.hql | HqlQuery
```hql
select ol.CompanyId, ol.OrderId, count(ol.LineNumber)
from ShopOrderLine ol, ShopOrder o
where ol.CompanyId = o.CompanyId
  and ol.OrderId = o.OrderId
  and ol.ProductId in (:ids)
group by ol.CompanyId, ol.OrderId
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The SQL CTE and JOIN are rewritten as one HQL query: HQL has no derived tables, so the source's LineCount CTE is replaced by an implicit join of ShopOrderLine and ShopOrder, filtered by ProductId in :ids and grouped by CompanyId and OrderId. Each group is counted over the matching lines, which yields the same rows as the source (an order with no matching line gives no row in either form).",
    "COUNT(*) is written as count(ol.LineNumber). LineNumber is part of the non-null composite key, so the count is the same.",
    "In NHibernate the count comes back as Int64 (long), while SQL Server COUNT returns int. HQL cast was not used because its type names are not certain in NHibernate 5.7; the caller must compare the values numerically.",
    "The collection parameter ids is an IList<int> passed to SetParameterList, which expands it for the IN clause.",
    "The method class is named FindCollectionParameterOverAnIntermediateResultQueries because C# does not allow a member to have the name of its enclosing type.",
    "The query is written in HQL, so no SqlQuery file is produced; the source SQL file is translated, not kept.",
    "Table names not given by the input are assumed: ShopCustomers, ShopProducts, ShopDepartments, ShopProductLinks and ShopOrderLineAllocations. ShopOrders and ShopOrderLines are taken from the SQL.",
    "Keys are assumed: ShopCustomer.CustomerId, ShopProduct.ProductId, ShopDepartment.DepartmentId and ShopProductLink.LinkId are single keys, assigned by the caller. ShopOrder is keyed by (CompanyId, OrderId), ShopOrderLine by (CompanyId, OrderId, LineNumber) and ShopOrderLineAllocation by (CompanyId, OrderId, LineNumber, AllocationId), as the composite keys of the source SQL suggest.",
    "Composite keys use composite-id with mapped=\"true\", so each composite entity is its own identifier. To satisfy NHibernate, Equals and GetHashCode were added to those four classes. These are members, not attributes, and the mapped properties are still public virtual.",
    "Column names equal property names. Default NHibernate types are used for DateTime, decimal, bool and string.",
    "Non-nullable reference properties carry '= null!' so that the nullable build emits no warnings. Nullable properties keep their '?' markers.",
    "Entity names in HQL rely on NHibernate's default auto-import of the unqualified class name. The mapping has no assembly attribute, as required.",
    "Relationships between entities are not mapped, because the input declares no navigation properties.",
    "The mapping file contains every entity class in one document named Shop.hbm.xml, and the entity classes are in one file named Shop.cs. The schema {{schema}} is written on every class element."
  ]
}
```