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
    <id name="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" type="string" />
    <property name="Notes" type="string" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" type="int" />
      <key-property name="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" type="int" />
    <property name="PlacedAt" type="DateTime" />
    <property name="IsCancelled" type="boolean" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" type="int" />
      <key-property name="OrderId" type="int" />
      <key-property name="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" type="int" />
    <property name="Description" type="string" />
    <property name="Quantity" type="int" />
    <property name="UnitPrice" type="decimal" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" type="int" />
      <key-property name="OrderId" type="int" />
      <key-property name="LineNumber" type="int" />
      <key-property name="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" type="int" />
    <property name="Notes" type="string" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" type="int">
      <generator class="identity" />
    </id>
    <property name="ProductName" type="string" />
    <property name="Sku" type="string" />
    <property name="UnitPrice" type="decimal" />
    <property name="IsDiscontinued" type="boolean" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" type="int">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" type="int" />
    <property name="Name" type="string" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" type="int">
      <generator class="identity" />
    </id>
    <property name="FromProductId" type="int" />
    <property name="ToProductId" type="int" />
  </class>

</hibernate-mapping>
```

FILE: FindOrdering.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderingQueries
{
    private const string hql = "from Shop.ShopOrderLine ol order by ol.ProductId asc, ol.Quantity desc";

    public static IQuery FindOrdering(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: FindOrdering.hql | HqlQuery
```hql
from Shop.ShopOrderLine ol order by ol.ProductId asc, ol.Quantity desc
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are inferred: ShopOrderLines is given by the SQL; ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments and ShopProductLinks are assumed by pluralising the class names. All tables use the schema {{schema}}.",
    "Column names equal the property names, since the input shows no column mapping.",
    "ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink have a single integer key (the first property) with the identity generator; this is an assumption, since the input does not state how keys are generated.",
    "ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber) and ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId) are taken to have composite keys made of their leading properties, mapped with composite-id without a class attribute, so the entity is its own identifier type; those entities therefore override Equals and GetHashCode over their key properties.",
    "Nullable C# types map to nullable columns; non-nullable columns are not declared not-null, because the input does not state the nullability of the database columns.",
    "Types are given explicitly (int, string, decimal, boolean, DateTime); no precision or scale is set for decimal, so values are read as stored.",
    "Non-nullable reference properties are initialised with null! to avoid nullable warnings; this does not change the mapping.",
    "The Dapper SELECT * returned every column of the table; the NHibernate entity maps only the declared properties, and any extra column in the table is ignored.",
    "FindOrdering is translated to HQL (from Shop.ShopOrderLine with the same ORDER BY ProductId ASC, Quantity DESC), so no SqlQuery file is needed. The full entity name Shop.ShopOrderLine is used in HQL.",
    "The query class is named FindOrderingQueries, because a class cannot have a member with its own name.",
    "Rows that tie on ProductId and Quantity have no defined order in either SQL Server or NHibernate; no tie-breaker was added, so the order of such rows is not guaranteed to match the source.",
    "The hbm.xml root carries no assembly attribute, as required; the entity classes and the mapping are kept in one file each (Shop.cs and Shop.hbm.xml)."
  ]
}
```