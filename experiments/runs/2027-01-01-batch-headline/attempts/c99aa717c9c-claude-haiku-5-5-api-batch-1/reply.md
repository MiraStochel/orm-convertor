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
    <id name="CustomerId" column="CustomerId">
      <generator class="native" />
    </id>
    <property name="Name" column="Name" length="100" not-null="true" />
    <property name="Notes" column="Notes" length="400" />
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
    <property name="Description" column="Description" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" precision="18" scale="4" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" length="400" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" length="100" not-null="true" />
    <property name="Sku" column="Sku" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" length="100" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="assigned" />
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

public static class FindResultQueries
{
    public static IQuery FindResult(ISession session)
    {
        const string hql = "select ol.Description, o.CustomerId from Shop.ShopOrderLine ol, Shop.ShopOrder o where o.CompanyId = ol.CompanyId and o.OrderId = ol.OrderId and o.CustomerId > 0";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select ol.Description, o.CustomerId from Shop.ShopOrderLine ol, Shop.ShopOrder o where o.CompanyId = ol.CompanyId and o.OrderId = ol.OrderId and o.CustomerId > 0
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source FindResult.sql is a raw SQL query, translated to HQL (role HqlQuery) because it is a plain join with a filter and a scalar projection; no native SQL file was needed.",
    "The SQL inner join is written as an HQL theta-style join (comma-separated entities with the join condition in the where clause), which yields the same inner join and the same rows; ad-hoc 'on' joins were avoided because their support in NHibernate 5.7 was not certain.",
    "The HQL uses full entity names (Shop.ShopOrderLine, Shop.ShopOrder) so that it does not depend on auto-import of short names.",
    "The projection is positional: no 'as' aliases are used in the select clause; the caller reads Text and CustomerId by position, as the task states.",
    "The class holding the query method is named FindResultQueries, because a C# member cannot have the same name as its enclosing class; the method is named FindResult as required.",
    "The HQL text is written once as a local constant in the C# file and once in FindResult.hql; the two are identical.",
    "Relations between the tables are not mapped as associations; the foreign key columns (CustomerId, CompanyId/OrderId, ProductId, etc.) are mapped as plain scalar properties, matching the scalar properties of the input entity classes.",
    "Composite primary keys are mapped with composite-id mapped=\"true\", so the entity classes themselves act as identifiers. No Equals/GetHashCode overrides were added; NHibernate compares the identifier by its property values in this mapping. The queries in this translation are projections and do not depend on entity identity.",
    "ShopCustomer.CustomerId uses the native generator, which on SQL Server 2022 is IDENTITY; the other entities use the assigned generator, since their keys are supplied by the caller.",
    "DATETIME2(3) for ShopOrder.PlacedAt is mapped with the default DateTime mapping inferred from the CLR type; the translation only reads it, so the precision of the column is not changed by the mapping.",
    "DECIMAL(18,4) columns are mapped with precision=18 and scale=4; the other mapped columns take their NHibernate types from the CLR types and their lengths from the declared NVARCHAR/VARCHAR sizes.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; this does not change the mapping.",
    "All mapping is in one file, Shop.hbm.xml; the root element carries no assembly attribute, and class names are given with their namespace (Shop.<ClassName>).",
    "Every table is written with schema=\"{{schema}}\" on its class element; the SQL text of the query uses entity names only, so no table name or schema appears in the HQL."
  ]
}
```