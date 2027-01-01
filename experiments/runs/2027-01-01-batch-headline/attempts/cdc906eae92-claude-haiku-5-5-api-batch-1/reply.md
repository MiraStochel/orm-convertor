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
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" />
    <property name="PlacedAt" column="PlacedAt" />
    <property name="IsCancelled" column="IsCancelled" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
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

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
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
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" />
    <property name="Sku" column="Sku" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="IsDiscontinued" column="IsDiscontinued" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="assigned" />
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

public static class FindResultQueries
{
    private const string hql = """
select o.CompanyId, o.OrderId, cast(count(ol.LineNumber) as int)
from ShopOrder o, ShopOrderLine ol
where ol.CompanyId = o.CompanyId
  and ol.OrderId = o.OrderId
  and ol.ProductId in (:ids)
group by o.CompanyId, o.OrderId
""";

    public static IQuery FindResult(ISession session, IList<int> ids)
    {
        return session.CreateQuery(hql).SetParameterList("ids", ids);
    }
}
```

FILE: FindResult.hql | HqlQuery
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
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the plural of the class names (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks), inferred from the SQL, which uses ShopOrders and ShopOrderLines.",
    "Column names equal the property names; the input gives no explicit mapping.",
    "Primary keys: ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId); ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink use their single id property. The key is assumed to be unique, so the group-by query returns the same rows as the source join.",
    "Composite keys use composite-id mapped=\"true\", so the entity class itself serves as the identifier class; no separate key class is added.",
    "Generator is 'assigned' for all entities, since the caller never inserts; reads are unaffected.",
    "No relations are mapped; foreign-key-like columns (for example ShopOrder.CustomerId) are plain properties.",
    "Nullability follows the C# types: string? and int? properties are nullable columns; other columns are left without not-null, which does not affect reads.",
    "decimal properties use NHibernate's default decimal mapping; no precision or scale is set, which does not affect reads of existing decimal columns.",
    "The source COUNT(*) returns int, so the HQL casts count(ol.LineNumber) to int to match the type of Lines. LineNumber is part of the key and never null, so it counts the same rows as count(*).",
    "The method is named FindResult and the static class FindResultQueries, because C# does not allow a member to have the name of its enclosing type.",
    "The ids parameter is IList<int>, bound with SetParameterList.",
    "An empty ids list is not handled: NHibernate's expansion of an empty 'in' list is not guaranteed to produce a valid query on SQL Server, whereas the Dapper source returns no rows. The caller should not pass an empty list.",
    "The query is written in HQL, not LINQ or native SQL, so no SqlQuery file is produced.",
    "Entity names in HQL use the unqualified class names, relying on the default auto-import of NHibernate."
  ]
}
```