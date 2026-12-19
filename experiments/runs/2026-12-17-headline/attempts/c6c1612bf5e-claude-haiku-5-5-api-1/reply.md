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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" auto-import="true" default-lazy="true">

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

FILE: FindScalarSubquery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindScalarSubqueryQueries
{
    private const string hql = "from ShopOrderLine ol where ol.UnitPrice > (select avg(p.UnitPrice) from ShopProduct p where p.UnitPrice > 1)";

    public static IQuery FindScalarSubquery(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: FindScalarSubquery.hql | HqlQuery
```hql
from ShopOrderLine ol where ol.UnitPrice > (select avg(p.UnitPrice) from ShopProduct p where p.UnitPrice > 1)
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not certain)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input's SQL query is translated to HQL, not kept as native SQL, so no SqlQuery file is produced. HQL supports the scalar subquery in the where clause with the same semantics: AVG over no rows yields NULL, the comparison then selects no rows, as in the SQL.",
    "The query returns ShopOrderLine entities, as the caller's field list requires; the HQL selects the alias ol, which yields all mapped columns, matching SELECT *.",
    "The HQL uses the short entity names ShopOrderLine and ShopProduct, relying on auto-import, which is enabled in the mapping together with namespace=\"Shop\".",
    "Table names of entities not referenced by the source SQL (ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks) are assumed to be the class names in plural; ShopOrderLines and ShopProducts are taken from the source SQL.",
    "Column names are assumed to equal the property names; the SQL confirms this for ShopOrderLines (CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice) and for ShopProducts (ProductId, UnitPrice).",
    "Primary keys are inferred: ShopCustomer(CustomerId), ShopOrder(CompanyId, OrderId), ShopOrderLine(CompanyId, OrderId, LineNumber), ShopOrderLineAllocation(CompanyId, OrderId, LineNumber, AllocationId), ShopProduct(ProductId), ShopDepartment(DepartmentId), ShopProductLink(LinkId). Composite keys are mapped with composite-id mapped=\"true\", so the entity is its own identifier; NHibernate compares the key properties, so no Equals override is written.",
    "Generators are set to assigned because the translation only reads data and never inserts.",
    "Foreign keys (for example ShopOrder.CustomerId, ShopDepartment.ParentDepartmentId) are mapped as plain properties, since the input declares them as plain integers and no associations are defined.",
    "The schema {{schema}} is written on every class element, as the table's schema attribute.",
    "The root element carries no assembly attribute, as required.",
    "Non-nullable reference properties are initialised with null! to satisfy nullable reference type checks; nullable ones (Notes, Notes of allocation) are typed string?.",
    "The static class holding the query is named FindScalarSubqueryQueries, because C# does not allow a method to have the name of its enclosing class; the method keeps the name FindScalarSubquery.",
    "The HQL text is embedded as a private constant in the C# file and also written to FindScalarSubquery.hql, so both carry the same text.",
    "The entity classes are placed in one file, Shop.cs, and all mappings in one file, Shop.hbm.xml."
  ]
}
```