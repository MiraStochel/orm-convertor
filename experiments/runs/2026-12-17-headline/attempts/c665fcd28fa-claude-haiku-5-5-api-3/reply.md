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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" />
    <property name="PlacedAt" column="PlacedAt" />
    <property name="IsCancelled" column="IsCancelled" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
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

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" />
    <property name="Sku" column="Sku" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="IsDiscontinued" column="IsDiscontinued" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="identity" />
    </id>
    <property name="FromProductId" column="FromProductId" />
    <property name="ToProductId" column="ToProductId" />
  </class>

</hibernate-mapping>
```

FILE: FindOrderingByAnUnprojectedKeyUnderASlice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderingByAnUnprojectedKeyUnderASliceQueries
{
    private const string Hql =
        "select p.ProductName, cast(count(*) as int) " +
        "from ShopOrderLine as ol, ShopProduct as p " +
        "where p.ProductId = ol.ProductId " +
        "group by p.ProductId, p.ProductName " +
        "order by count(*) desc, p.ProductId asc";

    public static IQuery FindOrderingByAnUnprojectedKeyUnderASlice(ISession session)
    {
        return session.CreateQuery(Hql).SetMaxResults(3);
    }
}
```

FILE: FindOrderingByAnUnprojectedKeyUnderASlice.hql | HqlQuery
```text
select p.ProductName, cast(count(*) as int)
from ShopOrderLine as ol, ShopProduct as p
where p.ProductId = ol.ProductId
group by p.ProductId, p.ProductName
order by count(*) desc, p.ProductId asc
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the entity class names in plural: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks; the two tables used by the source SQL (ShopOrderLines, ShopProducts) are confirmed by that SQL.",
    "Column names equal the property names; no column type, length or nullability is stated in the input, so none is written beyond what NHibernate infers from the C# types.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation have composite keys made of their CompanyId/OrderId/LineNumber/AllocationId properties; the composite-id uses mapped=\"true\", so the entity itself is the identifier and no key class or Equals/GetHashCode override was added, since the entity classes must stay free of extra members.",
    "Single-column keys (CustomerId, ProductId, DepartmentId, LinkId) use the identity generator; the database generation is not stated in the input.",
    "The root element carries namespace=\"Shop\" and no assembly attribute; the classes are referenced by their short names.",
    "The query is written in HQL with an implicit (theta) join between ShopOrderLine and ShopProduct on ProductId, so no many-to-one property was added to the entity classes.",
    "HQL has no TOP, so the limit of 3 is applied with SetMaxResults(3) inside the method; NHibernate's SQL Server 2012+ dialect renders it as OFFSET 0 ROWS FETCH NEXT 3 ROWS ONLY after the ORDER BY, which is the same row set as TOP (3).",
    "COUNT(*) is returned as int in the source; HQL count returns a 64-bit integer, so it is wrapped in cast(... as int) to match the source value type.",
    "The result alias Lines is not carried into HQL; rows are read by position (ProductName, then the count), as the query contract requires.",
    "The C# query file holds the HQL as a constant equal to the .hql file text; the .hql file is supplied as the form requires.",
    "The order by uses count(*) desc and p.ProductId asc exactly as in the source, so ties are resolved the same way.",
    "The source uses nothing from NHibernate.Linq, so no LINQ form was written; the class holding the method is named FindOrderingByAnUnprojectedKeyUnderASliceQueries.",
    "No decimal precision/scale and no not-null constraints were written in the mapping; they affect writes only, not the read results.",
    "No tool, search, file access, or external source was used; no outside context was supplied by the interface."
  ]
}
```