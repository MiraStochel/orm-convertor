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

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    private const string hql = "select ol.ProductId, sum(ol.Quantity), count(*) from Shop.ShopOrderLine ol group by ol.ProductId having sum(ol.Quantity) > 10";

    public static IQuery FindResult(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```
select ol.ProductId, sum(ol.Quantity), count(*) from Shop.ShopOrderLine ol group by ol.ProductId having sum(ol.Quantity) > 10
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input gives a table name only for ShopOrderLines. The other entities are assumed to map to plural tables of the same name: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks.",
    "Primary keys are not given in the input. Assumed: ShopCustomer.CustomerId, ShopProduct.ProductId, ShopDepartment.DepartmentId, ShopProductLink.LinkId as single keys; ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId).",
    "Composite keys are mapped with composite-id mapped=\"true\", so the entity class itself carries the identifier properties. Composite-id needs no Equals/GetHashCode for this query.",
    "Column names equal the property names. Column types and precisions are left to NHibernate's defaults for reading; no column types are declared.",
    "Entity classes keep the nullable reference types of the input. Non-nullable string properties are initialised with null! to avoid compiler warnings; this does not change mapping.",
    "Associations (for example ShopOrder.CustomerId to ShopCustomer) are not mapped as many-to-one; the foreign key columns are kept as plain properties, since the input has no navigation properties.",
    "The FindResult query is written in HQL, so the method returns IQuery. Each row is an object[] with ProductId (int), Total (SUM, which NHibernate types as a 64-bit integer) and Lines (COUNT, a 64-bit integer). The values match the SQL source; the CLR types may differ from the Dapper result (int) and the caller's comparison must treat them as equal by value.",
    "The HQL text is kept both as a private constant in the C# file and as the FindResult.hql file; the two are identical.",
    "Entity names are the fully qualified class names (Shop.ShopOrderLine) in HQL, so no auto-import is needed.",
    "All entities are mapped, including those not used by FindResult, and all entity classes are placed in one file, Shop.cs, and all mappings in one file, Shop.hbm.xml.",
    "The translation has not been compiled or run; correctness of the composite-id mapping and table names rests on the assumptions above."
  ]
}
```