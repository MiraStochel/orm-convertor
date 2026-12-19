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
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" />
    <property name="Notes" column="Notes" type="String" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" />
    <property name="Description" column="Description" type="String" />
    <property name="Quantity" column="Quantity" type="Int32" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
      <key-property name="AllocationId" column="AllocationId" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="Int32" />
    <property name="Notes" column="Notes" type="String" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" type="String" />
    <property name="Sku" column="Sku" type="String" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="Int32" />
    <property name="Name" column="Name" type="String" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="FromProductId" column="FromProductId" type="Int32" />
    <property name="ToProductId" column="ToProductId" type="Int32" />
  </class>
</hibernate-mapping>
```

FILE: FindCoalesceInAFilter.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCoalesceInAFilterQuery
{
    private const string hql = "from ShopCustomer c where coalesce(c.Notes, 'none') = 'none'";

    public static IQuery FindCoalesceInAFilter(ISession session) => session.CreateQuery(hql);
}
```

FILE: FindCoalesceInAFilter.hql | HqlQuery
```hql
from ShopCustomer c where coalesce(c.Notes, 'none') = 'none'
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is translated to HQL, not to the LINQ provider, because the C# expression (c.Notes ?? \"none\") maps directly to HQL coalesce(c.Notes, 'none') and the HQL form avoids depending on LINQ provider support for the null-coalescing operator.",
    "The C# class holding the method is named FindCoalesceInAFilterQuery, because a C# member cannot have the same name as its enclosing type; the method name FindCoalesceInAFilter is kept.",
    "The HQL text is held as a private constant in the C# class and also written to FindCoalesceInAFilter.hql; both carry the same text.",
    "HQL uses the unqualified entity name ShopCustomer, relying on NHibernate's default auto-import of mapped class names.",
    "The query returns whole ShopCustomer entities, so every row is read through the mapping of ShopCustomer.",
    "The SQL produced by coalesce(Notes, 'none') = 'none' matches the EF translation of (Notes ?? 'none') == 'none': null Notes match, empty strings do not, and comparison follows the database collation in both cases.",
    "Every table is written with the schema placeholder {{schema}} as the schema attribute of its class element.",
    "Column names equal property names, as the input has no column names of its own.",
    "ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink use the identity generator, matching EF's default for an integer [Key]; the generator matters only for inserts, which the translated code does not perform.",
    "Entities with a composite primary key (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) are mapped with composite-id mapped=\"true\", so the entity classes act as their own identifier. Equals and GetHashCode are not overridden, as the entity classes are to carry no extra members; identity-map behaviour for these entities within one session may therefore be weaker than with a separate key class. None of these entities is used by the query.",
    "Types: int maps to Int32, DateTime to DateTime, bool to Boolean, decimal to Decimal, string to String; the nullable int ParentDepartmentId and the nullable string columns are mapped without not-null attributes, so NULLs are read as null.",
    "Mapped class names are written fully qualified (Shop.ShopCustomer etc.) with no assembly attribute on the root element, as the caller's build supplies the assembly.",
    "The entity file contains all entity classes in one file named Shop.cs, and the mapping file contains all classes in one file named Shop.hbm.xml.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; this does not change the mapping."
  ]
}
```