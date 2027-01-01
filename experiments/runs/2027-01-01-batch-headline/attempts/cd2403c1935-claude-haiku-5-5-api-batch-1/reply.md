FILE: Entities.cs | CSharpEntity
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" />
    <property name="PlacedAt" column="PlacedAt" />
    <property name="IsCancelled" column="IsCancelled" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" />
    <property name="Description" column="Description" />
    <property name="Quantity" column="Quantity" />
    <property name="UnitPrice" column="UnitPrice" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" />
    <property name="Sku" column="Sku" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="IsDiscontinued" column="IsDiscontinued" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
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
    public static IQuery FindResult(ISession session)
    {
        const string hql = "from ShopCustomer c where coalesce(c.Notes, 'none') = 'none'";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
from ShopCustomer c where coalesce(c.Notes, 'none') = 'none'
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not confirmed)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source query FindResult is the only query; it is translated as HQL, not LINQ, so the coalesce of Notes is written as the HQL function coalesce(c.Notes, 'none'), which produces SQL COALESCE(Notes, 'none') with the same semantics as the C# null-coalescing comparison, including rows where Notes is NULL.",
    "The HQL text is embedded as a constant in the C# method and also given as FindResult.hql; the method takes only ISession and returns the IQuery, so the caller calls List of ShopCustomer on it.",
    "The query class is named FindResultQuery in file FindResult.cs; the public static method is named FindResult as the query is named.",
    "Entity class names, property names and the table names are kept; each property is assumed to map to a column of the same name in its table, since the input has no column attributes.",
    "The input's Table attributes are replaced by the schema placeholder in the schema attribute of each class element; no default_schema is relied on.",
    "Single-key entities use the identity generator, following the usual Entity Framework convention for int keys; the caller does not insert, so the generator has no effect on the queries.",
    "Composite keys are mapped with composite-id without a class attribute (the entity itself acts as the identifier, mapped mode). Entities do not override Equals or GetHashCode, which is acceptable for read-only queries but not ideal for identity use.",
    "Property types are inferred by NHibernate from the .NET types (int, int?, string, DateTime, bool, decimal); the SQL Server column types are not specified, since the tables already exist and are read only.",
    "No associations are mapped; foreign-key-like columns such as CustomerId on ShopOrder and ParentDepartmentId on ShopDepartment are plain properties, as in the input.",
    "The root element has no assembly attribute, as required; the namespace attribute is set to Shop so the class names resolve.",
    "Nullable reference types: non-nullable string properties carry the null-forgiving initializer to avoid compiler warnings; the initializer does not change the mapping or the values read.",
    "Entity classes are placed in a single file Entities.cs; the entity file needs no using directives because only System types (DateTime) are used, and those come from the implicit usings.",
    "Column names used in the mapping (Name, Notes, Description, Sku, Quantity, and others) are assumed not to be reserved words in SQL Server 2022, so no quoting is needed with hbm2ddl.keywords set to none."
  ]
}
```