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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="100" not-null="true" />
    <property name="Notes" column="Notes" length="400" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" precision="18" scale="4" not-null="true" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" length="400" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" length="100" not-null="true" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" not-null="true" />
    <property name="ToProductId" column="ToProductId" not-null="true" />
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
        return session.CreateQuery("select distinct ol.ProductId from ShopOrderLine ol");
    }
}
```

FILE: FindDistinctProjection.hql | HqlQuery
```hql
select distinct ol.ProductId from ShopOrderLine ol
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model name and version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query, FindDistinctProjection, is translated to HQL (not LINQ, not native SQL), so no SqlQuery file is written. The HQL selects ol.ProductId from the entity ShopOrderLine with distinct, which returns the same distinct ProductId values as the source SQL.",
    "With a single select item NHibernate returns each row as a scalar (int), not as a one-element array. The task asked for arrays in HQL; I did not find a way in HQL to force an array for a single field, so the caller must read the scalar. If an array is strictly required, the select would need a second field, which would change the result.",
    "The HQL alias 'AS ProductId' from the source was omitted because the property name already gives the field name and alias support in select is not certain in NHibernate HQL.",
    "The HQL entity name ShopOrderLine relies on the namespace attribute of hibernate-mapping (namespace=\"Shop\") together with auto-import, which is on by default.",
    "The mapping root carries no assembly attribute, as required.",
    "All tables use schema=\"{{schema}}\" on the class element.",
    "Foreign-key columns (CustomerId, CompanyId/OrderId references, ProductId, ParentDepartmentId, FromProductId, ToProductId) are mapped as plain properties, not as many-to-one or one-to-many associations. This keeps the input property names and avoids duplicate column mappings; no navigation properties were added to the entities.",
    "Composite keys use composite-id with mapped=\"true\", so the entity classes are their own identifiers. The entity classes do not override Equals and GetHashCode, as the input does not define them and the task asked for no attributes or extra members. This is fine for the read-only query, but identity-map behaviour for these entities is not guaranteed.",
    "ShopCustomers.CustomerId is an identity column and uses the identity generator; ShopProducts, ShopDepartments and ShopProductLinks use the assigned generator because their keys are not identity columns.",
    "Column types are inferred from the CLR property types, except Sku, which is mapped as AnsiString to match VARCHAR(32). PlacedAt (DATETIME2(3)) maps through the DateTime property type. decimal(18,4) columns use precision 18 and scale 4.",
    "Non-nullable reference properties (string Name, etc.) are kept without initializers, as in the input. With nullable reference types enabled this yields compiler warnings (CS8618), not errors.",
    "The query class is named FindDistinctProjectionQuery because a C# method cannot share its name with the enclosing class; the method itself is FindDistinctProjection(ISession session), as required."
  ]
}
```