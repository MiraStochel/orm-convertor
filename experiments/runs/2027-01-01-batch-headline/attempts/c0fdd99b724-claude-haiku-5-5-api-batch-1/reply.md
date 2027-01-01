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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true" default-access="property" default-lazy="true">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" not-null="true" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" />
    <property name="Description" column="Description" type="string" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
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
    <property name="ProductName" column="ProductName" type="string" not-null="true" />
    <property name="Sku" column="Sku" type="string" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" not-null="true" />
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
        const string hql = """
            from ShopOrderLine ol
            where exists (
                select a.AllocationId
                from ShopOrderLineAllocation a, ShopOrder o
                where a.CompanyId = o.CompanyId
                  and a.OrderId = o.OrderId
                  and a.CompanyId = ol.CompanyId
                  and a.OrderId = ol.OrderId
                  and a.LineNumber = ol.LineNumber
                  and o.CustomerId > 1)
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```
from ShopOrderLine ol
where exists (
    select a.AllocationId
    from ShopOrderLineAllocation a, ShopOrder o
    where a.CompanyId = o.CompanyId
      and a.OrderId = o.OrderId
      and a.CompanyId = ol.CompanyId
      and a.OrderId = ol.OrderId
      and a.LineNumber = ol.LineNumber
      and o.CustomerId > 1)
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input's Shop.cs has nullable reference types enabled (it uses string?), so non-nullable string properties are declared with '= null!' to avoid nullable warnings; this does not change the mapping.",
    "Entity classes carry no attributes; all mapping lives in Shop.hbm.xml, whose root has no assembly attribute. Class names are namespace-qualified (Shop.ShopOrderLine, etc.).",
    "Single-column keys (ShopCustomer, ShopProduct, ShopDepartment, ShopProductLink) use the 'identity' generator, matching the EF Key/identity convention; the caller performs no inserts in the queries, so the generator does not affect results.",
    "Composite keys use <composite-id> without a class attribute and with key-property children, so the entity class itself acts as the identifier type; the non-key properties are mapped with <property>. This keeps identifier equality value-based through NHibernate's component type.",
    "Column names equal property names, as in the EF input (no Column attributes were given).",
    "Types: int/bool/decimal/string map to NHibernate's int/boolean/decimal/string; DateTime maps to NHibernate's DateTime type (SQL Server datetime). Decimal precision and scale are left to NHibernate defaults; reads return the stored values regardless.",
    "Not-null is declared only for non-nullable reference-type properties (Name, Description, ProductName, Sku, Name of department); nullable properties are not constrained. Nullable int ParentDepartmentId is mapped with type int, which NHibernate reads as null for DBNull.",
    "The EF query is translated as an EXISTS over ShopOrderLineAllocations joined to ShopOrders on (CompanyId, OrderId), correlated to the line on CompanyId, OrderId and LineNumber, with o.CustomerId > 1. Because the join is on the ShopOrders primary key, each allocation matches at most one order, and EXISTS produces no duplicate lines, matching the EF Any() result.",
    "The query is written in HQL, not LINQ. Entity names in HQL are the short class names, relying on the default auto-import=\"true\".",
    "The static class is named FindResultQuery because a class cannot contain a member with its own name; the method is FindResult(ISession session), as specified.",
    "The HQL is embedded as a raw string literal inside the method so that the C# file is self-contained; the FindResult.hql file carries the same text.",
    "Table and schema names are written with {{schema}} as required; no tables are created, altered or dropped."
  ]
}
```