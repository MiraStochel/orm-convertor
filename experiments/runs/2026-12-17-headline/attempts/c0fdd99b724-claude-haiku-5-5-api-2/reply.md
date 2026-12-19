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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">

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

FILE: FindCorrelatedExistsWithAJoin.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCorrelatedExistsWithAJoinQuery
{
    private const string hql = "from ShopOrderLine ol where exists (select a.AllocationId from ShopOrderLineAllocation a, ShopOrder o where a.CompanyId = o.CompanyId and a.OrderId = o.OrderId and a.CompanyId = ol.CompanyId and a.OrderId = ol.OrderId and a.LineNumber = ol.LineNumber and o.CustomerId > 1)";

    public static IQuery FindCorrelatedExistsWithAJoin(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCorrelatedExistsWithAJoin.hql | HqlQuery
```hql
from ShopOrderLine ol where exists (select a.AllocationId from ShopOrderLineAllocation a, ShopOrder o where a.CompanyId = o.CompanyId and a.OrderId = o.OrderId and a.CompanyId = ol.CompanyId and a.OrderId = ol.OrderId and a.LineNumber = ol.LineNumber and o.CustomerId > 1)
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written as the schema of every table in the mapping file.",
    "Entity classes are kept in one file (Shop.cs) in namespace Shop; the mapping is one file (Shop.hbm.xml) with one class element per entity, named with the full class name Shop.<Class>.",
    "The root mapping element has no assembly attribute, as required.",
    "Single-column keys (ShopCustomer, ShopProduct, ShopDepartment, ShopProductLink) use the identity generator, assuming the database columns are identity columns; this affects only inserts, not reads.",
    "Tables with composite primary keys (ShopOrders, ShopOrderLines, ShopOrderLineAllocations) use composite-id with mapped=\"true\", so the entity properties themselves form the identifier; no separate key class is needed.",
    "Column names equal property names, since the input declares no column names; table names come from the Table attributes.",
    "Column types for decimal, string and DateTime use NHibernate's default mappings (decimal, string, DateTime); no precision or scale is given because the database column definitions are not known. Reads return the stored values.",
    "Nullable reference types: non-nullable string properties are initialised with null! to avoid compiler warnings; nullable ones are declared string?. The nullable int ParentDepartmentId is mapped as type int and maps null correctly to int?.",
    "The query is rewritten as HQL. Its semantics are equivalent to the source: a line is returned when some allocation has the same CompanyId, OrderId and LineNumber and some order with the same CompanyId and OrderId has CustomerId greater than 1. Since (CompanyId, OrderId) is the key of ShopOrders, the join yields at most one order per allocation.",
    "The HQL text is written in the .hql file and, identically, as a private const in the C# query file, so that session.CreateQuery(hql) has a value to receive; the method body contains no other HQL.",
    "The HQL uses the short entity names (ShopOrderLine, ShopOrderLineAllocation, ShopOrder), which work because auto-import defaults to true.",
    "The query has no parameters, so the method takes only the session.",
    "The query returns whole ShopOrderLine entities, as the source does."
  ]
}
```