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
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" />
    <property name="Notes" column="Notes" type="String" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" />
    <property name="Description" column="Description" type="String" />
    <property name="Quantity" column="Quantity" type="Int32" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
      <key-property name="AllocationId" column="AllocationId" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="Int32" />
    <property name="Notes" column="Notes" type="String" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" />
    <property name="Sku" column="Sku" type="String" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="Int32" />
    <property name="Name" column="Name" type="String" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="Int32" />
    <property name="ToProductId" column="ToProductId" type="Int32" />
  </class>

</hibernate-mapping>
```

FILE: FindScalarSubquery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindScalarSubqueryQuery
{
    public static IQuery FindScalarSubquery(ISession session)
    {
        const string hql = "from ShopOrderLine ol where ol.UnitPrice > (select avg(p.UnitPrice) from ShopProduct p where p.UnitPrice > 1)";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindScalarSubquery.hql | HqlQuery
```hql
from ShopOrderLine ol where ol.UnitPrice > (select avg(p.UnitPrice) from ShopProduct p where p.UnitPrice > 1)
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the class names pluralized, as the SQL implies: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks; all in schema {{schema}}.",
    "Primary keys: ShopCustomer.CustomerId, ShopProduct.ProductId, ShopDepartment.DepartmentId, ShopProductLink.LinkId (assigned, single column); ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). The input declares no keys, so these are inferred from the shape of the data.",
    "Composite keys are mapped with composite-id mapped=\"true\" onto the entity's own properties, so the entity classes override Equals and GetHashCode over their key properties. This adds methods to the entity classes; no attributes are added.",
    "Column names equal property names. The input has no associations, so no many-to-one or collection mappings were added; foreign-key-like columns (CustomerId, ProductId) stay scalar properties.",
    "Property types are given explicitly in the mapping (Int32, String, DateTime, Boolean, Decimal); the decimal column precision and scale are whatever the database column has, since reads do not depend on the mapped precision.",
    "Nullable properties (Notes, Notes of allocations, ParentDepartmentId, and string? fields) are mapped without not-null, so NULL columns are read as null.",
    "FindScalarSubquery is translated to HQL rather than native SQL, so no SqlQuery file is produced. The HQL subquery is equivalent to the SQL: AVG over an empty set yields NULL in both, so the outer comparison selects no rows in both.",
    "The static class is named FindScalarSubqueryQuery because a class and a method cannot share the name FindScalarSubquery in C#; the method keeps the name FindScalarSubquery as required.",
    "The entity name in HQL is the short class name ShopOrderLine and ShopProduct; this works through NHibernate's default auto-import of the unique class names.",
    "The HQL text is also embedded as a constant in the C# query file so that the query file compiles on its own; the .hql file carries the same text.",
    "The mapping document carries no assembly attribute, as required; the namespace attribute is Shop so that the class names in the mapping are short.",
    "The entity file is a single Shop.cs with all classes in the file-scoped namespace Shop; the mapping is a single Shop.hbm.xml."
  ]
}
```