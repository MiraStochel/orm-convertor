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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="true" auto-import="true">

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
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" precision="18" scale="2" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" />
    <property name="Sku" column="Sku" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" precision="18" scale="2" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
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
    <property name="FromProductId" column="FromProductId" not-null="true" />
    <property name="ToProductId" column="ToProductId" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session, int minQuantity)
    {
        var hql = "from Shop.ShopOrderLine ol where ol.Quantity >= :minQuantity";
        return session.CreateQuery(hql).SetInt32("minQuantity", minQuantity);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
from Shop.ShopOrderLine ol where ol.Quantity >= :minQuantity
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not determinable from within this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry no C# attributes; mapped properties are public virtual; string properties use the null-forgiving initializer = null! to avoid nullable warnings, and the declared types are kept as in the input.",
    "The mapping is one hbm.xml document, Shop.hbm.xml, covering all seven entities; the root element has no assembly attribute; class names are fully qualified (Shop.ShopX).",
    "Every table is written with schema={{schema}}; table names are those of the Table attributes; column names equal property names (EF default), since the input gives no column names.",
    "Single-column keys (CustomerId, ProductId, DepartmentId, LinkId) use the identity generator, following the EF convention for integer keys; the caller does not insert, so this does not affect the queried rows.",
    "Composite keys are mapped with composite-id mapped=\"true\" (the entity is its own identifier, no separate identifier class), because the input has no separate key class.",
    "The decimal UnitPrice columns are assumed to be decimal(18,2), the EF default on SQL Server; precision and scale are written into the mapping.",
    "not-null is written for the non-nullable properties of the input (EF required-ness); it does not change which rows are read.",
    "DateTime is left without an explicit type, so NHibernate infers it from the property; the column is read as datetime2 under EF's default mapping, and reading the value is the same either way.",
    "The input has no navigation properties or foreign keys, so no associations are mapped.",
    "FindResult is translated as HQL (role CSharpQuery plus HqlQuery), not as a LINQ query; the query text uses the fully qualified entity name Shop.ShopOrderLine.",
    "The public static class is named FindResultQuery, because a member named FindResult inside a class named FindResult would not compile (CS0542).",
    "minQuantity is bound with SetInt32, and the method returns the IQuery from session.CreateQuery(hql) with that parameter set.",
    "The whole-entity result is the ShopOrderLine instance per row, and the row order is not compared, as the task states.",
    "The Equals and GetHashCode overrides are not added to the composite-key entities; this does not affect reading the rows.",
    "The HQL text in the .cs file and in the .hql file is identical; the C# file holds it as a string literal, since the file cannot read its own .hql companion."
  ]
}
```