FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; }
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
    public virtual string Description { get; set; }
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
    public virtual string ProductName { get; set; }
    public virtual string Sku { get; set; }
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public virtual int DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual string Name { get; set; }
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
  <class name="Shop.ShopCustomer" schema="{{schema}}" table="ShopCustomers">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" schema="{{schema}}" table="ShopOrders">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" />
    <property name="PlacedAt" column="PlacedAt" />
    <property name="IsCancelled" column="IsCancelled" />
  </class>

  <class name="Shop.ShopOrderLine" schema="{{schema}}" table="ShopOrderLines">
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

  <class name="Shop.ShopOrderLineAllocation" schema="{{schema}}" table="ShopOrderLineAllocations">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopProduct" schema="{{schema}}" table="ShopProducts">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" />
    <property name="Sku" column="Sku" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="IsDiscontinued" column="IsDiscontinued" />
  </class>

  <class name="Shop.ShopDepartment" schema="{{schema}}" table="ShopDepartments">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" />
  </class>

  <class name="Shop.ShopProductLink" schema="{{schema}}" table="ShopProductLinks">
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
    public static IQuery FindResult(ISession session)
    {
        const string hql = "select p.ProductName, count(*) from ShopOrderLine ol, ShopProduct p where p.ProductId = ol.ProductId group by p.ProductId, p.ProductName order by count(*) desc, p.ProductId asc";
        return session.CreateQuery(hql).SetMaxResults(3);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select p.ProductName, count(*) from ShopOrderLine ol, ShopProduct p where p.ProductId = ol.ProductId group by p.ProductId, p.ProductName order by count(*) desc, p.ProductId asc
```

REPORT:
```json
{
  "model": "Claude, Anthropic large language model (exact version not verified by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names other than ShopOrderLines and ShopProducts (given in the input SQL) are the class name with an 's' appended: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks.",
    "Column names equal the property names in every table.",
    "Primary keys are not given in the input. Assumed: ShopCustomer.CustomerId, ShopProduct.ProductId, ShopDepartment.DepartmentId, ShopProductLink.LinkId as single keys; ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber), ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId) as composite keys.",
    "Composite keys are mapped with composite-id mapped=\"true\", so the entity classes act as their own identifiers; no Equals/GetHashCode overrides were added. This does not affect the FindResult query, which returns scalars only.",
    "Identifiers use the 'assigned' generator, since the translation only reads and never inserts.",
    "Schema is written with the schema attribute of each class element set to {{schema}}.",
    "Entity names in HQL use the short class names, relying on the default auto-import of the mapping documents.",
    "The ad hoc join of FindResult is written as an implicit join in the where clause (theta style) with the same inner-join semantics, since it avoids depending on ad hoc join syntax.",
    "The TOP (3) of the SQL is translated as SetMaxResults(3) on the query, which NHibernate renders with OFFSET/FETCH for MsSql2012Dialect; the ORDER BY keeps the row order.",
    "The ordering by the alias Lines is replaced by ordering by count(*) DESC, which is the same expression.",
    "count(*) returns a 64-bit integer in NHibernate, whereas SQL Server's COUNT(*) returns a 32-bit integer; the values are equal, only the .NET type differs.",
    "The HQL text is embedded as a constant in the C# query file and also written as FindResult.hql; the two are identical.",
    "Nullable reference type warnings for non-nullable string properties without initializers are left as in the input; they are warnings, not errors.",
    "Decimal columns use NHibernate's default decimal mapping; the FindResult query does not depend on it.",
    "No tool, source or context beyond this message was used."
  ]
}
```