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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId">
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
    <id name="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" />
    <property name="Sku" />
    <property name="UnitPrice" />
    <property name="IsDiscontinued" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" />
    <property name="Name" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" />
    <property name="ToProductId" />
  </class>
</hibernate-mapping>
```

FILE: FindJoinOverTwoColumns.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindJoinOverTwoColumnsQuery
{
    private const string Hql = """
        select ol.Description, o.CustomerId
        from ShopOrderLine ol
        join ShopOrder o on o.CompanyId = ol.CompanyId and o.OrderId = ol.OrderId
        where o.CustomerId > 0
        """;

    public static IQuery FindJoinOverTwoColumns(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindJoinOverTwoColumns.hql | HqlQuery
```hql
select ol.Description, o.CustomerId
from ShopOrderLine ol
join ShopOrder o on o.CompanyId = ol.CompanyId and o.OrderId = ol.OrderId
where o.CustomerId > 0
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names: ShopOrders and ShopOrderLines are taken from the SQL text; the other tables are assumed to be ShopCustomers, ShopOrderLineAllocations, ShopProducts, ShopDepartments and ShopProductLinks (class name pluralized, following the SQL's convention).",
    "Column names equal the property names; the input gives no column mapping.",
    "Primary keys are assumed: ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId); ShopCustomer (CustomerId); ShopProduct (ProductId); ShopDepartment (DepartmentId); ShopProductLink (LinkId). Single-column keys use the 'assigned' generator so no database-generated values are expected.",
    "Composite identifiers are mapped with composite-id mapped=\"true\", so the identifier properties live on the entity classes themselves and no separate identifier class is needed.",
    "No relationships (many-to-one, one-to-many) are mapped; CustomerId, ProductId and similar foreign-key-like columns stay plain properties, because the input defines no associations.",
    "The query is written as HQL with an ad-hoc entity join (join ... on ...), which NHibernate 5.7 supports; the inner join and the WHERE clause reproduce the SQL's INNER JOIN and WHERE exactly. The select returns object[] rows with Description first and CustomerId second.",
    "The HQL text is embedded as a constant in the C# file and is identical to the .hql file.",
    "The query class is named FindJoinOverTwoColumnsQuery because a C# method cannot share the name of its enclosing class; the method is FindJoinOverTwoColumns as required.",
    "Entity names in HQL are the unqualified class names, relying on the default auto-import=true.",
    "Mapped string properties that are non-nullable in the input are initialized with null! to satisfy nullable reference types; nullable string properties are declared with ?.",
    "Types of DateTime, bool, decimal, and int? are inferred by NHibernate from the property types; no explicit precision or length is set, which affects only DDL and writes, not the rows read.",
    "The root hibernate-mapping element carries no assembly attribute, as instructed; the caller's build supplies the assembly.",
    "The native SQL file is translated to HQL, so no SqlQuery file is produced.",
    "The LINQ form was not used, because its method signature IQueryable<TEntity> does not fit a projection returning two fields."
  ]
}
```