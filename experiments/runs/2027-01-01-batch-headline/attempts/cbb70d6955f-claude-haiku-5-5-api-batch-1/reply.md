FILE: ShopEntities.cs | CSharpEntity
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" />
    <property name="IsCancelled" column="IsCancelled" type="bool" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" />
    <property name="Description" column="Description" type="string" />
    <property name="Quantity" column="Quantity" type="int" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" />
    <property name="Sku" column="Sku" type="string" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="bool" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" />
    <property name="ToProductId" column="ToProductId" type="int" />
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
        return session.CreateQuery(
            "from ShopProduct p where length(p.ProductName) = 6");
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
from ShopProduct p where length(p.ProductName) = 6
```

REPORT:
```json
{
  "model": "Claude (Anthropic model); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input gives no table names. Each table is taken as the entity class name with a plural 's' under the schema {{schema}}: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks. FindResult.sql names ShopProducts, which confirms the pattern.",
    "Column names equal the property names.",
    "Primary keys are the key-like leading properties: CustomerId, ProductId, DepartmentId, LinkId as single keys; (CompanyId, OrderId) for ShopOrder; (CompanyId, OrderId, LineNumber) for ShopOrderLine; (CompanyId, OrderId, LineNumber, AllocationId) for ShopOrderLineAllocation.",
    "Composite keys are mapped with composite-id mapped=\"true\", so the entity class is its own identifier. Entity classes carry no Equals/GetHashCode overrides, as the input has none. Read-only queries do not depend on this.",
    "All identifiers use the generator 'assigned'. The translation performs no inserts, so this choice does not change any read.",
    "No associations are mapped. ParentDepartmentId and the product-ID columns stay plain properties, so the same rows come back without joins or foreign-key loading.",
    "Types: int as int, nullable int as int (NHibernate handles the nullable property), DateTime as DateTime, bool as bool, decimal as decimal, string as string. Nullable reference properties are declared string?; the others carry '= null!' to avoid nullable warnings.",
    "FindResult.sql is translated to HQL, not kept as native SQL, so no SqlQuery file is written. 'from ShopProduct p where length(p.ProductName) = 6' returns whole ShopProduct entities. HQL length() maps to SQL Server LEN() in the MsSql dialect, so trailing-space semantics are the same as in the source.",
    "The entity name in HQL is the short class name, which works because the mapping uses the default auto-import=true.",
    "The query class is named FindResultQuery so that the method can be named FindResult as the caller requires. The HQL text is repeated as a string literal in the C# file, and the .hql file holds the same text.",
    "Every table uses the schema placeholder {{schema}} in its class element, and the mapping root has no assembly attribute.",
    "The root namespace attribute is 'Shop', so the full entity names are Shop.ShopProduct and so on."
  ]
}
```