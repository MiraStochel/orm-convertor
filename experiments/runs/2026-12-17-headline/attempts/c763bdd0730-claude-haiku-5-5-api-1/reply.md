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
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="18" scale="4" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="int" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindCollectionParameterOverAnIntermediateResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCollectionParameterOverAnIntermediateResultQuery
{
    private const string hql = """
        select o.CompanyId, o.OrderId, cast(count(ol.LineNumber) as int)
        from ShopOrder o, ShopOrderLine ol
        where ol.CompanyId = o.CompanyId
          and ol.OrderId = o.OrderId
          and ol.ProductId in (:ids)
        group by o.CompanyId, o.OrderId
        """;

    public static IQuery FindCollectionParameterOverAnIntermediateResult(ISession session, IList<int> ids)
    {
        return session.CreateQuery(hql).SetParameterList("ids", ids);
    }
}
```

FILE: FindCollectionParameterOverAnIntermediateResult.hql | HqlQuery
```hql
select o.CompanyId, o.OrderId, cast(count(ol.LineNumber) as int)
from ShopOrder o, ShopOrderLine ol
where ol.CompanyId = o.CompanyId
  and ol.OrderId = o.OrderId
  and ol.ProductId in (:ids)
group by o.CompanyId, o.OrderId
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are all in one file Shop.cs; each class is public with virtual mapped properties and no attributes. The non-nullable string properties are initialised with null! to avoid nullable warnings; nullable columns use string? and int?.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation have composite keys and are mapped with composite-id mapped=\"true\", so each class overrides Equals and GetHashCode over its key properties. These overrides are the only members added beyond the input.",
    "Foreign-key columns (ShopOrders.CustomerId, ShopOrderLines.ProductId, ShopDepartments.ParentDepartmentId, ShopProductLinks.*) are mapped as plain properties, because the input entities have no navigation properties and their names must be kept.",
    "Table classes are mapped with their input names; the schema is written as {{schema}} in every class element. The hbm root element has no assembly attribute; class names are fully qualified (Shop.X).",
    "ShopProducts, ShopDepartments and ShopProductLinks use assigned identifiers, because their keys are not identity columns. ShopCustomers uses identity.",
    "Sku is VARCHAR(32), so it is mapped with type AnsiString to keep varchar; DateTime2(3) is mapped with type DateTime; DECIMAL(18,4) is mapped with precision 18 and scale 4; BIT is mapped with type boolean.",
    "The input SQL (CTE with COUNT grouped over lines whose ProductId is in @ids, joined back to ShopOrders) is translated to a single HQL query with an implicit join and group by. This returns the same rows: orders with at least one line whose product is in ids, with the count of those matching lines.",
    "The count is wrapped in cast(... as int) so that Lines is returned as a 32-bit integer, as SQL Server COUNT returns it, rather than NHibernate's default long.",
    "The ids parameter is typed as IList<int> and bound with SetParameterList, which renders the IN list.",
    "The HQL is written in the query file as a raw string constant, and an identical .hql file is provided. No native SQL is used, so no SqlQuery file is included. The query uses the HQL form rather than LINQ, so no CSharpLinqQuery file is included.",
    "The query class is named FindCollectionParameterOverAnIntermediateResultQuery because a C# class cannot share its name with its method; the file is named after the query.",
    "The unused tables (ShopProductLinks, ShopDepartments, etc.) are mapped as entities even though no query uses them, since the input defines them."
  ]
}
```