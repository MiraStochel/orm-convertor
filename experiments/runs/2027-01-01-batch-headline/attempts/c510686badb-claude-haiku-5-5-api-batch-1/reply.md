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
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="100" not-null="true" />
    <property name="Notes" column="Notes" length="400" not-null="false" />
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
    <property name="Notes" column="Notes" length="400" not-null="false" />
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
    <property name="ParentDepartmentId" column="ParentDepartmentId" not-null="false" />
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

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session)
    {
        return session.CreateQuery("from Shop.ShopOrderLine ol where ol.UnitPrice > (select avg(p.UnitPrice) from Shop.ShopProduct p where p.UnitPrice > 1)");
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
from Shop.ShopOrderLine ol where ol.UnitPrice > (select avg(p.UnitPrice) from Shop.ShopProduct p where p.UnitPrice > 1)
```

REPORT:

```json
{
  "model": "Claude (Anthropic model; exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input contains no Dapper code beyond the entity classes in Shop.cs and the single native SQL query FindResult.sql; every entity class is mapped to its table in {{schema}}.",
    "FindResult.sql is translated to HQL, not to a native SQL query, so no SqlQuery file is produced. The HQL uses the same AVG subquery and the same comparison as the SQL, so the rows returned are the same; a NULL average (no product with UnitPrice > 1) yields no rows in both.",
    "The query method is FindResult in the static class FindResultQuery (file FindResult.cs); the HQL text is written both inline in the C# file and in FindResult.hql, with identical content.",
    "Composite keys use <composite-id mapped=\"true\"> on the entity class itself, so the entity properties keep their names and the entity is its own identifier. I did not add Equals/GetHashCode overrides; the query path compares identifiers by NHibernate's component type, so this is not needed for the rows to match.",
    "Foreign keys are not mapped as associations, because the input entities hold the key columns as plain int properties (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId); the mapping therefore maps the same columns only.",
    "Property types are left to reflection (int, string, bool, DateTime, decimal, int?); decimal properties carry precision 18 and scale 4 to match DECIMAL(18,4). DATETIME2(3) is read as DateTime with Unspecified kind, as the Dapper code would have read it.",
    "Identity generation is used for ShopCustomers.CustomerId; the other single-key tables use the assigned generator, because their keys are not identity columns.",
    "String properties that are non-nullable in the input carry the null-forgiving initializer '= null!' to avoid nullable warnings; nullable strings are declared string?.",
    "The class attribute schema=\"{{schema}}\" is written on every class element; no assembly attribute is written on the root element, and no default-schema, naming strategy or other configuration is added.",
    "All entity classes are kept in one file (Shop.cs) and all mappings in one file (Shop.hbm.xml), as the input has them.",
    "No reserved-word quoting is needed: none of the table or column names used is a T-SQL reserved word."
  ]
}
```