FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopOrder
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }

    public override bool Equals(object? obj) =>
        obj is ShopOrder other && CompanyId == other.CompanyId && OrderId == other.OrderId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopOrderLine
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int ProductId { get; set; }
    public virtual string Description { get; set; } = null!;
    public virtual int Quantity { get; set; }
    public virtual decimal UnitPrice { get; set; }

    public override bool Equals(object? obj) =>
        obj is ShopOrderLine other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopOrderLineAllocation
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int AllocationId { get; set; }
    public virtual int AllocatedQuantity { get; set; }
    public virtual string? Notes { get; set; }

    public override bool Equals(object? obj) =>
        obj is ShopOrderLineAllocation other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber
        && AllocationId == other.AllocationId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; } = null!;
    public virtual string Sku { get; set; } = null!;
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public virtual int DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual string Name { get; set; } = null!;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="true">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" not-null="true">
      <column name="Name" length="100" />
    </property>
    <property name="Notes">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" not-null="true">
      <column name="CustomerId" />
    </property>
    <property name="PlacedAt" not-null="true">
      <column name="PlacedAt" sql-type="DATETIME2(3)" />
    </property>
    <property name="IsCancelled" not-null="true">
      <column name="IsCancelled" />
    </property>
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" not-null="true">
      <column name="ProductId" />
    </property>
    <property name="Description" not-null="true">
      <column name="Description" length="200" />
    </property>
    <property name="Quantity" not-null="true">
      <column name="Quantity" />
    </property>
    <property name="UnitPrice" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" not-null="true">
      <column name="AllocatedQuantity" />
    </property>
    <property name="Notes">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" not-null="true">
      <column name="ProductName" length="100" />
    </property>
    <property name="Sku" type="AnsiString" not-null="true">
      <column name="Sku" length="32" />
    </property>
    <property name="UnitPrice" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
    <property name="IsDiscontinued" not-null="true">
      <column name="IsDiscontinued" />
    </property>
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId">
      <column name="ParentDepartmentId" />
    </property>
    <property name="Name" not-null="true">
      <column name="Name" length="100" />
    </property>
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" not-null="true">
      <column name="FromProductId" />
    </property>
    <property name="ToProductId" not-null="true">
      <column name="ToProductId" />
    </property>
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
        return session.CreateQuery("from Shop.ShopCustomer c where coalesce(c.Notes, 'none') = 'none'");
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
from Shop.ShopCustomer c where coalesce(c.Notes, 'none') = 'none'
```

REPORT:

```json
{
  "model": "Claude, large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult is written as HQL, not LINQ: 'from Shop.ShopCustomer c where coalesce(c.Notes, 'none') = 'none'', which yields the same rows as the EF predicate (c.Notes ?? \"none\") == \"none\" under the given collation.",
    "The C# method FindResult in class FindResultQuery embeds the HQL text as a string literal identical to FindResult.hql, because the method must return session.CreateQuery(hql) without reading a file. The class is named FindResultQuery because a member cannot share the name of its enclosing type.",
    "The query returns whole ShopCustomer entities; the caller calls List<ShopCustomer>() on the returned IQuery.",
    "Each entity is a separate file; all mappings are in one document Shop.hbm.xml. Class names are fully qualified (Shop.ShopCustomer) and the root element has no assembly attribute.",
    "Only scalar properties are mapped. Foreign keys (ShopOrders to ShopCustomers, ShopOrderLines to ShopOrders and ShopProducts, and so on) are kept as plain columns and not mapped as associations, so no relation loading or cascade behaviour exists.",
    "Tables with a composite primary key are mapped with composite-id mapped=\"true\" on the entity's own key properties. The entities therefore override Equals and GetHashCode on their key properties, as NHibernate requires for mapped composite identifiers.",
    "ShopCustomers.CustomerId is an IDENTITY column and uses the identity generator. ShopProducts, ShopDepartments and ShopProductLinks have no IDENTITY in the DDL, so their ids use the assigned generator, even though the source marks their key with [Key].",
    "Nullable reference types: non-nullable string properties are initialized with null! to satisfy the compiler; nullable columns map to string? and int?.",
    "Column lengths and decimal precision and scale are given on the column elements (length 100/400/200/32, decimal 18,4). Sku is mapped as AnsiString to match VARCHAR(32). PlacedAt is mapped with the inferred DateTime type; sql-type DATETIME2(3) is recorded but only matters for schema generation, which the caller does not perform.",
    "The session factory applies the MsSql2012Dialect, so identity generation and NVARCHAR parameters follow the dialect defaults. Nothing else is configured here.",
    "The DateTime value is read as stored; with the server and process in UTC no time-zone conversion is applied."
  ]
}
```