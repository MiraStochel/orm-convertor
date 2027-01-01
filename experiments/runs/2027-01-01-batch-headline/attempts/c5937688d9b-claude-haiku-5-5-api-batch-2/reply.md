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
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" />
    <property name="IsCancelled" column="IsCancelled" type="bool" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" />
    <property name="Description" column="Description" type="string" />
    <property name="Quantity" column="Quantity" type="int" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" type="string" />
    <property name="Sku" column="Sku" type="string" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="bool" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="identity" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" />
    <property name="ToProductId" column="ToProductId" type="int" />
  </class>
</hibernate-mapping>
```

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session)
    {
        const string hql = "select ol.ProductId, avg(cast(ol.Quantity as double)) from ShopOrderLine ol group by ol.ProductId";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select ol.ProductId, avg(cast(ol.Quantity as double)) from ShopOrderLine ol group by ol.ProductId
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not confirmed by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the class names with an 's' appended (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks), as the input SQL implies for ShopOrderLines. Column names equal the property names. All tables are in schema {{schema}}.",
    "Primary keys are not given in the input. Assumed: ShopCustomer.CustomerId, ShopProduct.ProductId, ShopDepartment.DepartmentId, ShopProductLink.LinkId as single keys; ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId) as composite keys.",
    "Composite keys use <composite-id mapped=\"true\"> with the entity as its own identifier. Because of this, the three entities with composite keys override Equals and GetHashCode over their key properties, as NHibernate requires for this mapping style. This is a deviation from the 'no extra members' reading of the entity rule.",
    "Single-column keys use the identity generator and composite keys have no generator; the generator has no effect on the read-only queries in this translation.",
    "Foreign-key-like columns (ShopOrder.CustomerId, ShopDepartment.ParentDepartmentId, ShopProductLink.FromProductId/ToProductId, ShopOrderLine.ProductId) are mapped as plain scalar properties, because the input declares no associations and the source queries do not need them.",
    "Nullability: properties declared as string? or int? are nullable; non-nullable reference properties use '= null!' to satisfy nullable reference types. Column NOT NULL constraints are not mirrored, since they only affect writes.",
    "FindResult.sql is translated as HQL, not as native SQL, so no SqlQuery file is produced. The HQL 'select ol.ProductId, avg(cast(ol.Quantity as double)) ... group by ol.ProductId' is assumed to give the same rows as the SQL: AVG over a FLOAT cast yields a double in both, and grouping is by ProductId with no filter.",
    "The HQL text appears once as a const string in the C# file and once in FindResult.hql, with identical content.",
    "Entity names in HQL use the unqualified class name, relying on the default auto-import=true of the mapping.",
    "The 'DateTime' property maps to the DateTime type; the column type (datetime or datetime2) is assumed to be compatible for reading.",
    "The decimal properties use NHibernate's default decimal mapping; the value read from the database is not changed by this choice.",
    "The entity file is named Shop.cs and holds all entity classes; the mapping is a single Shop.hbm.xml for all of them, with class names fully qualified and no assembly attribute on the root."
  ]
}
```