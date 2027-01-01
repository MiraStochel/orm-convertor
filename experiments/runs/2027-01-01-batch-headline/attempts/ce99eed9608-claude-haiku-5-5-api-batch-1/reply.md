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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-access="property" auto-import="true">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" />
    <property name="PlacedAt" column="PlacedAt" />
    <property name="IsCancelled" column="IsCancelled" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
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

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" />
    <property name="Sku" column="Sku" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="IsDiscontinued" column="IsDiscontinued" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="identity" />
    </id>
    <property name="FromProductId" column="FromProductId" />
    <property name="ToProductId" column="ToProductId" />
  </class>

</hibernate-mapping>
```

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session, string prefix)
    {
        const string hql = "from ShopProduct p where p.ProductName like :pattern escape '!'";

        string? pattern = prefix is null
            ? null
            : prefix.Replace("!", "!!").Replace("%", "!%").Replace("_", "!_").Replace("[", "![") + "%";

        return session.CreateQuery(hql)
            .SetString("pattern", pattern);
    }
}
```

FILE: FindResult.hql | HqlQuery
```
from ShopProduct p where p.ProductName like :pattern escape '!'
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated in this context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF context property ctx.ShopProducts maps to the entity ShopProduct on table ShopProducts, and the query FindResult returns whole ShopProduct entities.",
    "EF's StartsWith(prefix) with a parameter is a literal prefix match using LIKE, case-insensitive through the CI collation. The translation reproduces it with LIKE: the prefix is escaped with '!' (! % _ [ are escaped) and '%' is appended, with ESCAPE '!' in the HQL.",
    "A null prefix yields no rows, because LIKE NULL is never true. The translation passes a null pattern in that case.",
    "The HQL parameter is named 'pattern' (the computed pattern); the source parameter 'prefix' is kept as the method parameter name, as the rules require.",
    "The query is written as HQL, not as the LINQ provider, so no LINQ file is produced. The HQL text exists both as a constant in FindResult.cs and as FindResult.hql, and both are identical.",
    "Entity class names are written as full names (Shop.ShopX) in the class elements. The root element has no assembly attribute, and HQL uses the short names through auto-import.",
    "One mapping file (Shop.hbm.xml) holds all seven classes; the schema {{schema}} is written on every class element.",
    "Single-column int keys use the identity generator, the EF convention for int keys. No write is performed by the query, so the generator does not affect the result.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are mapped with composite-id mapped=\"true\", so the entity class is its own identifier and no extra key classes are added. Equals and GetHashCode are not overridden. These entities are not queried by FindResult.",
    "Column names equal property names, and no explicit NHibernate types are given; NHibernate takes them from the .NET property types (int?, bool, decimal, DateTime, string). The EF model has no navigation properties, so no associations are mapped.",
    "Non-nullable string properties are initialized with null! to satisfy nullable reference types; this only silences the compiler and does not affect loading.",
    "Nullability of the source columns (not-null) is not written into the mapping, since it has no effect on the rows read."
  ]
}
```