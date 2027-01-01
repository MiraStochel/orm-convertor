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

public static class FindResultQuery
{
    private const string hql = @"select p.ProductName, count(*)
from ShopOrderLine ol, ShopProduct p
where p.ProductId = ol.ProductId
group by p.ProductId, p.ProductName
order by count(*) desc, p.ProductId asc";

    public static IQuery FindResult(ISession session)
    {
        return session.CreateQuery(hql).SetMaxResults(3);
    }
}
```

FILE: FindResult.hql | HqlQuery

```hql
select p.ProductName, count(*)
from ShopOrderLine ol, ShopProduct p
where p.ProductId = ol.ProductId
group by p.ProductId, p.ProductName
order by count(*) desc, p.ProductId asc
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only ShopOrderLines and ShopProducts are known as table names (from the SQL). The other tables are assumed to be the class name pluralised: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks.",
    "Column names equal the property names, since the input has no mapping or column attributes.",
    "Primary keys are assumed: ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId); the other entities have a single key named after their id property. Single keys use the assigned generator.",
    "Composite keys use composite-id with mapped=\"true\", so each entity is its own identifier. The entities do not override Equals/GetHashCode, which the mapping would prefer for identity, but the FindResult query reads only scalar fields and does not depend on it.",
    "Property types are not written in the mapping and are inferred by NHibernate from the C# property types. Nullability is expressed only through the nullable reference and value types; no not-null constraints are declared.",
    "Non-nullable reference properties are initialised with null! to avoid nullable warnings; this does not change the mapping.",
    "The SQL is translated to HQL with an implicit (theta) join between ShopOrderLine and ShopProduct, which gives the same inner join. The entities are auto-imported, so unqualified names are used.",
    "SQL TOP (3) is translated as SetMaxResults(3) in the C# method, because HQL has no TOP or LIMIT. The method still returns the IQuery from session.CreateQuery(hql), with the row limit applied. MsSql2012Dialect renders it as OFFSET/FETCH. The ordering is total because ProductId is unique within the GROUP BY.",
    "The HQL text is also stored as a private constant in the C# file, identical to FindResult.hql.",
    "COUNT(*) is returned by NHibernate as Int64 in the projection, while the source SQL returns int, so the Lines value type differs. The values are equal.",
    "The class holding the query method is named FindResultQuery, because the method itself is named FindResult.",
    "The mapping file is a single Shop.hbm.xml with no assembly attribute. Class names are written as Shop.<ClassName>, which resolves in the caller's assembly.",
    "No native SQL query is written, so no SqlQuery file is included."
  ]
}
```