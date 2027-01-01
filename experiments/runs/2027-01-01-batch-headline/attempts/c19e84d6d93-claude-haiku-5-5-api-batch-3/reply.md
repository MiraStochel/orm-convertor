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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true" default-lazy="true">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" />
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
    <property name="Description" column="Description" not-null="true" />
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
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" />
    <property name="Sku" column="Sku" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="IsDiscontinued" column="IsDiscontinued" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" not-null="true" />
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
    public static IQuery FindResult(ISession session)
    {
        const string hql = "select ol.Description, o.CustomerId from ShopOrderLine ol, ShopOrder o where ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId and o.CustomerId > 0";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select ol.Description, o.CustomerId from ShopOrderLine ol, ShopOrder o where ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId and o.CustomerId > 0
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the entity class names in plural form: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks; ShopOrderLines is given by the SQL text.",
    "Column names equal the property names; no column renaming was needed.",
    "Primary keys: ShopCustomer.CustomerId, ShopProduct.ProductId, ShopDepartment.DepartmentId, ShopProductLink.LinkId are single-column identity keys; ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber) and ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId) are composite keys, inferred from the join in FindResult.sql.",
    "Composite keys use composite-id mapped=\"true\", so each entity class is its own identifier; no Equals/GetHashCode overrides were added, since the queries only return projections.",
    "Generator 'identity' is assumed for single-column keys; the queries do not insert, so it has no effect on them.",
    "Non-nullable reference properties (string without ?) map to NOT NULL columns; string? and int? map to nullable columns. Value-type properties are mapped without not-null.",
    "Entity names are the full class names (Shop.ShopOrder, ...); the HQL uses the short names, relying on the default auto-import=true.",
    "FindResult.sql was translated to HQL (FindResult.hql) rather than kept as native SQL, so no SqlQuery file was written. The inner join with ON conditions became a theta join in the HQL from-clause with the same join conditions in the where clause, which is equivalent for inner joins.",
    "The HQL select clause has no aliases; the projection order (Description as Text, then CustomerId) defines the returned fields.",
    "Property types are left to NHibernate's reflection-based inference (int, string, decimal, DateTime, bool); no explicit type names were written.",
    "No associations (foreign keys, many-to-one, collections) are mapped because the input code does not navigate between entities.",
    "The virtual properties of non-nullable strings use the '= null!' initializer to avoid nullable warnings; this is not an attribute and does not change the mapping.",
    "The query method lives in a static class named FindResultQuery, since the method name FindResult is the required name and a class of the same name would collide with it conceptually; the HQL is held in a local constant that has the same text as FindResult.hql."
  ]
}
```