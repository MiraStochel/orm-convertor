FILE: Shop.cs | CSharpEntity
```csharp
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" />
    <property name="PlacedAt" column="PlacedAt" />
    <property name="IsCancelled" column="IsCancelled" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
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
    <composite-id>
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
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" />
    <property name="Sku" column="Sku" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="IsDiscontinued" column="IsDiscontinued" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="identity" />
    </id>
    <property name="FromProductId" column="FromProductId" />
    <property name="ToProductId" column="ToProductId" />
  </class>

</hibernate-mapping>
```

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    private const string hql = """
        select ol
        from ShopOrderLine ol
        where exists (
            select a.AllocationId
            from ShopOrderLineAllocation a, ShopOrder o
            where a.CompanyId = o.CompanyId
              and a.OrderId = o.OrderId
              and a.CompanyId = ol.CompanyId
              and a.OrderId = ol.OrderId
              and a.LineNumber = ol.LineNumber
              and o.CustomerId > 1
        )
        """;

    public static IQuery FindResult(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```
select ol
from ShopOrderLine ol
where exists (
    select a.AllocationId
    from ShopOrderLineAllocation a, ShopOrder o
    where a.CompanyId = o.CompanyId
      and a.OrderId = o.OrderId
      and a.CompanyId = ol.CompanyId
      and a.OrderId = ol.OrderId
      and a.LineNumber = ol.LineNumber
      and o.CustomerId > 1
)
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are public and non-sealed with parameterless constructors, as NHibernate proxies require; mapped properties are public virtual. Non-nullable string properties are initialised with null! to avoid nullable warnings; this changes nothing at run time.",
    "Classes with composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) use composite-id without mapped=\"true\", i.e. the entity is its own identifier. Equals and GetHashCode are overridden on those classes over their key properties, so identity does not depend on reference equality.",
    "Single int keys (ShopCustomer, ShopProduct, ShopDepartment, ShopProductLink) use the identity generator, following the EF Core convention for integer keys. The tables are assumed to have IDENTITY columns; this matters only for inserts, not for the FindResult query.",
    "Every table is mapped with schema=\"{{schema}}\" on its class element and with the table name given in the input. All column names equal the property names, which are not reserved words in T-SQL.",
    "No not-null, length, precision or scale attributes are written. Property types use NHibernate defaults: int, bool, DateTime, decimal (NHibernate default decimal precision/scale), string, and int? for ParentDepartmentId. The actual column types are not known, and the defaults only affect reads and writes, not the rows returned by the query.",
    "The root element has no assembly attribute, as required; class names are written as full names (Shop.ShopOrderLine and so on).",
    "The FindResult query is written in HQL, as a theta-style subquery with exists. It reproduces the EF query: an order line is returned once for each line where a matching allocation joins to an order with CustomerId > 1 on the same CompanyId and OrderId. The HQL uses unqualified entity names, which rely on the default auto-import setting.",
    "The HQL text appears both as the constant hql inside FindResult.cs and as the file FindResult.hql, so that the C# file compiles on its own. The two copies are identical.",
    "The query class is named FindResultQuery, and its method is FindResult(ISession session) returning IQuery, with no parameters because the source query has none.",
    "Session-level behaviour of the caller (flush mode Auto, no default_schema, no naming strategy) was taken as given. Lazy loading is the NHibernate default, and the FindResult query loads the entities without a fetch join, so no proxies are needed for the fields it reads.",
    "The entity classes in Shop.cs use one file for all seven classes, and the mapping document is one file for all seven classes."
  ]
}
```