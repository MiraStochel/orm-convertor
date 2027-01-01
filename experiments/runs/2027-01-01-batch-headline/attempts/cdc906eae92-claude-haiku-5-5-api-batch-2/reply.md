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

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQueries
{
    public static IQuery FindResult(ISession session, IList<int> ids)
    {
        const string hql = """
            select o.CompanyId, o.OrderId, cast(count(ol.LineNumber) as integer)
            from ShopOrder o, ShopOrderLine ol
            where ol.CompanyId = o.CompanyId
              and ol.OrderId = o.OrderId
              and ol.ProductId in (:ids)
            group by o.CompanyId, o.OrderId
            """;

        return session.CreateQuery(hql).SetParameterList("ids", ids);
    }
}
```

FILE: FindResult.hql | HqlQuery
```
select o.CompanyId, o.OrderId, cast(count(ol.LineNumber) as integer)
from ShopOrder o, ShopOrderLine ol
where ol.CompanyId = o.CompanyId
  and ol.OrderId = o.OrderId
  and ol.ProductId in (:ids)
group by o.CompanyId, o.OrderId
```

REPORT:
```json
{
  "model": "Claude (Anthropic), version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names of the entities other than ShopOrders and ShopOrderLines (which come from FindResult.sql) were not given; they are assumed to be ShopCustomers, ShopOrderLineAllocations, ShopProducts, ShopDepartments and ShopProductLinks.",
    "Column names are assumed to equal the property names; the CompanyId, OrderId and ProductId columns of ShopOrders and ShopOrderLines are confirmed by the SQL.",
    "Composite keys are assumed: (CompanyId, OrderId) for ShopOrder, (CompanyId, OrderId, LineNumber) for ShopOrderLine and (CompanyId, OrderId, LineNumber, AllocationId) for ShopOrderLineAllocation; single keys are the first property of the other classes.",
    "Composite identifiers use mapped=\"true\", so the entity class is its own identifier; no Equals/GetHashCode overrides were added.",
    "Generators are set to assigned because the translation only reads; the source generation strategy is unknown.",
    "Nullability of columns is taken from the nullable annotations of the input; no column lengths or precisions were given, so NHibernate defaults apply (decimal properties use NHibernate's default mapping).",
    "Self-reference ParentDepartmentId is mapped as a plain property, as the input declares it, not as a many-to-one association.",
    "FindResult is translated to HQL, not native SQL, so no SqlQuery file is given. The CTE is replaced by a grouped join on ShopOrder and ShopOrderLine, with the same inner-join semantics; this equals the source only if (CompanyId, OrderId) is unique in ShopOrders.",
    "COUNT(*) returns int in SQL and long in HQL, so the count is cast to integer to match the source's row type.",
    "The query class is named FindResultQueries because a member cannot carry the name of its enclosing class; the method keeps the query name FindResult.",
    "The ids list is passed through SetParameterList. If an empty list is passed, NHibernate's expansion of an empty IN list may differ from Dapper's; the translation does not handle this case.",
    "All mappings are in one file, Shop.hbm.xml, with namespace Shop and no assembly attribute; each class carries its own schema attribute set to {{schema}}."
  ]
}
```