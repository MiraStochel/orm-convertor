FILE: ShopEntities.cs | CSharpEntity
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" type="int">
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
    <id name="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" />
    <property name="Sku" />
    <property name="UnitPrice" />
    <property name="IsDiscontinued" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" />
    <property name="Name" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" />
    <property name="ToProductId" />
  </class>
</hibernate-mapping>
```

FILE: FindDistinctProjection.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindDistinctProjectionQuery
{
    public static IQuery FindDistinctProjection(ISession session)
    {
        const string hql = "select distinct ol.ProductId from Shop.ShopOrderLine as ol";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindDistinctProjection.hql | HqlQuery
```hql
select distinct ol.ProductId from Shop.ShopOrderLine as ol
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not certain)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the class names with a plural 's' (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks), all in schema {{schema}}.",
    "Column names equal property names; no column attributes are written.",
    "Composite keys are assumed: ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). They are mapped with composite-id mapped=\"true\", so the entity itself is the identifier. No Equals/GetHashCode overrides were added; the query does not load these entities, so this does not affect the result, but the caller should add them if entities are loaded by id.",
    "Single-id entities (ShopCustomer, ShopProduct, ShopDepartment, ShopProductLink) use the 'assigned' generator because the input gives no identity information.",
    "The input gives only scalar foreign-key columns, so no many-to-one or other relations are mapped.",
    "Types are inferred by NHibernate from the CLR types (DateTime, bool, decimal with NHibernate's default precision and scale, int?, string). Nullability follows the input's '?' annotations only where NHibernate infers it; non-nullable strings are initialised with null! to avoid nullable warnings.",
    "The mapping file omits the assembly attribute on hibernate-mapping, as required; entity names are the fully qualified class names (Shop.ShopOrderLine, etc.).",
    "The query is written in HQL rather than LINQ, because a LINQ projection to an anonymous type does not fit the required IQueryable<TEntity> signature.",
    "The query class is named FindDistinctProjectionQuery because a class and a method cannot share the name FindDistinctProjection in C#.",
    "Deviation: in HQL a single-field select returns each row as a scalar int, not as a one-element array as the task's wording describes. Adding a transformer or DTO would change the required signature or the entity set, so the scalar form was kept; the values returned are the same distinct ProductId values as the source SQL.",
    "The source SQL file is not translated to a SqlQuery file because the translation uses HQL and no native SQL.",
    "The entity files hold all seven classes in one file, and the mapping holds all seven classes in one hbm.xml document."
  ]
}
```