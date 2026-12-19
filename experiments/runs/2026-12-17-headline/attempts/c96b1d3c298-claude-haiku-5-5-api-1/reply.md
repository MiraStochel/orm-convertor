FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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
    public virtual ISet<ShopOrderLine> OrderLines { get; set; } = new HashSet<ShopOrderLine>();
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
    <property name="Name" column="Name" not-null="true" length="100" />
    <property name="Notes" column="Notes" length="400" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" not-null="true" length="200" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" precision="18" scale="4" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" length="400" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" length="100" />
    <property name="Sku" column="Sku" not-null="true" length="32" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" precision="18" scale="4" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
    <set name="OrderLines" inverse="true" cascade="none" lazy="true">
      <key column="ProductId" not-null="true" />
      <one-to-many class="Shop.ShopOrderLine" />
    </set>
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" not-null="true" length="100" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" not-null="true" />
    <property name="ToProductId" column="ToProductId" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindOuterJoinWithAFilterInOn.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOuterJoinWithAFilterInOnQuery
{
    public static IQuery FindOuterJoinWithAFilterInOn(ISession session)
    {
        const string hql = """
            select p.ProductName, ol.Description
            from Shop.ShopProduct p
            left join p.OrderLines ol with ol.Quantity > 5
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindOuterJoinWithAFilterInOn.hql | HqlQuery
```hql
select p.ProductName, ol.Description
from Shop.ShopProduct p
left join p.OrderLines ol with ol.Quantity > 5
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not verified)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Dapper C# code was not supplied; only FindOuterJoinWithAFilterInOn.sql was. The query was translated from that SQL alone, and the translated method returns the same two-column projection (ProductName, Description).",
    "The SQL LEFT JOIN with the ON condition ol.ProductId = p.ProductId AND ol.Quantity > 5 is expressed as a mapped one-to-many collection ShopProduct.OrderLines (key column ProductId, inverse, cascade none) and the HQL 'left join ... with ol.Quantity > 5'. This collection was added to ShopProduct, which the input did not have.",
    "Foreign-key columns are mapped as plain properties (no many-to-one associations), so the entity properties keep their input names and types.",
    "Composite primary keys are mapped as mapped composite identifiers (composite-id mapped=\"true\") on the entity itself; Equals and GetHashCode were added to ShopOrder, ShopOrderLine and ShopOrderLineAllocation so that the identifier comparisons are value-based.",
    "The query class is named FindOuterJoinWithAFilterInOnQuery because a static class cannot have a member with the same name as itself (CS0542); the method keeps the name FindOuterJoinWithAFilterInOn.",
    "The HQL text is both embedded as a raw string literal in the C# file (passed to session.CreateQuery) and written to FindOuterJoinWithAFilterInOn.hql; both carry the same text.",
    "Entity names in HQL and in the mapping are fully qualified (Shop.ShopProduct, Shop.ShopOrderLine). The root element has no assembly attribute, as required.",
    "Non-nullable reference properties are initialized with null! to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId, Allocation Notes) are mapped as nullable.",
    "Id generators: identity for ShopCustomers.CustomerId, assigned for all other single-column keys (the input declares no generator and the tables have no identity on those keys).",
    "The VARCHAR column Sku is mapped with the default string type (Unicode); no query in the translation compares it.",
    "Schema placeholder {{schema}} is written in every table and schema attribute of the mapping, as the rules require.",
    "Result semantics: one row per product for each matching order line with Quantity > 5, and one row with a null Description for each product with no such line. Row order is not compared, as stated."
  ]
}
```