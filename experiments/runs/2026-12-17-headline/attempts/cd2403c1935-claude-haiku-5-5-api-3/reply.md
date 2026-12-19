FILE: Shop.cs | CSharpEntity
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" type="int">
      <generator class="native" />
    </id>
    <property name="Name" type="string" not-null="true" />
    <property name="Notes" type="string" not-null="false" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int" />
      <key-property name="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int" />
      <key-property name="OrderId" type="int" />
      <key-property name="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" type="int" not-null="true" />
    <property name="Description" type="string" not-null="true" />
    <property name="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int" />
      <key-property name="OrderId" type="int" />
      <key-property name="LineNumber" type="int" />
      <key-property name="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" type="string" not-null="false" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" type="int">
      <generator class="native" />
    </id>
    <property name="ProductName" type="string" not-null="true" />
    <property name="Sku" type="string" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" />
    </property>
    <property name="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" type="int">
      <generator class="native" />
    </id>
    <property name="ParentDepartmentId" type="int" not-null="false" />
    <property name="Name" type="string" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" type="int">
      <generator class="native" />
    </id>
    <property name="FromProductId" type="int" not-null="true" />
    <property name="ToProductId" type="int" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindCoalesceInAFilter.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCoalesceInAFilterQueries
{
    public static IQuery FindCoalesceInAFilter(ISession session)
    {
        const string hql = "from ShopCustomer c where case when c.Notes is null then 'none' else c.Notes end = 'none'";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCoalesceInAFilter.hql | HqlQuery
```hql
from ShopCustomer c where case when c.Notes is null then 'none' else c.Notes end = 'none'
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input's EF Core conventions were mapped as-is: the table names come from the Table attributes, column names equal property names (EF default), and the int keys are identity columns, so they use the native generator. The caller only reads, so the generator has no effect on the queries.",
    "Non-nullable reference-type string properties (nullable enabled) are mapped as NOT NULL (not-null=\"true\"); string? properties are nullable.",
    "Composite keys from [PrimaryKey] are mapped with composite-id mapped=\"true\", so the entity class is its own identifier. No Equals/GetHashCode overrides were added. The key properties are declared only as key-property, not again as property.",
    "decimal properties are mapped with precision 18 and scale 2, matching EF's default SQL Server type. DateTime maps to NHibernate's DateTime type; the read values are not affected by this.",
    "The query (c.Notes ?? \"none\") == \"none\" is translated as the HQL CASE expression 'case when c.Notes is null then 'none' else c.Notes end = 'none'', which is equivalent to Notes IS NULL OR Notes = 'none'. I did not rely on an HQL coalesce function, whose support I was not certain of.",
    "The query returns whole ShopCustomer entities through HQL with the unqualified entity name, which relies on NHibernate's default auto-import. The query file is an IQuery method, not LINQ, and takes only ISession.",
    "The query class is named FindCoalesceInAFilterQueries because a class cannot share the name of its own method.",
    "All entity classes are in one file (Shop.cs) and all mappings in one file (Shop.hbm.xml). The hbm root has no assembly attribute, and the classes are named with their namespace (Shop.ShopCustomer and so on).",
    "The {{schema}} placeholder is written literally as the schema of every table in the mapping files."
  ]
}
```