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
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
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
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" />
    <property name="Sku" column="Sku" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="IsDiscontinued" column="IsDiscontinued" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="assigned" />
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
    private const string Hql = """
        select p.ProductName, cast(count(*) as integer)
        from ShopOrderLine ol, ShopProduct p
        where p.ProductId = ol.ProductId
        group by p.ProductId, p.ProductName
        order by count(*) desc, p.ProductId asc
        """;

    public static IQuery FindOrderingByAnUnprojectedKeyUnderASlice(ISession session)
    {
        return session.CreateQuery(Hql).SetMaxResults(3);
    }
}
```

FILE: FindOrderingByAnUnprojectedKeyUnderASlice.hql | HqlQuery
```
select p.ProductName, cast(count(*) as integer)
from ShopOrderLine ol, ShopProduct p
where p.ProductId = ol.ProductId
group by p.ProductId, p.ProductName
order by count(*) desc, p.ProductId asc
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query is written in HQL, not as native SQL, so no SqlQuery file is produced. The HQL uses an implicit theta join (from ShopOrderLine ol, ShopProduct p where p.ProductId = ol.ProductId), which is equivalent to the source INNER JOIN.",
    "TOP (3) is translated with SetMaxResults(3) on the query; with a MsSql2012Dialect or later and an ORDER BY, NHibernate emits OFFSET 0 ROWS FETCH NEXT 3 ROWS ONLY, which gives the same rows. The caller's configuration is assumed to use such a dialect.",
    "COUNT(*) is returned as int by Dapper; the HQL wraps count(*) in cast(... as integer) so that the value is an Int32 and matches the source type. The name 'integer' is assumed to be a recognized HQL cast type in NHibernate 5.7.0.",
    "The HQL has no aliases in the select clause; the columns are returned in the order ProductName, Lines as object[] rows, as the projection contract requires.",
    "The table names are taken from the SQL where it names them: ShopOrderLines and ShopProducts. The other table names (ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks) are assumed to follow the same plural pattern; they are not used by the query.",
    "Column names are assumed to equal the property names, since the input gives no column mapping.",
    "The composite keys are assumed from the presence of CompanyId and OrderId (and LineNumber, AllocationId) in the classes: ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber), ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink use single keys.",
    "Composite keys are mapped with composite-id mapped=\"true\" on the entity itself. Equals and GetHashCode are overridden on the three composite-key entity classes, which the mapped composite identifier needs; this is an addition beyond the bare property list of the input.",
    "All identifiers use the 'assigned' generator, so the translation performs no inserts and makes no assumption about identity columns.",
    "String properties that are non-nullable in the input are declared with '= null!' to avoid nullable warnings under NRT; the nullable ones (Notes, ParentDepartmentId) keep their nullability. ParentDepartmentId is a nullable int, which NHibernate maps as Nullable<Int32> from the property type.",
    "No assembly attribute is written in the mapping root; the namespace attribute 'Shop' is used so class names can be short.",
    "The query class is named FindOrderingByAnUnprojectedKeyUnderASliceQueries, because a class cannot share its name with a member of the same name (the method FindOrderingByAnUnprojectedKeyUnderASlice).",
    "The HQL text is embedded as a constant in the query class and also written as a separate .hql file with the same content.",
    "The schema {{schema}} is written on every class mapping as the schema attribute."
  ]
}
```