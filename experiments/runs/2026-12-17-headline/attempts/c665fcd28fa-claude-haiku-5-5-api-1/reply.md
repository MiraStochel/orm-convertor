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
  <class name="Shop.ShopCustomer" schema="{{schema}}" table="ShopCustomers">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" not-null="true" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopOrder" schema="{{schema}}" table="ShopOrders">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" schema="{{schema}}" table="ShopOrderLines">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" schema="{{schema}}" table="ShopOrderLineAllocations">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopProduct" schema="{{schema}}" table="ShopProducts">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" type="string" not-null="true" />
    <property name="Sku" column="Sku" type="string" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" schema="{{schema}}" table="ShopDepartments">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" schema="{{schema}}" table="ShopProductLinks">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="identity" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="int" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindOrderingByAnUnprojectedKeyUnderASlice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderingByAnUnprojectedKeyUnderASliceQueries
{
    public static IQuery FindOrderingByAnUnprojectedKeyUnderASlice(ISession session)
    {
        const string hql = "select p.ProductName, cast(count(ol.ProductId) as int) from ShopOrderLine ol, ShopProduct p where p.ProductId = ol.ProductId group by p.ProductId, p.ProductName order by count(ol.ProductId) desc, p.ProductId asc";
        return session.CreateQuery(hql).SetMaxResults(3);
    }
}
```

FILE: FindOrderingByAnUnprojectedKeyUnderASlice.hql | HqlQuery
```hql
select p.ProductName, cast(count(ol.ProductId) as int) from ShopOrderLine ol, ShopProduct p where p.ProductId = ol.ProductId group by p.ProductId, p.ProductName order by count(ol.ProductId) desc, p.ProductId asc
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the class names in plural: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks. The SQL input confirms ShopOrderLines and ShopProducts; the others are assumed.",
    "Column names equal the property names. The SQL input uses ProductId and ProductName, which match.",
    "Primary keys are assumed: CustomerId, ProductId, DepartmentId and LinkId are single identity columns. ShopOrder uses (CompanyId, OrderId), ShopOrderLine uses (CompanyId, OrderId, LineNumber), and ShopOrderLineAllocation uses (CompanyId, OrderId, LineNumber, AllocationId).",
    "Composite keys are mapped with composite-id mapped=\"true\" on the entity itself, so the composite-keyed entity classes override Equals and GetHashCode over their key properties. This is the only addition beyond the input's members.",
    "No navigation properties were added. The join between ShopOrderLine and ShopProduct is written as an HQL theta join on ProductId, which gives the same rows as the SQL INNER JOIN because ProductId is non-null.",
    "TOP (3) is translated as SetMaxResults(3) on the query returned by session.CreateQuery(hql). The ordering is ORDER BY count DESC, ProductId ASC, matching the SQL, and the ProductId tiebreak keeps the row order deterministic.",
    "ORDER BY Lines is written as ORDER BY count(ol.ProductId) because HQL orders by expression rather than by select alias. COUNT(*) equals COUNT(ProductId) here because ProductId is non-null.",
    "COUNT(*) returns int in SQL Server, but HQL count returns long. The select uses cast(... as int) so the Lines value stays int, assuming the HQL cast type name 'int' is recognised by NHibernate 5.7.0.",
    "The HQL is embedded as a constant in the C# query file and also written as the .hql file. The static class is named FindOrderingByAnUnprojectedKeyUnderASliceQueries because a member cannot share its enclosing type's name in C#.",
    "Entity names are unqualified in HQL through the default auto-import of hibernate-mapping.",
    "Decimal properties use NHibernate's default decimal mapping with no precision or scale. This does not affect the query, which does not read decimals.",
    "Non-nullable string and value properties are marked not-null=\"true\"; nullable C# properties (Notes, ParentDepartmentId) are not. Entity properties are virtual and initialised with null! for non-nullable strings.",
    "All entity classes from the input are translated and mapped in one file each (Shop.cs and Shop.hbm.xml), although only ShopOrderLine and ShopProduct are used by the query.",
    "The root element has no assembly attribute, and class names are fully qualified (Shop.ShopOrderLine and so on)."
  ]
}
```