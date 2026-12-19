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
    <id name="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" />
    <property name="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" />
      <key-property name="OrderId" />
    </composite-id>
    <property name="CustomerId" />
    <property name="PlacedAt" />
    <property name="IsCancelled" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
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

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" />
      <key-property name="OrderId" />
      <key-property name="LineNumber" />
      <key-property name="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" />
    <property name="Notes" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" />
    <property name="Sku" />
    <property name="UnitPrice" />
    <property name="IsDiscontinued" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" />
    <property name="Name" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" />
    <property name="ToProductId" />
  </class>
</hibernate-mapping>
```

FILE: FindInOverASetOperation.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInOverASetOperationQueries
{
    public static IQuery FindInOverASetOperation(ISession session)
    {
        const string hql = """
            select p.ProductName, p.UnitPrice
            from ShopProduct p
            where p.ProductId in (select ol.ProductId from ShopOrderLine ol where ol.Quantity > 5)
               or p.ProductId in (select l.ToProductId from ShopProductLink l where l.FromProductId = 4)
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInOverASetOperation.hql | HqlQuery
```
select p.ProductName, p.UnitPrice
from ShopProduct p
where p.ProductId in (select ol.ProductId from ShopOrderLine ol where ol.Quantity > 5)
   or p.ProductId in (select l.ToProductId from ShopProductLink l where l.FromProductId = 4)
```

REPORT:
```json
{
  "model": "Claude, an Anthropic model (exact version not confirmed by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the SQL file of the query was supplied, not the Dapper code that calls it; the query is therefore translated from the SQL text alone and returns the two fields ProductName and UnitPrice as object[] rows.",
    "The SQL UNION inside the IN predicate is not expressible in HQL, so it is rewritten as two IN subqueries joined by OR. This selects the same set of products: IN ignores duplicates, and ProductId, ToProductId and Quantity are non-nullable int columns, so no NULL semantics change.",
    "The literal values 5 and 4 of the source are kept as literals in the HQL.",
    "Table names of the entities not used by the query (ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments) are guessed from the entity names; the input gives no table names for them. Column names are assumed to equal property names, and the three tables used by the query (ShopProducts, ShopOrderLines, ShopProductLinks) follow the SQL text.",
    "Entities with a composite key (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) are mapped with composite-id mapped=\"true\", so the entity class is its own identifier; Equals and GetHashCode are overridden on those classes to base equality on the key properties.",
    "Identifiers use the assigned generator, since the translation only reads data.",
    "The reference-type properties that are not nullable in the input are initialised with null! to avoid nullable warnings; nullable ones are declared string? or int?.",
    "No many-to-one or other associations are mapped; ProductId and the other foreign-key-like columns stay scalar properties, as in the input.",
    "The query class is named FindInOverASetOperationQueries because a static class cannot share its name with its method; the method keeps the name FindInOverASetOperation.",
    "The HQL text is written both as a constant inside the C# method and as the separate .hql file, with identical content.",
    "HQL uses the short entity names (auto-import is on by default in NHibernate), and the mapping class names are the full names Shop.X without an assembly attribute, as the task requires.",
    "No native SQL query file is produced, because the query is expressed in HQL."
  ]
}
```